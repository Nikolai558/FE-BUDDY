using System.Globalization;

using FeBuddy.Core.Application.Airac.Procedures.Models;
using FeBuddy.Core.Domain.Airac;
using FeBuddy.Core.Domain.Airac.Models;
using FeBuddy.Core.Domain.Procedures;
using FeBuddy.Core.Domain.Procedures.Models;
using FeBuddy.Core.Infrastructure.Dtpp;
using FeBuddy.Core.Infrastructure.Dtpp.Models;
using FeBuddy.Core.Infrastructure.Nasr;
using FeBuddy.Core.Infrastructure.Nasr.Models;

using DtppAirport = FeBuddy.Core.Infrastructure.Dtpp.Models.DtppMetafileXmlDataModel.Airport;
using DtppRecord = FeBuddy.Core.Infrastructure.Dtpp.Models.DtppMetafileXmlDataModel.Record;

namespace FeBuddy.Core.Application.Airac.Procedures;

/// <summary>
/// Assembles every <see cref="ProcedureAirport"/> the Procedures sub-service works with: one per
/// airport the FAA d-TPP Metafile lists, joined to NASR <c>APT_BASE</c>/<c>CLS_ARSP</c>, with its
/// chart records folded into <see cref="Procedure"/>s and classified against the previous cycle's
/// metafile.
/// </summary>
/// <remarks>
/// <para>
/// Everything is built once, for the whole metafile, before <c>ProcedureSelection</c> applies the
/// user's facility/ROI/airport/procedure picks - the same "build everything, filter downstream"
/// shape every other AIRAC sub-service builder follows.
/// </para>
/// <para>
/// A 56-day metafile repeats the previous mid-cycle's changes on its <c>cn_flg</c> Y records (see
/// <see cref="DtppEditions"/>). Those repeats are carried forward: they don't count as this cycle's
/// changes, and the procedure records them in <see cref="Procedure.CarriedChange"/> instead.
/// </para>
/// </remarks>
public static class ProcedureBuilder
{
	/// <summary>
	/// Builds every airport and procedure the metafile lists.
	/// </summary>
	/// <param name="nasr">All parsed NASR CSV data. <c>Apt</c> and <c>ClsArsp</c> must not be null.</param>
	/// <param name="dtpp">The selected cycle's parsed FAA d-TPP Metafile.</param>
	/// <param name="previousDtpp">
	/// The previous cycle's parsed FAA d-TPP Metafile, or <see langword="null"/> when it is not
	/// available - a deleted or re-added procedure's <see cref="Procedure.PreviousPdfName"/> is then
	/// always <see langword="null"/>, and every procedure's <see cref="Procedure.PreviousPages"/> empty.
	/// </param>
	/// <param name="selectedCycle">
	/// The cycle <paramref name="dtpp"/> is for: its effective date tells a 56-day edition from a 28-day
	/// one when the metafile's own <c>from_edate</c> didn't parse, and the cycle before it names the
	/// previous mid-cycle without <paramref name="previousDtpp"/>. <see langword="null"/> when unknown.
	/// </param>
	/// <returns>Every airport, in metafile file order.</returns>
	/// <exception cref="InvalidOperationException">Thrown when <paramref name="nasr"/>.Apt or .ClsArsp has not been parsed.</exception>
	public static ProcedureBuildResult Build(
		NasrCsvDataCollection nasr,
		DtppMetafileDataCollection dtpp,
		DtppMetafileDataCollection? previousDtpp,
		AiracCycleInfo? selectedCycle = null)
	{
		ArgumentNullException.ThrowIfNull(nasr);
		ArgumentNullException.ThrowIfNull(dtpp);

		if (nasr.Apt is null)
		{
			throw NasrCsvGroups.NotParsed(NasrCsvGroup.Apt, "The Procedure Charts sub-service cannot run without it.");
		}

		if (nasr.ClsArsp is null)
		{
			throw NasrCsvGroups.NotParsed(NasrCsvGroup.ClsArsp, "The Procedure Charts sub-service cannot run without it.");
		}

		// NASR keys APT_BASE on SITE_NO, not ARPT_ID - a duplicated identifier is possible in
		// principle. AirportBuilder already reports that for the Airports sub-service; Procedures
		// just keeps the first, the same tie-break.
		Dictionary<string, AptCsvDataModel.AptBase> aptByIdent = new(StringComparer.OrdinalIgnoreCase);

		foreach (AptCsvDataModel.AptBase row in nasr.Apt.AptBase)
		{
			string id = row.ArptId?.Trim() ?? string.Empty;

			if (id.Length > 0)
			{
				aptByIdent.TryAdd(id, row);
			}
		}

		ILookup<string, ClsArspCsvDataModel.ClsArsp> airspaceByAirport = nasr.ClsArsp.ClsArsp
			.ToLookup(row => row.ArptId?.Trim() ?? string.Empty, StringComparer.OrdinalIgnoreCase);

		ILookup<string, DtppRecord> recordsByAirport = dtpp.Records
			.ToLookup(record => record.AptIdent, StringComparer.OrdinalIgnoreCase);

		ILookup<string, DtppRecord>? previousRecordsByAirport = previousDtpp?.Records
			.ToLookup(record => record.AptIdent, StringComparer.OrdinalIgnoreCase);

		CarriedForward carriedForward = FindCarriedForward(dtpp, previousDtpp, selectedCycle);

		List<ProcedureAirport> airports = new(dtpp.Airports.Count);

		foreach (DtppAirport airportRow in dtpp.Airports)
		{
			aptByIdent.TryGetValue(airportRow.AptIdent, out AptCsvDataModel.AptBase? aptBase);

			ProcedureAirspaceClass airspaceClass = ComputeAirspaceClass(airspaceByAirport[airportRow.AptIdent]);

			IReadOnlyList<DtppRecord> ownRecords = [.. recordsByAirport[airportRow.AptIdent]];

			IReadOnlyList<DtppRecord>? previousOwnRecords = previousRecordsByAirport is null
				? null
				: [.. previousRecordsByAirport[airportRow.AptIdent]];

			airports.Add(new ProcedureAirport
			{
				AptIdent = airportRow.AptIdent,
				IcaoIdent = Normalize(airportRow.IcaoIdent) ?? Normalize(aptBase?.IcaoId),
				Name = airportRow.AirportName,
				City = airportRow.CityName,
				State = airportRow.StateCode,
				IsMilitary = string.Equals(airportRow.Military, "M", StringComparison.OrdinalIgnoreCase),
				Alnum = airportRow.Alnum,
				ResponsibleArtcc = Normalize(aptBase?.RespArtccId),
				AirspaceClass = airspaceClass,
				Latitude = aptBase?.BaseLatDecimal,
				Longitude = aptBase?.BaseLongDecimal,
				Procedures = BuildProcedures(ownRecords, previousOwnRecords, carriedForward),
			});
		}

		return new ProcedureBuildResult(airports);
	}

