using System.Diagnostics;

using FeBuddy.Core.Application.Airac.Airports;
using FeBuddy.Core.Application.Airac.Airports.Models;
using FeBuddy.Core.Application.Airac.Airways;
using FeBuddy.Core.Application.Airac.Airways.Models;
using FeBuddy.Core.Application.Airac.Arrivals;
using FeBuddy.Core.Application.Airac.Arrivals.Models;
using FeBuddy.Core.Application.Airac.ArtccBoundaries;
using FeBuddy.Core.Application.Airac.ArtccBoundaries.Models;
using FeBuddy.Core.Application.Airac.ConcatenateAliases;
using FeBuddy.Core.Application.Airac.ConcatenateAliases.Models;
using FeBuddy.Core.Application.Airac.Departures;
using FeBuddy.Core.Application.Airac.Departures.Models;
using FeBuddy.Core.Application.Airac.Fixes;
using FeBuddy.Core.Application.Airac.Fixes.Models;
using FeBuddy.Core.Application.Airac.Models;
using FeBuddy.Core.Application.Airac.Navaids;
using FeBuddy.Core.Application.Airac.Navaids.Models;
using FeBuddy.Core.Application.Airac.Procedures;
using FeBuddy.Core.Application.Airac.Procedures.Models;
using FeBuddy.Core.Application.Airac.Telephony;
using FeBuddy.Core.Application.Airac.Telephony.Models;
using FeBuddy.Core.Application.Airac.WxStations;
using FeBuddy.Core.Application.Airac.WxStations.Models;
using FeBuddy.Core.Application.Models;
using FeBuddy.Core.Domain.Airac;
using FeBuddy.Core.Domain.Airac.Models;
using FeBuddy.Core.Infrastructure.Credentials;
using FeBuddy.Core.Infrastructure.Dtpp.Models;
using FeBuddy.Core.Infrastructure.FileSystem;
using FeBuddy.Core.Infrastructure.Logging;
using FeBuddy.Core.Infrastructure.Logging.Models;
using FeBuddy.Core.Infrastructure.Nasr.Models;
using FeBuddy.Core.Infrastructure.Telephony.Models;
using FeBuddy.Core.Infrastructure.WxStations.Models;

namespace FeBuddy.Core.Application.Airac;

/// <summary>
/// The AIRAC Service: the GUI calls this once per "Run AIRAC Service". It runs each selected
/// sub-service (Airways, Airports, Departures, Arrivals, NAVAIDs, ARTCC Boundaries, Fixes, Wx
/// Stations, Procedures, Telephony, Add Custom Aliases) against one cycle's NASR data and gathers
/// the results. Four need more than the NASR cycle: Wx Stations and Telephony read data that is
/// not published per cycle at all - aviationweather.gov's station list and the FAA telephony
/// pages - which the run downloads fresh every time (see <see cref="AiracSharedDataLoader"/>);
/// Procedures also needs the selected cycle's (and the previous cycle's) FAA d-TPP Metafile (see
/// <see cref="AiracCycleDataCache.GetDtppAsync"/>); and Add Custom Aliases reads the user's own
/// custom alias files, from this PC or the web (see <see cref="AliasSourceLoader"/>).
/// </summary>
/// <remarks>
/// <para>
/// It never parses NASR data itself. The parsed cycle comes from
/// <see cref="AiracCycleDataCache"/>, which the launch sequence has usually filled already.
/// </para>
/// <para>
/// Every sub-service writes into the same cycle folder
/// (<see cref="AiracServiceSettings.CycleOutputDirectory"/>): the service sets it as each
/// block's <c>OutputDirectory</c>, so the GeoJSON of every sub-service lands in one
/// <c>Geojson</c> folder (see <see cref="AiracOutputPaths"/>).
/// </para>
/// <para>
/// Once every sub-service has run, the alias files the run wrote are checked together for
/// commands more than one line uses (<see cref="DuplicateAliasReport"/>), and
/// <c>Duplicate_Alias_Commands.txt</c> is written into the cycle folder. Then vNAS takes one
/// alias file per facility, so every alias file the run wrote is merged into
/// <c>Aliases\Combined_Alias.txt</c> (<see cref="CombinedAliasFileWriter"/>), followed by the
/// custom alias files while Add Custom Aliases (the Concatenate Aliases block) adds them.
/// </para>
/// <para>
/// Each sub-service's own alias file is saved beside it only while
/// <see cref="AiracServiceSettings.ExportIndividualAliasFiles"/> is on. Otherwise the sub-services write
/// them to a folder of the run's own in FE-Buddy's scratch area, under FE-Buddy's names, and the
/// duplicate check and <c>Combined_Alias.txt</c> read them from there; the folder goes when the run
/// ends. Such a file an earlier run left in <c>Aliases</c> is deleted, so it can't be taken for this
/// run's.
/// </para>
/// <para>
/// A file the user renamed (<see cref="AiracServiceSettings.FileNames"/>) is written under its new
/// name wherever it goes; everything else still knows it by its key, FE-Buddy's name for it. A
/// sub-service's alias file that isn't exported keeps FE-Buddy's name.
/// </para>
/// </remarks>
public static class AiracService
{
	private const string LogSource = "AiracService";

	/// <summary>The Add Custom Aliases (Concatenate Aliases) sub-service's name in progress reports: its tab's title.</summary>
	private const string ConcatenateAliasesName = "Add Custom Aliases";

