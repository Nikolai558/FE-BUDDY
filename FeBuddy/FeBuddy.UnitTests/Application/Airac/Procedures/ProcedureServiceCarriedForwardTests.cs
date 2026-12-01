using System.Text.Json.Nodes;

using FeBuddy.Core.Application.Airac.Procedures;
using FeBuddy.Core.Application.Airac.Procedures.Models;
using FeBuddy.Core.Domain.Airac;
using FeBuddy.Core.Domain.Airac.Models;
using FeBuddy.Core.Domain.Procedures.Models;
using FeBuddy.Core.Infrastructure.Dtpp.Models;
using FeBuddy.Core.Infrastructure.Nasr.Models;

using FeBuddy.UnitTests.Application.Airac.Procedures.Fixtures;

using DtppRecord = FeBuddy.Core.Infrastructure.Dtpp.Models.DtppMetafileXmlDataModel.Record;

namespace FeBuddy.UnitTests.Application.Airac.Procedures;

/// <summary>
/// Covers the previous mid-cycle's changes a 56-day d-TPP metafile carries forward, end to end
/// through <see cref="ProcedureService.Run"/>: which records are carried (a 56-day edition's
/// <c>cn_flg</c> Y records, and deletions the previous metafile already lists), how a procedure is
/// classified without them, how <c>Procedure_Changes.md</c> lists one with only a carried change, how
/// <c>Procedures.json</c> leaves it unchanged, and the counts. The metafiles are in the style of the
/// excerpts in the FAA's Metafile XML Definitions.
/// </summary>
[Collection("AppLog")]
public sealed class ProcedureServiceCarriedForwardTests : IDisposable
{
	private static readonly DateTime Effective2610 = new(2026, 10, 1, 9, 1, 0, DateTimeKind.Utc);
	private static readonly DateTime Effective2611 = new(2026, 10, 29, 9, 1, 0, DateTimeKind.Utc);
	private static readonly DateTime Effective2612 = new(2026, 11, 26, 9, 1, 0, DateTimeKind.Utc);
	private static readonly DateTime Effective2613 = new(2026, 12, 24, 9, 1, 0, DateTimeKind.Utc);

	private readonly string _outputDirectory =
		Path.Combine(Path.GetTempPath(), "FeBuddyTests_ProcedureCarriedForward_" + Guid.NewGuid().ToString("N"));

	/// <summary>Deletes the output folder.</summary>
	public void Dispose()
	{
		if (Directory.Exists(_outputDirectory))
		{
			Directory.Delete(_outputDirectory, recursive: true);
		}
	}

	private Dictionary<string, string> Settings() => new(StringComparer.OrdinalIgnoreCase)
	{
		["OutputDirectory"] = _outputDirectory,
		["Area"] = "Artccs",
		["Facilities"] = "ZOB",
		["GenerateAliasFile"] = "N",
		["JsonFields"] = "chartUrl,change,compareUrl",
	};

	private string Markdown() => File.ReadAllText(Path.Combine(_outputDirectory, "Publication_Docs", "Procedure_Changes.md"));

	/// <summary>Each airport's procedures in <c>Procedures.json</c>, by name.</summary>
	private Dictionary<string, JsonObject> JsonProcedures(string airport) =>
		JsonNode.Parse(File.ReadAllText(Path.Combine(_outputDirectory, "Publication_Docs", "Procedures.json")))!["airports"]!.AsArray()
			.Single(entry => entry!["airportId"]!.GetValue<string>() == airport)!["procedures"]!.AsArray()
			.ToDictionary(procedure => procedure!["name"]!.GetValue<string>(), procedure => procedure!.AsObject());

	private static NasrCsvDataCollection Nasr() => ProcedureTestData.Nasr([ProcedureTestData.AptBaseRow("ADH"), ProcedureTestData.AptBaseRow("END")]);

	private static DtppMetafileDataCollection Dtpp(string cycle, DateTime? effective, params DtppRecord[] records) =>
		ProcedureTestData.Dtpp(cycle,
			airports: [ProcedureTestData.AirportRow("ADH", name: "ADA RGNL", alnum: 5149), ProcedureTestData.AirportRow("END", name: "VANCE AFB", military: "M", alnum: 135)],
			records: records,
			fromEffectiveUtc: effective);