	/// <summary>The records that repeat the previous mid-cycle's changes, and that cycle's ID.</summary>
	private sealed record CarriedForward(HashSet<DtppRecord> Records, string? PreviousCycle)
	{
		public bool Contains(DtppRecord record) => Records.Contains(record);

		/// <summary>Whether the record repeats the previous mid-cycle's deletion: a page already gone.</summary>
		public bool IsDeletion(DtppRecord record) => Records.Contains(record) && HasAction(record, "D");
	}

	/// <summary>
	/// Finds the records that repeat the previous mid-cycle's changes instead of making changes of
	/// their own: in a 56-day edition, every <c>cn_flg</c> Y record with an A, C or D; and in any
	/// edition, a D the previous metafile already lists for the same chart page at the same airport,
	/// so a repeated deletion is caught however the edition is worked out. In a 28-day edition, every
	/// other A, C and D is this cycle's own.
	/// </summary>
	private static CarriedForward FindCarriedForward(
		DtppMetafileDataCollection dtpp, DtppMetafileDataCollection? previousDtpp, AiracCycleInfo? selectedCycle)
	{
		DateOnly? effectiveDate = dtpp.FromEffectiveUtc is { } fromEffective
			? DateOnly.FromDateTime(fromEffective)
			: selectedCycle?.EffectiveDateUtc;

		bool isFiftySixDay = effectiveDate is { } date && DtppEditions.IsFiftySixDay(date);

		HashSet<string> previousDeletions = new(StringComparer.OrdinalIgnoreCase);

		foreach (DtppRecord record in previousDtpp?.Records ?? [])
		{
			if (HasAction(record, "D"))
			{
				previousDeletions.UnionWith(ChartPageKeys(record));
			}
		}

		HashSet<DtppRecord> carried = new(ReferenceEqualityComparer.Instance);

		foreach (DtppRecord record in dtpp.Records)
		{
			bool repeatsChangeNotice = isFiftySixDay
				&& IsYes(record.CnFlg)
				&& ActionToChange(record.UserAction ?? string.Empty) != ProcedureChange.None;

			if (repeatsChangeNotice || (HasAction(record, "D") && ChartPageKeys(record).Any(previousDeletions.Contains)))
			{
				carried.Add(record);
			}
		}

		string? previousCycle = previousDtpp?.Cycle
			?? (effectiveDate is { } current ? AiracCycleResolver.GetCycle(AiracCyclePosition.Previous, current).AiracCycleId : null);

		return new CarriedForward(carried, previousCycle);
	}