	/// <summary>The folder in FE-Buddy's scratch area each run's unexported alias files go in, a folder per run.</summary>
	internal const string UnexportedAliasFolder = "AliasFiles";

	/// <summary>
	/// Whether the run's cycle folder already holds anything - an earlier run of the same cycle
	/// wrote there. The GUI asks this before a run, to offer to overwrite or delete those files
	/// (<see cref="AiracServiceSettings.ExistingOutput"/>).
	/// </summary>
	/// <param name="settings">The run's settings.</param>
	/// <returns><see langword="true"/> when the cycle folder exists and is not empty.</returns>
	public static bool HasExistingOutput(AiracServiceSettings settings)
	{
		ArgumentNullException.ThrowIfNull(settings);

		string directory = settings.CycleOutputDirectory;
		return Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any();
	}

	/// <summary>
	/// Runs every selected sub-service, resolving the parsed cycle data for
	/// <see cref="AiracServiceSettings.SelectedCycle"/> from <see cref="AiracCycleDataCache.Instance"/>
	/// (awaiting an in-flight parse rather than starting a second one). When Procedures is selected
	/// its d-TPP Metafiles come from the cache the same way; when Wx Stations or Telephony is
	/// selected, the latest copy of its data is downloaded first (see
	/// <see cref="AiracSharedDataLoader"/>), falling back on the last good copy; and when Add Custom
	/// Aliases is selected and adds them, the custom alias files are read first (see
	/// <see cref="AliasSourceLoader"/>) - one that cannot be read is left out of <c>Combined_Alias.txt</c>
	/// with a warning.
	/// </summary>
	/// <param name="settings">The run's cross-cutting choices and per-sub-service settings blocks.</param>
	/// <param name="progress">Optional per-sub-service progress for the run panel.</param>
	/// <param name="cancellationToken">Cancels the run.</param>
	/// <param name="reviewDuplicates">
	/// Asks the user about duplicated alias commands no saved choice settles, while
	/// <see cref="AiracServiceSettings.ReviewDuplicateAliases"/> is on; without one, they are listed in
	/// <c>Duplicate_Alias_Commands.txt</c>.
	/// </param>
	/// <returns>The aggregated result.</returns>
	/// <exception cref="InvalidOperationException">
	/// Thrown when the selected cycle is not tracked, not published or couldn't be prepared. When its
	/// parse failed, the run fails with the parse's own exception instead.
	/// </exception>
	/// <exception cref="ArgumentException">
	/// Thrown when <see cref="AiracServiceSettings.OutputDirectory"/> is blank, or a new name in
	/// <see cref="AiracServiceSettings.FileNames"/> can't be used. Nothing is deleted or written then.
	/// </exception>
	/// <exception cref="IOException">
	/// Thrown when <see cref="ExistingOutputAction.DeleteExisting"/> cannot delete the cycle
	/// folder. Nothing is written in that case, but the files deleted before the failure stay deleted.
	/// </exception>
	public static async Task<AiracServiceResult> RunAsync(
		AiracServiceSettings settings,
		IProgress<AiracServiceProgress>? progress = null,
		CancellationToken cancellationToken = default,
		DuplicateAliasReviewer? reviewDuplicates = null)
	{
		ArgumentNullException.ThrowIfNull(settings);

		// The service opens once the current cycle is ready, so the cycle picked can still be loading:
		// the run waits for it, and says so.
		string cycleId = settings.SelectedCycle.AiracCycleId;
		progress?.Report(new AiracServiceProgress("AIRAC", AiracCycleDataCache.Instance.GetEntry(cycleId) is { State: not CycleDataState.Ready }
			? $"Loading AIRAC {cycleId}…"
			: $"Loading parsed data for cycle {cycleId}"));
		NasrCsvDataCollection nasrData = await AiracCycleDataCache.Instance
			.GetAsync(settings.SelectedCycle.AiracCycleId, cancellationToken)
			.ConfigureAwait(false);

		List<ServiceMessage> supplementalMessages = [];
		WxStationDataCollection? wxStationData = null;
		TelephonyDataCollection? telephonyData = null;

		if (settings.WxStations is not null)
		{
			progress?.Report(new AiracServiceProgress("AIRAC", "Downloading the latest Wx station data"));
			AiracSharedDataLoadResult<WxStationDataCollection> loaded =
				await AiracSharedDataLoader.LoadWxStationsAsync(cancellationToken).ConfigureAwait(false);

			wxStationData = loaded.Data;
			supplementalMessages.AddRange(loaded.Messages);
		}

		if (settings.Telephony is not null)
		{
			bool includeVatsimRadar = TelephonySettingsParser.IncludesVatsimRadarList(settings.Telephony);

			progress?.Report(new AiracServiceProgress("AIRAC", includeVatsimRadar
				? "Downloading the latest FAA telephony pages and virtual airline list"
				: "Downloading the latest FAA telephony pages"));
			AiracSharedDataLoadResult<TelephonyDataCollection> loaded =
				await AiracSharedDataLoader.LoadTelephonyAsync(includeVatsimRadar, cancellationToken).ConfigureAwait(false);

			telephonyData = loaded.Data;
			supplementalMessages.AddRange(loaded.Messages);
		}

		DtppMetafileDataCollection? dtppData = null;
		DtppMetafileDataCollection? previousDtppData = null;
		NasrCsvDataCollection? previousNasrData = null;

		if (settings.Procedures is not null)
		{
			progress?.Report(new AiracServiceProgress("AIRAC", $"Loading d-TPP Metafile data for cycle {settings.SelectedCycle.AiracCycleId}"));
			dtppData = await AiracCycleDataCache.Instance
				.GetDtppAsync(settings.SelectedCycle.AiracCycleId, cancellationToken)
				.ConfigureAwait(false);

			// The previous cycle's metafile is what links a procedure the selected cycle deletes
			// back to the chart it last had (see AiracSupplementalData.PreviousDtpp) - it may not be
			// one of the three cycles the cache tracks, in which case GetDtppAsync just answers null.
			// Just after launch the previous cycle can still be downloading: GetDtppAsync waits for it.
			AiracCycleInfo previousCycle = AiracCycleResolver.GetCycle(AiracCyclePosition.Previous, asOfUtc: settings.SelectedCycle.EffectiveDateUtc);

			progress?.Report(new AiracServiceProgress("AIRAC", $"Loading d-TPP Metafile data for cycle {previousCycle.AiracCycleId}"));
			previousDtppData = await AiracCycleDataCache.Instance
				.GetDtppAsync(previousCycle.AiracCycleId, cancellationToken)
				.ConfigureAwait(false);

			// The routes a changed or deleted departure or arrival had, for the rule that adds those with
			// a fix in the user's facility: only when it's used, and only from the cache.
			if (ProcedureSettingsParser.IncludesProceduresWithFixInFacility(settings.Procedures))
			{
				previousNasrData = await TryGetCachedNasrAsync(previousCycle.AiracCycleId, cancellationToken).ConfigureAwait(false);
			}
		}

		IReadOnlyList<AliasSourceLoad>? customAliasFiles = null;

		if (settings.ConcatenateAliases is not null)
		{
			ConcatenateAliasesSettingsParseResult parsed = ConcatenateAliasesSettingsParser.Parse(settings.ConcatenateAliases);
			supplementalMessages.AddRange(parsed.Messages);

			if (parsed.AddsCustomFiles)
			{
				progress?.Report(new AiracServiceProgress(ConcatenateAliasesName, "Reading your custom alias files"));

				customAliasFiles = await AliasSourceLoader
					.LoadAllAsync(parsed.Sources, CredentialStore.Default, cancellationToken: cancellationToken)
					.ConfigureAwait(false);
			}
		}

		AiracSupplementalData supplementalData = new()
		{
			WxStations = wxStationData,
			Telephony = telephonyData,
			Dtpp = dtppData,
			PreviousDtpp = previousDtppData,
			PreviousNasr = previousNasrData,
			CustomAliasFiles = customAliasFiles,
			Messages = supplementalMessages,
		};

		return await RunAsync(settings, nasrData, supplementalData, progress, cancellationToken, reviewDuplicates).ConfigureAwait(false);
	}