	private static DtppRecord Record(
		string airport, int chartSeq, string chartCode, string chartName, string pdfName, string? userAction, string cnFlg, int procUid) =>
		ProcedureTestData.RecordRow(airport, chartSeq, chartCode, chartName, pdfName, userAction, procUid, cnFlg: cnFlg);

	private static Procedure Find(ProcedureBuildResult result, string airport, string name) =>
		result.Airports.Single(entry => entry.AptIdent == airport).Procedures.Single(procedure => procedure.Name == name);

	// ---- 2613, a 56-day edition, after the 2612 mid-cycle ----

	/// <summary>
	/// 2613 as the FAA publishes it from TERM 26-07 CN on: this cycle's own changes are <c>cn_flg</c> N;
	/// the 2612 mid-cycle's are <c>cn_flg</c> Y, with only its deletions' "D".
	/// </summary>
	private static DtppMetafileDataCollection Dtpp2613() => Dtpp("2613", Effective2613,
		Record("ADH", 53525, "IAP", "RNAV (GPS) RWY 36", "05149R36.PDF", "C", "N", 25193),
		Record("END", 30000, "STR", "HOOKD ONE (RNAV)", "00135HOOKD.PDF", null, "N", 50001),
		Record("END", 30000, "STR", "HOOKD ONE (RNAV), CONT.1", "DELETED_JOB.PDF", "D", "Y", 50001),
		Record("END", 50750, "IAP", "ILS OR LOC RWY 17C", "00135IL17C.PDF", null, "Y", 42731),
		Record("END", 50750, "IAP", "ILS OR LOC RWY 17R", "DELETED_JOB.PDF", "D", "Y", 41479),
		Record("END", 53525, "IAP", "RNAV (GPS) RWY 17L", "DELETED_JOB.PDF", "D", "Y", 30001),
		Record("END", 53525, "IAP", "RNAV (GPS) RWY 17L", "00135R17L.PDF", null, "Y", 30001),
		Record("END", 55800, "IAP", "TACAN RWY 35", "DELETED_JOB.PDF", "D", "N", 11555));

	/// <summary>2612, the 28-day mid-cycle before 2613: every chart it worked is <c>cn_flg</c> Y.</summary>
	private static DtppMetafileDataCollection Dtpp2612() => Dtpp("2612", Effective2612,
		Record("ADH", 53525, "IAP", "RNAV (GPS) RWY 36", "05149R36.PDF", null, "N", 25193),
		Record("END", 30000, "STR", "HOOKD ONE (RNAV)", "00135HOOKD.PDF", null, "N", 50001),
		Record("END", 30000, "STR", "HOOKD ONE (RNAV), CONT.1", "DELETED_JOB.PDF", "D", "Y", 50001),
		Record("END", 50750, "IAP", "ILS OR LOC RWY 17C", "00135IL17C.PDF", "A", "Y", 42731),
		Record("END", 50750, "IAP", "ILS OR LOC RWY 17R", "DELETED_JOB.PDF", "D", "Y", 41479),
		Record("END", 53525, "IAP", "RNAV (GPS) RWY 17L", "DELETED_JOB.PDF", "D", "Y", 30001),
		Record("END", 53525, "IAP", "RNAV (GPS) RWY 17L", "00135R17L.PDF", "A", "Y", 30001),
		Record("END", 55800, "IAP", "TACAN RWY 35", "00135T35.PDF", null, "N", 11555));

	[Fact]
	public void a_fifty_six_day_edition_classifies_each_procedure_by_this_cycles_changes_only()
	{
		ProcedureBuildResult result = ProcedureBuilder.Build(Nasr(), Dtpp2613(), Dtpp2612());

		// cn_flg N: this cycle's own changes.
		Assert.Equal((ProcedureChange.Changed, ProcedureChange.None, (string?)null), Classes(Find(result, "ADH", "RNAV (GPS) RWY 36")));
		Assert.Equal((ProcedureChange.Deleted, ProcedureChange.None, (string?)null), Classes(Find(result, "END", "TACAN RWY 35")));

		// cn_flg Y with no action: unchanged.
		Assert.Equal((ProcedureChange.None, ProcedureChange.None, (string?)null), Classes(Find(result, "END", "ILS OR LOC RWY 17C")));

		// cn_flg Y "D", deleted in 2612.
		Procedure deleted = Find(result, "END", "ILS OR LOC RWY 17R");
		Assert.Equal((ProcedureChange.None, ProcedureChange.Deleted, "2612"), Classes(deleted));
		Assert.Null(deleted.CurrentPdfName);

		// Deleted and re-added in 2612: the chart is current, not Deleted.
		Procedure reAdded = Find(result, "END", "RNAV (GPS) RWY 17L");
		Assert.Equal((ProcedureChange.None, ProcedureChange.Changed, "2612"), Classes(reAdded));
		Assert.Equal("00135R17L.PDF", reAdded.CurrentPdfName);
		Assert.Equal([new ProcedurePage("RNAV (GPS) RWY 17L", "00135R17L.PDF", null)], reAdded.Pages);

		// Only a continuation page, removed in 2612: not a changed page this cycle.
		Assert.Equal((ProcedureChange.None, ProcedureChange.Changed, "2612"), Classes(Find(result, "END", "HOOKD ONE (RNAV)")));
	}