	/// <summary>
	/// What one chart page is known by at its airport: its chart code, base name and page number; and
	/// its <c>procuid</c> and page number. The page number keeps a page deleted last cycle from
	/// matching another page of the same procedure deleted this cycle.
	/// </summary>
	private static IEnumerable<string> ChartPageKeys(DtppRecord record)
	{
		int page = ProcedureNaming.PageNumber(record.ChartName);

		yield return $"{record.AptIdent}|{record.ChartCode}|{ProcedureNaming.BaseName(record.ChartName)}|{page}";

		if (record.ProcUid is { } procUid)
		{
			yield return $"{record.AptIdent}|{procUid}|{page}";
		}
	}

	/// <summary>
	/// Groups one airport's records by normalized base name, joins each orphan continuation page to
	/// its procedure, and classifies each group.
	/// </summary>
	private static List<Procedure> BuildProcedures(
		IReadOnlyList<DtppRecord> records, IReadOnlyList<DtppRecord>? previousRecords, CarriedForward carriedForward)
	{
		Dictionary<string, List<DtppRecord>> groupsByName = new(StringComparer.OrdinalIgnoreCase);
		List<string> order = [];

		foreach (DtppRecord record in records)
		{
			string baseName = ProcedureNaming.BaseName(record.ChartName);

			if (!groupsByName.TryGetValue(baseName, out List<DtppRecord>? group))
			{
				group = [];
				groupsByName[baseName] = group;
				order.Add(baseName);
			}

			group.Add(record);
		}

		JoinOrphanPages(groupsByName, order);

		return [.. order.Select(baseName => BuildProcedure(baseName, groupsByName[baseName], previousRecords, carriedForward))];
	}

	/// <summary>
	/// Moves each orphan - a group of continuation pages whose main page is not listed this cycle -
	/// into the group whose main page has the same <c>procuid</c> under another name. The FAA does
	/// this when it renames a procedure and removes a page in the same cycle: MSP's 2611 metafile
	/// lists <c>MINNEAPOLIS NINE, CONT.1</c> as deleted beside <c>MINNEAPOLIS ONE</c> as changed,
	/// both with procuid 1300. An orphan that matches nothing stays its own procedure.
	/// </summary>
	private static void JoinOrphanPages(Dictionary<string, List<DtppRecord>> groupsByName, List<string> order)
	{
		string[] names = [.. order];

		foreach (string orphanName in names)
		{
			List<DtppRecord> orphan = groupsByName[orphanName];

			if (orphan.Any(record => !ProcedureNaming.IsContinuation(record.ChartName)))
			{
				continue;
			}

			string? ownerName = order.FirstOrDefault(name => groupsByName[name].Any(record =>
				!ProcedureNaming.IsContinuation(record.ChartName)
				&& record.ProcUid is { } procUid
				&& orphan.Any(page => page.ProcUid == procUid)));

			if (ownerName is not null)
			{
				groupsByName[ownerName].AddRange(orphan);
				groupsByName.Remove(orphanName);
				order.Remove(orphanName);
			}
		}
	}