	/// <summary>
	/// A cycle's parsed NASR data when the cache has it or is loading it, or <see langword="null"/>:
	/// a cycle it doesn't track, or one that failed, isn't published, or wasn't loaded (a dev launch
	/// can leave one out) is never downloaded or parsed for this.
	/// </summary>
	private static async Task<NasrCsvDataCollection?> TryGetCachedNasrAsync(string cycleId, CancellationToken cancellationToken)
	{
		if (AiracCycleDataCache.Instance.GetEntry(cycleId) is not { } entry
			|| !(entry.State == CycleDataState.Ready || AiracCycleDataCache.Instance.IsLoading(entry)))
		{
			return null;
		}

		try
		{
			return await AiracCycleDataCache.Instance.GetAsync(cycleId, cancellationToken).ConfigureAwait(false);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			// Optional data: a parse that failed (its parser's own exception) mustn't fail the run.
			AppLog.Warning(LogSource, $"Cycle {cycleId}'s NASR data couldn't be loaded for Procedure Charts: {ex.Message}");
			return null;
		}
	}

	/// <summary>
	/// Runs every selected sub-service against the supplied parsed cycle data and supplemental
	/// data (Wx station data, the FAA telephony pages, the FAA d-TPP Metafiles when Procedures is
	/// selected, and the custom alias files when Add Custom Aliases adds them). The other
	/// <c>RunAsync</c> loads all of that first, then calls this.
	/// </summary>
	/// <param name="settings">The run's cross-cutting choices and per-sub-service settings blocks.</param>
	/// <param name="nasrData">
	/// The parsed NASR CSV data for <see cref="AiracServiceSettings.SelectedCycle"/>.
	/// </param>
	/// <param name="supplementalData">
	/// The Wx station, telephony and d-TPP Metafile data and the custom alias files the selected
	/// sub-services need beyond the NASR data, and what getting it produced for the Review tab
	/// (added to the run's messages).
	/// </param>
	/// <param name="progress">Optional per-sub-service progress for the run panel.</param>
	/// <param name="cancellationToken">Cancels before the next sub-service starts.</param>
	/// <param name="reviewDuplicates">
	/// Asks the user about duplicated alias commands no saved choice settles, while
	/// <see cref="AiracServiceSettings.ReviewDuplicateAliases"/> is on; without one, they are listed in
	/// <c>Duplicate_Alias_Commands.txt</c>.
	/// </param>
	/// <returns>The aggregated result: each sub-service's result plus a combined warning list.</returns>
	/// <exception cref="ArgumentException">
	/// Thrown when <see cref="AiracServiceSettings.OutputDirectory"/> is blank, or a new name in
	/// <see cref="AiracServiceSettings.FileNames"/> can't be used. Nothing is deleted or written then.
	/// </exception>
	/// <exception cref="IOException">
	/// Thrown when <see cref="ExistingOutputAction.DeleteExisting"/> cannot delete the cycle
	/// folder (a file in it is open elsewhere, say). Nothing is written in that case, but the
	/// files deleted before the failure stay deleted.
	/// </exception>
	public static async Task<AiracServiceResult> RunAsync(
		AiracServiceSettings settings,
		NasrCsvDataCollection nasrData,
		AiracSupplementalData supplementalData,
		IProgress<AiracServiceProgress>? progress = null,
		CancellationToken cancellationToken = default,
		DuplicateAliasReviewer? reviewDuplicates = null)
	{
		ArgumentNullException.ThrowIfNull(settings);
		ArgumentNullException.ThrowIfNull(nasrData);
		ArgumentNullException.ThrowIfNull(supplementalData);
		ArgumentException.ThrowIfNullOrWhiteSpace(settings.OutputDirectory, nameof(settings));

		// Before anything is deleted or written: a new name that can't be used stops the run here.
		OutputFileNamesParseResult fileNamesParse = OutputFileNamesParser.Parse(settings.FileNames);

		// A sub-service's own alias file that isn't exported is written to a folder of the run's own in
		// FE-Buddy's scratch area, which goes when the run ends - finished, failed or cancelled.
		string? unexportedAliasDirectory = settings.ExportIndividualAliasFiles ? null : TempWorkspace.NewJobDirectory(UnexportedAliasFolder);

		try
		{
			return await RunSubServicesAsync(settings, nasrData, supplementalData, fileNamesParse, unexportedAliasDirectory, progress, reviewDuplicates, cancellationToken)
				.ConfigureAwait(false);
		}
		finally
		{
			if (unexportedAliasDirectory is not null)
			{
				TempWorkspace.DeleteQuietly(unexportedAliasDirectory);
			}
		}
	}