	[Fact]
	public void procedure_changes_lists_a_procedure_with_only_a_carried_change_under_that_change_with_a_note()
	{
		ProcedureServiceResult result = ProcedureService.Run(Nasr(), Dtpp2613(), Dtpp2612(), Settings());

		string markdown = Markdown();
		Assert.Contains(
			"- ADH\r\n" +
			"  - [RNAV (GPS) RWY 36](https://aeronav.faa.gov/d-tpp/2613/compare_pdf/05149R36_cmp.pdf)\r\n" +
			"- END\r\n" +
			"  - Changed:\r\n" +
			"    - [HOOKD ONE (RNAV)](https://aeronav.faa.gov/d-tpp/2613/00135HOOKD.PDF) (unchanged)\r\n" +
			"      - More pages: Page 2 (removed, previous chart not available)\r\n" +
			"      - *Reported in the previous mid-cycle (2612).*\r\n" +
			"    - [RNAV (GPS) RWY 17L](https://aeronav.faa.gov/d-tpp/2613/00135R17L.PDF) (unchanged)\r\n" +
			"      - *Reported in the previous mid-cycle (2612).*\r\n" +
			"  - Deleted:\r\n" +
			"    - ILS OR LOC RWY 17R (previous chart not available)\r\n" +
			"      - *Reported in the previous mid-cycle (2612).*\r\n" +
			"    - [TACAN RWY 35](https://aeronav.faa.gov/d-tpp/2612/00135T35.PDF)\r\n",
			markdown);
		Assert.DoesNotContain("ILS OR LOC RWY 17C", markdown, StringComparison.Ordinal);

		// The counts are this cycle's changes; the carried ones are counted apart.
		Assert.Equal((0, 1, 1, 3), (result.NewCount, result.ChangedCount, result.DeletedCount, result.CarriedCount));
		Assert.Equal(" (and 3 reported in the previous mid-cycle)", result.CarriedCountNote);
	}

	[Fact]
	public void procedures_json_writes_a_carried_change_as_unchanged_and_leaves_out_a_carried_deletion()
	{
		ProcedureService.Run(Nasr(), Dtpp2613(), Dtpp2612(), Settings());

		Dictionary<string, JsonObject> end = JsonProcedures("END");
		Assert.Equal(["HOOKD ONE (RNAV)", "ILS OR LOC RWY 17C", "RNAV (GPS) RWY 17L"], end.Keys.Order());
		Assert.All(end.Values, procedure => Assert.False(procedure.ContainsKey("change")));
		Assert.Equal("https://aeronav.faa.gov/d-tpp/2613/00135R17L.PDF", end["RNAV (GPS) RWY 17L"]["chartUrl"]!.GetValue<string>());
		Assert.False(end["HOOKD ONE (RNAV)"].ContainsKey("continuationUrls"));

		Assert.Equal("Changed", JsonProcedures("ADH")["RNAV (GPS) RWY 36"]["change"]!.GetValue<string>());
	}

	// ---- 2611, a 56-day edition from before TERM 26-07 CN ----