	/// <summary>Classifies one group's pages into a single <see cref="Procedure"/>.</summary>
	private static Procedure BuildProcedure(
		string baseName, List<DtppRecord> group, IReadOnlyList<DtppRecord>? previousRecords, CarriedForward carriedForward)
	{
		// Page order, whatever the metafile's: OrderBy is stable, so a re-added page keeps its
		// records in file order.
		List<DtppRecord> pages = [.. group.OrderBy(record => ProcedureNaming.PageNumber(record.ChartName))];

		// The previous mid-cycle's changes aren't this cycle's: a page it deleted is already gone, and
		// any other action it reported counts as none.
		List<DtppRecord> livePages = [.. pages.Where(record => !carriedForward.IsDeletion(record))];
		string? Action(DtppRecord record) => carriedForward.Contains(record) ? null : record.UserAction;
		bool Has(DtppRecord record, string action) => string.Equals(Action(record), action, StringComparison.OrdinalIgnoreCase);

		List<DtppRecord> mainPages = [.. livePages.Where(record => !ProcedureNaming.IsContinuation(record.ChartName))];
		DtppRecord? mainPage = mainPages.Count > 0 ? mainPages[0] : null;

		DtppRecord? changedContinuation = livePages.FirstOrDefault(record =>
			ProcedureNaming.IsContinuation(record.ChartName) && !string.IsNullOrEmpty(Action(record)));

		ProcedureChange change;
		DtppRecord? currentRecord;
		DtppRecord? deletedRecord = null;

		if (mainPages.Any(record => Has(record, "D")) && mainPages.Any(record => Has(record, "A")))
		{
			// Deleted then re-added within this same metafile: the "A" main page is the chart going
			// forward.
			change = ProcedureChange.ReAdded;
			currentRecord = mainPages.First(record => Has(record, "A"));
			deletedRecord = mainPages.First(record => Has(record, "D"));
		}
		else if (mainPage is not null && Action(mainPage) is { Length: > 0 } mainAction)
		{
			change = ActionToChange(mainAction);
			currentRecord = change == ProcedureChange.Deleted ? null : mainPage;
			deletedRecord = change == ProcedureChange.Deleted ? mainPage : null;
		}
		else if (changedContinuation is not null && mainPage is not null)
		{
			// Only a continuation page changed, was added or was removed, and the procedure carries
			// on: it is Changed, and each page says what happened to it.
			change = ActionToChange(Action(changedContinuation)!) == ProcedureChange.None
				? ProcedureChange.None
				: ProcedureChange.Changed;
			currentRecord = mainPage;
		}
		else if (changedContinuation is not null)
		{
			// Continuation pages with no main page this cycle and no procedure to join: the page's
			// own change.
			change = ActionToChange(Action(changedContinuation)!);
			currentRecord = null;
			deletedRecord = change == ProcedureChange.Deleted ? changedContinuation : null;
		}
		else
		{
			// No current record when every page is one the previous mid-cycle deleted.
			change = ProcedureChange.None;
			currentRecord = mainPage ?? livePages.FirstOrDefault();
		}

		ProcedureChange carriedChange = CarriedChange(pages, livePages, carriedForward);
		bool isCarriedOnly = change == ProcedureChange.None && carriedChange != ProcedureChange.None;

		// Listed only for the previous mid-cycle's change, it shows that change as reported, less a
		// deleted page whose number a current page has: deleted and re-added in that mid-cycle.
		List<DtppRecord> shownPages = isCarriedOnly
			? [.. pages.Where(record => !carriedForward.IsDeletion(record) || !livePages.Any(live =>
				ProcedureNaming.PageNumber(live.ChartName) == ProcedureNaming.PageNumber(record.ChartName)))]
			: livePages;

		// With no current record, the procedure is a deleted main page, changed continuation pages, or
		// pages the previous mid-cycle deleted.
		DtppRecord infoRecord = currentRecord ?? mainPage ?? changedContinuation ?? pages[0];

		IReadOnlyList<ProcedurePage> previousPages = previousRecords is not null && livePages.Any(record => Has(record, "D"))
			? FindPreviousPages(previousRecords, livePages, baseName, infoRecord.ProcUid)
			: [];

		string? previousPdfName = change is ProcedureChange.Deleted or ProcedureChange.ReAdded
			? previousPages.FirstOrDefault(page => !ProcedureNaming.IsContinuation(page.ChartName))?.PdfName
			: null;

		DtppRecord? removedRecord = deletedRecord ?? (carriedChange == ProcedureChange.Deleted ? pages[0] : null);

		bool isRemovedFromAirportOnly = removedRecord is not null
			&& string.Equals(removedRecord.PdfName, DtppFiles.DeletedFromAirportPdfName, StringComparison.OrdinalIgnoreCase);

		return new Procedure
		{
			Name = baseName,
			ChartCode = group[0].ChartCode,
			ChartSeq = group[0].ChartSeq,
			Pages = [.. shownPages.Select(record =>
				new ProcedurePage(record.ChartName, record.PdfName, isCarriedOnly ? record.UserAction : Action(record)))],
			Change = change,
			CarriedChange = carriedChange,
			ReportedInCycle = carriedChange == ProcedureChange.None ? null : carriedForward.PreviousCycle,
			CurrentPdfName = currentRecord?.PdfName,
			PreviousPdfName = previousPdfName,
			PreviousPages = previousPages,
			IsRemovedFromAirportOnly = isRemovedFromAirportOnly,
			ProcUid = infoRecord.ProcUid,
			AmdtNum = Normalize(infoRecord.AmdtNum),
			AmdtDate = ParseAmdtDate(infoRecord.AmdtDate),
			ComputerCode = Normalize(infoRecord.Faanfd18),
			Civil = Normalize(infoRecord.Civil),
		};
	}