	/// <summary>
	/// The run itself (<see cref="RunAsync(AiracServiceSettings, NasrCsvDataCollection, AiracSupplementalData, IProgress{AiracServiceProgress}?, CancellationToken, DuplicateAliasReviewer?)"/>),
	/// once the new file names are known to be usable. <paramref name="unexportedAliasDirectory"/> is where the
	/// sub-services' own alias files go when they aren't exported; <see langword="null"/> when they are.
	/// </summary>
	private static async Task<AiracServiceResult> RunSubServicesAsync(
		AiracServiceSettings settings,
		NasrCsvDataCollection nasrData,
		AiracSupplementalData supplementalData,
		OutputFileNamesParseResult fileNamesParse,
		string? unexportedAliasDirectory,
		IProgress<AiracServiceProgress>? progress,
		DuplicateAliasReviewer? reviewDuplicates,
		CancellationToken cancellationToken)
	{
		OutputFileNames fileNames = fileNamesParse.FileNames;
		string combinedAliasFileName = fileNames.FileName(AiracOutputPaths.CombinedAliasFileName);

		// What the sub-services write under: each alias file that isn't exported keeps FE-Buddy's name, so
		// Combined_Alias.txt and the duplicate report name its section that way.
		OutputFileNames runFileNames = unexportedAliasDirectory is null ? fileNames : fileNames.WithUnexportedAliasFilesIn(unexportedAliasDirectory);

		Stopwatch stopwatch = Stopwatch.StartNew();
		string outputDirectory = settings.CycleOutputDirectory;
		bool anySelected = settings.Airways is not null || settings.Airports is not null
			|| settings.Departures is not null || settings.Arrivals is not null || settings.Navaids is not null
			|| settings.ArtccBoundaries is not null || settings.Fixes is not null || settings.WxStations is not null
			|| settings.Procedures is not null || settings.Telephony is not null
			|| settings.ConcatenateAliases is not null;

		// What getting the downloaded data produced (a fresh copy, an older copy and its age, or none)
		// leads the run's messages, so the Review tab says it before anything built from that data.
		// A GitHub token that downloaded a custom alias file and expires soon is warned about once.
		List<ServiceMessage> messages =
		[
			.. supplementalData.Messages,
			.. fileNamesParse.Messages,
			.. (supplementalData.CustomAliasFiles ?? [])
				.Select(load => load.CredentialWarning)
				.OfType<string>()
				.Distinct(StringComparer.Ordinal)
				.Select(warning => new ServiceMessage(LogLevel.Warning, ConcatenateAliasesName, warning) { IsAdvisory = true }),
		];

		foreach (ServiceMessage message in messages)
		{
			AppLog.Write(message.Level, message.Source, message.Text);
		}

		// Only when there is something to write: a run with nothing selected must not empty the
		// folder and leave it that way.
		if (anySelected && settings.ExistingOutput == ExistingOutputAction.DeleteExisting && Directory.Exists(outputDirectory))
		{
			progress?.Report(new AiracServiceProgress("AIRAC", $"Deleting the files already in {outputDirectory}"));

			// Off the caller's thread: a Departures or Arrivals run leaves thousands of files, and
			// the GUI awaits this from its UI thread.
			await Task.Run(() => Directory.Delete(outputDirectory, recursive: true), cancellationToken).ConfigureAwait(false);
			AppLog.Info(LogSource, $"Deleted the earlier output in '{outputDirectory}' before the run.");
		}

		AirwayServiceResult? airwaysResult = await RunSubServiceAsync(
			settings.Airways, "Airways", "Building airway GeoJSON and alias output",
			block => AirwayService.Run(nasrData, block, runFileNames),
			result => $"{result.AirwayCount} airway(s), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		AirportServiceResult? airportsResult = await RunSubServiceAsync(
			settings.Airports, "Airports", "Building airport GeoJSON and alias output",
			block => AirportService.Run(nasrData, block, runFileNames),
			result => $"{result.AirportCount} airport(s), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		DepartureServiceResult? departuresResult = await RunSubServiceAsync(
			settings.Departures, "Departures", "Building departure procedure GeoJSON and alias output",
			block => DepartureService.Run(nasrData, block, runFileNames),
			result => $"{result.AirportProcedureCount} airport procedure(s), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		ArrivalServiceResult? arrivalsResult = await RunSubServiceAsync(
			settings.Arrivals, "Arrivals", "Building arrival procedure GeoJSON and alias output",
			block => ArrivalService.Run(nasrData, block, runFileNames),
			result => $"{result.AirportProcedureCount} airport procedure(s), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		NavaidServiceResult? navaidsResult = await RunSubServiceAsync(
			settings.Navaids, "NAVAIDs", "Building NAVAID GeoJSON and alias output",
			block => NavaidService.Run(nasrData, block, runFileNames),
			result => $"{result.NavaidCount} NAVAID(s), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		ArtccBoundaryServiceResult? artccBoundariesResult = await RunSubServiceAsync(
			settings.ArtccBoundaries, "ARTCC Boundaries", "Building ARTCC boundary GeoJSON output",
			block => ArtccBoundaryService.Run(nasrData, block, runFileNames),
			result => $"{result.LocationCount} ARTCC(s), {result.RingCount} boundary line(s), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		FixServiceResult? fixesResult = await RunSubServiceAsync(
			settings.Fixes, "Fixes", "Building fix GeoJSON output",
			block => FixService.Run(nasrData, block, runFileNames),
			result => $"{result.FixCount} fix(es), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		WxStationServiceResult? wxStationsResult = await RunSubServiceAsync(
			settings.WxStations, "Wx Stations", "Building weather station GeoJSON output",
			block => WxStationService.Run(supplementalData.WxStations, block, runFileNames),
			result => $"{result.StationCount} station(s), {result.GeojsonFilesWritten.Count} GeoJSON file(s)").ConfigureAwait(false);

		ProcedureServiceResult? proceduresResult = await RunSubServiceAsync(
			settings.Procedures, "Procedure Charts", "Building procedure publication documents",
			block => ProcedureService.Run(
				nasrData, supplementalData.Dtpp, supplementalData.PreviousDtpp, block, runFileNames, supplementalData.PreviousNasr, settings.SelectedCycle),
			result => $"{result.AirportCount} airport(s), {result.NewCount + result.ChangedCount + result.DeletedCount} change(s){result.CarriedCountNote}, "
				+ $"{result.FilesWritten.Count} document(s)"
				+ (result.AliasFilePath is not null ? $", {result.AliasCommandCount} FAA Chart Recall command(s)" : string.Empty)).ConfigureAwait(false);

		TelephonyServiceResult? telephonyResult = await RunSubServiceAsync(
			settings.Telephony, "Telephony", "Building the telephony alias file",
			block => TelephonyService.Run(supplementalData.Telephony, block, runFileNames),
			result => $"{result.AliasCommandCount} command(s), {result.MergedCommandCount} showing more than one operator").ConfigureAwait(false);

		// Every alias file this run wrote, in the order the sub-services ran: checked together for
		// commands two lines share, then combined. Each is known by its key - FE-Buddy's name for it -
		// whatever the user named it.
		(string Key, string? Path)[] aliasOutputs =
		[
			(AirwayOutputFiles.Alias, airwaysResult?.AliasFilePath),
			(AirportOutputFiles.Alias, airportsResult?.AliasFilePath),
			(DepartureOutputFiles.Alias, departuresResult?.AliasFilePath),
			(ArrivalOutputFiles.Alias, arrivalsResult?.AliasFilePath),
			(NavaidOutputFiles.Alias, navaidsResult?.AliasFilePath),
			(ProcedureOutputFiles.Alias, proceduresResult?.AliasFilePath),
			(TelephonyOutputFiles.Alias, telephonyResult?.AliasFilePath),
		];

		AliasFileWritten[] aliasFiles = [.. aliasOutputs
			.Where(output => output.Path is not null)
			.Select(output => new AliasFileWritten(output.Key, output.Path!))];

		// vNAS takes one alias file, so every run that writes an alias file writes Combined_Alias.txt: those
		// files, then the user's own custom alias files while Add Custom Aliases adds them. A run that
		// writes no alias file leaves an earlier one alone, like any other earlier file ("Overwrite
		// files") - unless Add Custom Aliases is in it, with custom files of its own to combine.
		bool combine = aliasFiles.Length > 0 || settings.ConcatenateAliases is not null;

		// Beside this run's Combined_Alias.txt, a sub-service's alias file an earlier run left could be taken for
		// this run's, so a run that doesn't export them deletes them, under either name.
		if (combine && unexportedAliasDirectory is not null && DeleteEarlierAliasFiles(outputDirectory, fileNames) is { } deletedEarlier)
		{
			AddMessage(deletedEarlier);
		}

		DuplicateAliasReportResult? duplicateAliasReport = null;
		DuplicateAliasOutcome duplicateOutcome = new([], [], Stopped: false);

		if (aliasFiles.Length > 0)
		{
			cancellationToken.ThrowIfCancellationRequested();
			progress?.Report(new AiracServiceProgress("AIRAC", "Checking the alias files for duplicate commands"));

			// The user's choices first, so the report lists only what is left - or everything, when
			// the user stopped the run.
			duplicateOutcome = await SettleDuplicatesAsync(
				aliasFiles, nasrData, settings, supplementalData, reviewDuplicates, progress, messages, cancellationToken).ConfigureAwait(false);

			// A file that isn't exported is named as its section of Combined_Alias.txt - unless the run stopped
			// here, and no Combined_Alias.txt is written.
			string? sectionsOf = unexportedAliasDirectory is not null && !duplicateOutcome.Stopped ? combinedAliasFileName : null;

			duplicateAliasReport = await Task.Run(
				() => DuplicateAliasReport.Write(
					aliasFiles, nasrData, settings.SelectedCycle.AiracCycleId, outputDirectory, settings.PrimaryFacility, DateTime.UtcNow,
					fileNames.FileName(AiracOutputPaths.DuplicateAliasReportFileName), sectionsOf),
				cancellationToken).ConfigureAwait(false);

			AddMessage(DuplicateAliasMessage(duplicateAliasReport, aliasFiles.Length));

			if (duplicateOutcome.Stopped)
			{
				// Nothing the user didn't choose for goes out: this run's alias files go, and so does
				// a combined file an earlier run left, which they would have replaced.
				foreach (AliasFileWritten file in aliasFiles)
				{
					File.Delete(file.FilePath);
				}

				string earlier = CombinedAliasFileWriter.DeleteEarlierFile(outputDirectory, combinedAliasFileName).Sentence;

				AddMessage(new ServiceMessage(LogLevel.Warning, LogSource,
					$"You stopped the run at the duplicate alias commands, so it saved no alias file and no {combinedAliasFileName}.{earlier} " +
					$"The duplicates are listed in {Path.GetFileName(duplicateAliasReport.FilePath)}; the other files the run wrote are in the cycle folder.")
				{ IsAdvisory = true });
			}
		}

		string progressName = settings.ConcatenateAliases is not null ? ConcatenateAliasesName : "AIRAC";
		CombinedAliasResult? combinedAliasResult = null;

		if (duplicateOutcome.Stopped)
		{
			progress?.Report(new AiracServiceProgress(progressName, $"Stopped at the duplicate alias commands, so {combinedAliasFileName} was not written.", 100));
		}
		else if (combine)
		{
			cancellationToken.ThrowIfCancellationRequested();
			progress?.Report(new AiracServiceProgress(progressName, $"Writing {combinedAliasFileName}"));

			IReadOnlyList<AliasSourceLoad> customFiles = supplementalData.CustomAliasFiles ?? [];
			string[] feBuddyFiles = [.. aliasFiles.Select(file => file.FilePath)];

			combinedAliasResult = await Task.Run(
				() => CombinedAliasFileWriter.Write(customFiles, feBuddyFiles, settings.SelectedCycle.AiracCycleId, outputDirectory, combinedAliasFileName),
				cancellationToken).ConfigureAwait(false);

			messages.AddRange(combinedAliasResult.Messages);

			string summary = combinedAliasResult.FilePath is null
				? $"{combinedAliasFileName} not written."
				: $"{combinedAliasFileName}: {combinedAliasResult.FeBuddyCommandCount:N0} command(s) from {combinedAliasResult.FeBuddyFiles.Count} " +
					$"FE-Buddy alias file(s), then {combinedAliasResult.CustomCommandCount:N0} custom command(s).";

			progress?.Report(new AiracServiceProgress(progressName, summary, 100));
		}

		// An alias file that wasn't exported was only ever in the scratch folder, and one the user stopped the run
		// over is gone: either way no sub-service's result names it, so nothing in the review links to it.
		if (unexportedAliasDirectory is not null || duplicateOutcome.Stopped)
		{
			airwaysResult = airwaysResult is null ? null : airwaysResult with { AliasFilePath = null };
			airportsResult = airportsResult is null ? null : airportsResult with { AliasFilePath = null };
			departuresResult = departuresResult is null ? null : departuresResult with { AliasFilePath = null };
			arrivalsResult = arrivalsResult is null ? null : arrivalsResult with { AliasFilePath = null };
			navaidsResult = navaidsResult is null ? null : navaidsResult with { AliasFilePath = null };
			proceduresResult = proceduresResult is null ? null : proceduresResult with { AliasFilePath = null };
			telephonyResult = telephonyResult is null ? null : telephonyResult with { AliasFilePath = null };
		}

		if (!anySelected)
		{
			const string message = "AIRAC Service run requested with no sub-service selected; nothing to do.";
			messages.Add(new ServiceMessage(LogLevel.Warning, LogSource, message));
			AppLog.Warning(LogSource, message);
		}

		stopwatch.Stop();

		return new AiracServiceResult
		{
			Messages = messages,
			Elapsed = stopwatch.Elapsed,
			OutputDirectory = outputDirectory,
			DuplicateAliasReport = duplicateAliasReport,
			DuplicateAliasChoicesMade = duplicateOutcome.Made,
			UnusedDuplicateAliasChoices = duplicateOutcome.Unused,
			StoppedAtDuplicateReview = duplicateOutcome.Stopped,
			Airways = airwaysResult,
			Airports = airportsResult,
			Departures = departuresResult,
			Arrivals = arrivalsResult,
			Navaids = navaidsResult,
			ArtccBoundaries = artccBoundariesResult,
			Fixes = fixesResult,
			WxStations = wxStationsResult,
			Procedures = proceduresResult,
			Telephony = telephonyResult,
			CombinedAlias = combinedAliasResult,
			IndividualAliasFilesExported = unexportedAliasDirectory is null,
		};

		// Runs one sub-service if it was selected (its settings block is not null), reporting
		// start and finish to the run panel and the log. Null when it was not selected.
		async Task<TResult?> RunSubServiceAsync<TResult>(
			IReadOnlyDictionary<string, string>? block,
			string name,
			string startMessage,
			Func<IReadOnlyDictionary<string, string>, TResult> run,
			Func<TResult, string> summarize)
			where TResult : ServiceResult
		{
			if (block is null)
			{
				return null;
			}

			cancellationToken.ThrowIfCancellationRequested();

			AppLog.Info(LogSource, $"AIRAC Service: running {name} for cycle {settings.SelectedCycle.AiracCycleId}.");
			progress?.Report(new AiracServiceProgress(name, startMessage));

			// Keys match ignoring case whatever dictionary the caller built. Every sub-service
			// writes into the one cycle folder, whatever the block said.
			Dictionary<string, string> caseInsensitive = new(block, StringComparer.OrdinalIgnoreCase)
			{
				["OutputDirectory"] = outputDirectory,
			};

			TResult result = await Task.Run(() => run(caseInsensitive), cancellationToken).ConfigureAwait(false);

			messages.AddRange(result.Messages);

			string summary = $"{name} complete: {summarize(result)}.";
			progress?.Report(new AiracServiceProgress(name, summary, 100));
			AppLog.Success(LogSource, summary);

			return result;
		}

		void AddMessage(ServiceMessage message)
		{
			messages.Add(message);
			AppLog.Write(message.Level, message.Source, message.Text);
		}
	}