	/// <summary>Before 2613, a 56-day edition's <c>cn_flg</c> Y records showed the mid-cycle's "A" and "C" too.</summary>
	[Fact]
	public void an_older_fifty_six_day_edition_carries_its_cn_flg_y_additions_and_changes()
	{
		DtppMetafileDataCollection dtpp = Dtpp("2611", Effective2611,
			Record("ADH", 53525, "IAP", "RNAV (GPS) RWY 36", "05149R36.PDF", "C", "Y", 25193),
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17C", "00135IL17C.PDF", "A", "Y", 42731),
			Record("END", 53525, "IAP", "RNAV (GPS) RWY 18", "00135R18.PDF", "A", "N", 30002));
		DtppMetafileDataCollection previousDtpp = Dtpp("2610", Effective2610,
			Record("ADH", 53525, "IAP", "RNAV (GPS) RWY 36", "05149R36.PDF", "C", "Y", 25193),
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17C", "00135IL17C.PDF", "A", "Y", 42731));

		ProcedureServiceResult result = ProcedureService.Run(Nasr(), dtpp, previousDtpp, Settings());

		// The FAA publishes a carried change's compare PDF in the mid-cycle's folder only.
		Assert.Contains(
			"- ADH\r\n" +
			"  - [RNAV (GPS) RWY 36](https://aeronav.faa.gov/d-tpp/2610/compare_pdf/05149R36_cmp.pdf)\r\n" +
			"    - *Reported in the previous mid-cycle (2610).*\r\n" +
			"- END\r\n" +
			"  - New:\r\n" +
			"    - [ILS OR LOC RWY 17C](https://aeronav.faa.gov/d-tpp/2611/00135IL17C.PDF)\r\n" +
			"      - *Reported in the previous mid-cycle (2610).*\r\n" +
			"    - [RNAV (GPS) RWY 18](https://aeronav.faa.gov/d-tpp/2611/00135R18.PDF)\r\n",
			Markdown());

		Assert.Equal((1, 0, 0, 2), (result.NewCount, result.ChangedCount, result.DeletedCount, result.CarriedCount));

		// Unchanged this cycle, so no change and no compare PDF.
		JsonObject carriedChange = JsonProcedures("ADH")["RNAV (GPS) RWY 36"];
		Assert.False(carriedChange.ContainsKey("change"));
		Assert.False(carriedChange.ContainsKey("compareUrl"));
		Assert.False(JsonProcedures("END")["ILS OR LOC RWY 17C"].ContainsKey("change"));
		Assert.Equal("New", JsonProcedures("END")["RNAV (GPS) RWY 18"]["change"]!.GetValue<string>());
	}

	// ---- without the previous metafile, and without the metafile's date ----

	[Fact]
	public void without_the_previous_metafile_a_carried_deletion_names_the_cycle_before()
	{
		DtppMetafileDataCollection dtpp = Dtpp("2613", Effective2613,
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17R", "DELETED_JOB.PDF", "D", "Y", 41479));

		Assert.Equal((ProcedureChange.None, ProcedureChange.Deleted, "2612"), Classes(Find(ProcedureBuilder.Build(Nasr(), dtpp, null), "END", "ILS OR LOC RWY 17R")));
	}

	[Fact]
	public void without_the_metafiles_own_date_the_selected_cycle_tells_the_edition()
	{
		DtppMetafileDataCollection dtpp = Dtpp("2613", null,
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17R", "DELETED_JOB.PDF", "D", "Y", 41479));
		AiracCycleInfo cycle2613 = AiracCycleResolver.GetCycle(AiracCyclePosition.Current, new DateOnly(2026, 12, 24));

		Assert.Equal((ProcedureChange.None, ProcedureChange.Deleted, "2612"), Classes(Find(ProcedureBuilder.Build(Nasr(), dtpp, null, cycle2613), "END", "ILS OR LOC RWY 17R")));

		// With neither, the edition is unknown: every action is this cycle's.
		Assert.Equal((ProcedureChange.Deleted, ProcedureChange.None, (string?)null), Classes(Find(ProcedureBuilder.Build(Nasr(), dtpp, null), "END", "ILS OR LOC RWY 17R")));
	}

	[Fact]
	public void the_run_passes_the_selected_cycle_to_the_builder()
	{
		DtppMetafileDataCollection dtpp = Dtpp("2613", null,
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17R", "DELETED_JOB.PDF", "D", "Y", 41479));
		AiracCycleInfo cycle2613 = AiracCycleResolver.GetCycle(AiracCyclePosition.Current, new DateOnly(2026, 12, 24));

		ProcedureServiceResult result = ProcedureService.Run(Nasr(), dtpp, null, Settings(), selectedCycle: cycle2613);

		Assert.Equal((0, 1), (result.DeletedCount, result.CarriedCount));
		Assert.Contains("    - ILS OR LOC RWY 17R (previous chart not available)\r\n      - *Reported in the previous mid-cycle (2612).*\r\n", Markdown());
	}

	// ---- a 28-day edition ----

	[Fact]
	public void in_a_twenty_eight_day_edition_every_cn_flg_y_action_is_this_cycles()
	{
		DtppMetafileDataCollection dtpp = Dtpp("2612", Effective2612,
			Record("ADH", 53525, "IAP", "RNAV (GPS) RWY 36", "05149R36.PDF", "C", "Y", 25193),
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17C", "00135IL17C.PDF", "A", "Y", 42731),
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17R", "DELETED_JOB.PDF", "D", "Y", 41479));
		DtppMetafileDataCollection previousDtpp = Dtpp("2611", Effective2611,
			Record("ADH", 53525, "IAP", "RNAV (GPS) RWY 36", "05149R36.PDF", null, "N", 25193),
			Record("END", 50750, "IAP", "ILS OR LOC RWY 17R", "00135IL17R.PDF", null, "N", 41479));

		ProcedureBuildResult built = ProcedureBuilder.Build(Nasr(), dtpp, previousDtpp);

		Assert.Equal((ProcedureChange.Changed, ProcedureChange.None, (string?)null), Classes(Find(built, "ADH", "RNAV (GPS) RWY 36")));
		Assert.Equal((ProcedureChange.New, ProcedureChange.None, (string?)null), Classes(Find(built, "END", "ILS OR LOC RWY 17C")));
		Assert.Equal((ProcedureChange.Deleted, ProcedureChange.None, (string?)null), Classes(Find(built, "END", "ILS OR LOC RWY 17R")));

		ProcedureServiceResult result = ProcedureService.Run(Nasr(), dtpp, previousDtpp, Settings());

		Assert.Equal((1, 1, 1, 0), (result.NewCount, result.ChangedCount, result.DeletedCount, result.CarriedCount));
		Assert.Equal(string.Empty, result.CarriedCountNote);
		Assert.DoesNotContain("mid-cycle", Markdown(), StringComparison.Ordinal);
	}

	// ---- a deletion the previous metafile already lists ----

	[Fact]
	public void a_deletion_the_previous_metafile_already_lists_is_carried_in_any_edition()
	{
		// 2612 is a 28-day edition, and the deletions are cn_flg N: only the previous metafile says they're repeats.
		DtppMetafileDataCollection dtpp = Dtpp("2612", Effective2612,
			Record("END", 55800, "IAP", "VOR RWY 12", "DELETED_JOB.PDF", "D", "N", 11555),
			Record("END", 55900, "IAP", "VOR-A", "DELETED_JOB.PDF", "D", "N", 11556),
			Record("END", 59000, "IAP", "COPTER RNAV (GPS) 110", "DELETED_JOB.PDF", "D", "N", 11557));
		DtppMetafileDataCollection previousDtpp = Dtpp("2611", Effective2611,
			// The same chart, by name and chart code.
			Record("END", 55800, "IAP", "VOR RWY 12", "DELETED_JOB.PDF", "D", "Y", 99999),
			// The same chart, by procuid: the FAA renamed it.
			Record("END", 55900, "IAP", "VOR/DME-A", "DELETED_JOB.PDF", "D", "Y", 11556),
			// Another page of the same procedure: not this chart.
			Record("END", 59000, "IAP", "COPTER RNAV (GPS) 110, CONT.1", "DELETED_JOB.PDF", "D", "Y", 11557));

		ProcedureBuildResult built = ProcedureBuilder.Build(Nasr(), dtpp, previousDtpp);

		Assert.Equal((ProcedureChange.None, ProcedureChange.Deleted, "2611"), Classes(Find(built, "END", "VOR RWY 12")));
		Assert.Equal((ProcedureChange.None, ProcedureChange.Deleted, "2611"), Classes(Find(built, "END", "VOR-A")));
		Assert.Equal((ProcedureChange.Deleted, ProcedureChange.None, (string?)null), Classes(Find(built, "END", "COPTER RNAV (GPS) 110")));
	}

	private static (ProcedureChange Change, ProcedureChange CarriedChange, string? ReportedInCycle) Classes(Procedure procedure) =>
		(procedure.Change, procedure.CarriedChange, procedure.ReportedInCycle);
}