	/// <summary>
	/// What a procedure's repeats of the previous mid-cycle stand for: Deleted when nothing else is
	/// left, New when every repeat is an addition and its first page is one, Changed for any other
	/// (a repeated change, a page re-added after a repeated deletion, or a repeated addition of a
	/// later page), and None without repeats.
	/// </summary>
	private static ProcedureChange CarriedChange(List<DtppRecord> pages, List<DtppRecord> livePages, CarriedForward carriedForward)
	{
		List<DtppRecord> carried = [.. pages.Where(carriedForward.Contains)];

		if (carried.Count == 0)
		{
			return ProcedureChange.None;
		}

		if (livePages.Count == 0)
		{
			return ProcedureChange.Deleted;
		}

		return carried.All(record => HasAction(record, "A")) && carriedForward.Contains(livePages[0])
			? ProcedureChange.New
			: ProcedureChange.Changed;
	}

	/// <summary>
	/// Finds each of a procedure's pages in the previous cycle's metafile (the caller already scoped
	/// <paramref name="previousRecords"/> to the airport), by page number: under the procedure's
	/// base name, then a joined orphan page's own base name, then the same
	/// <see cref="DtppMetafileXmlDataModel.Record.ProcUid"/>. A deletion placeholder is never a match.
	/// </summary>
	/// <returns>At most one page per page number, in page order.</returns>
	private static List<ProcedurePage> FindPreviousPages(
		IReadOnlyList<DtppRecord> previousRecords, List<DtppRecord> pages, string baseName, int? procUid)
	{
		string[] names =
		[
			baseName,
			.. pages
				.Select(page => ProcedureNaming.BaseName(page.ChartName))
				.Where(name => !name.Equals(baseName, StringComparison.OrdinalIgnoreCase))
				.Distinct(StringComparer.OrdinalIgnoreCase),
		];

		List<ProcedurePage> found = [];

		foreach (int pageNumber in pages.Select(page => ProcedureNaming.PageNumber(page.ChartName)).Distinct())
		{
			List<DtppRecord> candidates = [.. previousRecords.Where(record =>
				ProcedureNaming.PageNumber(record.ChartName) == pageNumber
				&& !string.IsNullOrWhiteSpace(record.PdfName)
				&& !DtppFiles.IsPlaceholderPdf(record.PdfName))];

			DtppRecord? match = names
				.Select(name => candidates.FirstOrDefault(record =>
					ProcedureNaming.BaseName(record.ChartName).Equals(name, StringComparison.OrdinalIgnoreCase)))
				.FirstOrDefault(record => record is not null)
				?? candidates.FirstOrDefault(record => procUid is not null && record.ProcUid == procUid);

			if (match is not null)
			{
				found.Add(new ProcedurePage(match.ChartName, match.PdfName, match.UserAction));
			}
		}

		return found;
	}

	private static ProcedureAirspaceClass ComputeAirspaceClass(IEnumerable<ClsArspCsvDataModel.ClsArsp> rows)
	{
		bool hasB = false;
		bool hasC = false;
		bool hasD = false;
		bool hasE = false;

		foreach (ClsArspCsvDataModel.ClsArsp row in rows)
		{
			hasB |= IsYes(row.ClassBAirspace);
			hasC |= IsYes(row.ClassCAirspace);
			hasD |= IsYes(row.ClassDAirspace);
			hasE |= IsYes(row.ClassEAirspace);
		}

		if (hasB) return ProcedureAirspaceClass.B;
		if (hasC) return ProcedureAirspaceClass.C;
		if (hasD) return ProcedureAirspaceClass.D;
		if (hasE) return ProcedureAirspaceClass.E;
		return ProcedureAirspaceClass.None;
	}

	private static bool HasAction(DtppRecord record, string action) =>
		string.Equals(record.UserAction, action, StringComparison.OrdinalIgnoreCase);

	private static ProcedureChange ActionToChange(string action) => action.ToUpperInvariant() switch
	{
		"A" => ProcedureChange.New,
		"C" => ProcedureChange.Changed,
		"D" => ProcedureChange.Deleted,
		_ => ProcedureChange.None,
	};

	private static bool IsYes(string? value) => value is not null && value.Trim().Equals("Y", StringComparison.OrdinalIgnoreCase);

	private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

	private static DateOnly? ParseAmdtDate(string? value) =>
		DateOnly.TryParseExact(value?.Trim(), "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date)
			? date
			: null;
}