	/// <summary>
	/// Makes the user's choices for the run's duplicated alias commands (issue #318). Saved choices that
	/// settle a command are made as they are. While <see cref="AiracServiceSettings.ReviewDuplicateAliases"/>
	/// is on, the run then stops - before any alias file is final - for the user to choose for the
	/// rest; otherwise those are left for <c>Duplicate_Alias_Commands.txt</c>.
	/// </summary>
	/// <returns>The choices made in the review, the saved ones no duplicate needed, and whether the user stopped the run.</returns>
	private static async Task<DuplicateAliasOutcome> SettleDuplicatesAsync(
		AliasFileWritten[] aliasFiles,
		NasrCsvDataCollection nasrData,
		AiracServiceSettings settings,
		AiracSupplementalData supplementalData,
		DuplicateAliasReviewer? reviewDuplicates,
		IProgress<AiracServiceProgress>? progress,
		List<ServiceMessage> messages,
		CancellationToken cancellationToken)
	{
		IReadOnlyList<DuplicateAliasCommand> duplicates = await Task.Run(
			() => DuplicateAliasReport.Find(aliasFiles, nasrData), cancellationToken).ConfigureAwait(false);

		// A choice for a file this run didn't write isn't "unused": its file is just not in the run.
		DuplicateAliasRule[] forThisRun = [.. settings.DuplicateAliasChoices.Where(choice =>
			aliasFiles.Any(file => file.FileKey.Equals(choice.FileKey, StringComparison.OrdinalIgnoreCase)))];

		if (duplicates.Count == 0)
		{
			ReportUnused(forThisRun);
			return new DuplicateAliasOutcome([], forThisRun, Stopped: false);
		}

		// A new command must not be one any line of the run uses - the custom alias files' included.
		string[] customTexts = [.. (supplementalData.CustomAliasFiles ?? []).Where(file => file.Succeeded).Select(file => file.Text!)];
		HashSet<string> taken = await Task.Run(
			() => DuplicateAliasChoices.CommandsIn(aliasFiles, customTexts), cancellationToken).ConfigureAwait(false);

		DuplicateAliasPlan plan = DuplicateAliasChoices.Plan(duplicates, forThisRun, taken);
		List<DuplicateAliasRule> toMake = [.. plan.Settled.SelectMany(settled => settled.Choices)];
		IReadOnlyList<DuplicateAliasRule> made = [];
		int settledCount = plan.Settled.Count;

		if (plan.Unsettled.Count > 0 && settings.ReviewDuplicateAliases && reviewDuplicates is not null)
		{
			cancellationToken.ThrowIfCancellationRequested();
			progress?.Report(new AiracServiceProgress("AIRAC", $"Waiting for your choices on {plan.Unsettled.Count:N0} duplicate alias command(s)"));

			HashSet<string> takenNow = new(taken.Concat(DuplicateAliasChoices.NewCommands(toMake)), StringComparer.OrdinalIgnoreCase);
			DuplicateAliasRule[] savedForThese = [.. forThisRun.Where(choice =>
				plan.Unsettled.Any(duplicate => duplicate.Lines.Any(line => choice.IsFor(duplicate.Command, line))))];

			IReadOnlyList<DuplicateAliasRule>? answer = await reviewDuplicates(
				new DuplicateAliasReview(plan.Unsettled, savedForThese, takenNow), cancellationToken).ConfigureAwait(false);

			if (answer is null)
			{
				return new DuplicateAliasOutcome([], plan.Unused, Stopped: true);
			}

			// The reviewer checks each choice as it is made; a command its answer still doesn't
			// settle stays a duplicate, for the report.
			DuplicateAliasPlan chosen = DuplicateAliasChoices.Plan(plan.Unsettled, answer, takenNow);
			made = [.. chosen.Settled.SelectMany(settled => settled.Choices)];
			toMake.AddRange(made);
			settledCount += chosen.Settled.Count;
		}

		if (toMake.Count > 0)
		{
			(int leftOut, int renamed) = await Task.Run(
				() => DuplicateAliasChoices.Apply(aliasFiles, toMake), cancellationToken).ConfigureAwait(false);

			Add(new ServiceMessage(LogLevel.Info, LogSource,
				$"Your choices settled {settledCount:N0} duplicate alias command(s): {leftOut:N0} line(s) left out and {renamed:N0} renamed." +
				(made.Count > 0 ? " The choices you just made are saved for later runs." : string.Empty))
			{ IsAdvisory = true });
		}

		ReportUnused(plan.Unused);
		return new DuplicateAliasOutcome(made, plan.Unused, Stopped: false);

		void ReportUnused(IReadOnlyList<DuplicateAliasRule> unused)
		{
			if (unused.Count > 0)
			{
				Add(new ServiceMessage(LogLevel.Info, LogSource,
					$"{unused.Count:N0} saved choice(s) for duplicate alias commands matched no duplicate in this run, so they weren't used. " +
					"Remove them on the Preview Settings tab if you no longer need them.")
				{ IsAdvisory = true });
			}
		}

		void Add(ServiceMessage message)
		{
			messages.Add(message);
			AppLog.Write(message.Level, message.Source, message.Text);
		}
	}

	/// <summary>
	/// Deletes each sub-service's own alias file an earlier run left in the cycle's <c>Aliases</c> folder, under
	/// FE-Buddy's name and under the one the File Names tab gives it: for a run that doesn't export them.
	/// </summary>
	/// <returns>One advisory saying what was deleted, or couldn't be; <see langword="null"/> when there was none.</returns>
	private static ServiceMessage? DeleteEarlierAliasFiles(string outputDirectory, OutputFileNames fileNames)
	{
		string directory = AiracOutputPaths.AliasDirectory(outputDirectory);
		List<string> deleted = [];
		List<string> notDeleted = [];
		string? problem = null;

		foreach (string name in AiracOutputPaths.SubServiceAliasFileKeys
			.SelectMany(key => new[] { OutputFileNames.DefaultFileName(key), fileNames.FileName(key) })
			.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			string path = Path.Combine(directory, name);

			if (!File.Exists(path))
			{
				continue;
			}

			try
			{
				File.Delete(path);
				deleted.Add(name);
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
			{
				notDeleted.Add(name);
				problem ??= ex.Message;
			}
		}

		if (notDeleted.Count > 0)
		{
			return new ServiceMessage(LogLevel.Warning, LogSource,
				$"{Names(notDeleted)}, which an earlier run left in {AiracOutputPaths.AliasFolder}, could not be deleted ({problem}): " +
				$"{(notDeleted.Count == 1 ? "it isn't" : "they aren't")} this run's, so don't upload {(notDeleted.Count == 1 ? "it" : "them")}." +
				(deleted.Count > 0 ? $" {Names(deleted)} {(deleted.Count == 1 ? "was" : "were")} deleted." : string.Empty))
			{ IsAdvisory = true };
		}

		return deleted.Count == 0 ? null : new ServiceMessage(LogLevel.Info, LogSource,
			$"{Names(deleted)}, which an earlier run left in {AiracOutputPaths.AliasFolder}, {(deleted.Count == 1 ? "was" : "were")} deleted " +
			$"so {(deleted.Count == 1 ? "it" : "they")} can't be taken for this run's.")
		{ IsAdvisory = true };

		static string Names(List<string> names) =>
			names.Count == 1 ? names[0] : $"{string.Join(", ", names[..^1])} and {names[^1]}";
	}

	/// <summary>What <see cref="SettleDuplicatesAsync"/> did.</summary>
	/// <param name="Made">The choices the user made when the run stopped for them, to save.</param>
	/// <param name="Unused">The saved choices for no duplicated command of this run's.</param>
	/// <param name="Stopped">Whether the user stopped the run instead.</param>
	private sealed record DuplicateAliasOutcome(IReadOnlyList<DuplicateAliasRule> Made, IReadOnlyList<DuplicateAliasRule> Unused, bool Stopped);

	/// <summary>
	/// What the run panel says about the duplicate alias report: an advisory warning when there is
	/// something to fix, otherwise a note that the files were checked.
	/// </summary>
	private static ServiceMessage DuplicateAliasMessage(DuplicateAliasReportResult report, int fileCount)
	{
		if (report.Duplicates.Count == 0)
		{
			return new ServiceMessage(LogLevel.Info, LogSource,
				$"No duplicate alias commands in the {fileCount} alias file(s) this run wrote.");
		}

		return new ServiceMessage(LogLevel.Warning, LogSource,
			$"{report.Duplicates.Count:N0} alias command(s) are used by more than one line of this run's alias files, so CRC can only run " +
			$"one of each. They are listed by ARTCC in {Path.GetFileName(report.FilePath)} in the cycle folder.")
		{
			IsAdvisory = true
		};
	}
}
