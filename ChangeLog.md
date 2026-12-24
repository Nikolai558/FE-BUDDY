# Change log

Every FE-BUDDY 3.x release, newest first. When a release is made, its section here becomes the
"Change log" part of its GitHub release notes, which is also what FE-BUDDY's update window shows.
FE-BUDDY 2.x's history is in the [2.x change log](https://github.com/Nikolai558/FE-BUDDY/blob/2.9.3/ChangeLog.md).

<!--
  Adding an entry: put one bullet under "## Unreleased" in the same pull request as the change,
  under the "### " heading it belongs to (add the heading if it isn't there yet; after a release,
  "## Unreleased" starts empty, with no headings). Headings used so far: Updates, Dashboard,
  AIRAC Service, File Conversions, Map, Info, Settings, Installing and uninstalling, Look and feel,
  Dev notes (always last).
  Write it for users, not developers: what changed and why they care, in one line. Issue numbers
  become links ("Bug #215 - ..."). Put developer-only changes under "### Dev notes". Link
  a doc at the release's tag (blob/<version>/docs/...), never at a branch.
  Sections are separated by a "---" line, with a blank line above and below it (without the blank
  line above, Markdown turns the line before it into a heading). The release notes leave it out.
  Full guide: docs/Developers/RELEASING.md.
-->
## Unreleased

---

## 3.0.0
The first stable release of FE-BUDDY 3. It's the same as 3.0.0-beta.16: nothing has changed since.
Everything new in 3.x is listed under its pre-releases in the
[change log](https://github.com/Nikolai558/FE-BUDDY/blob/3.0.0/ChangeLog.md).

---

## 3.0.0-beta.16
### AIRAC Service
- Procedure Charts: In response to the
  [29OCT2026 FAA Charting Notice](https://www.faa.gov/air_traffic/flight_info/aeronav/safety_alerts/media/TERM_26-07_CN_XML_mod_useraction_where_cn_flg_is_Y.pdf) 
  in a 56-day d-TPP cycle, changes the FAA already reported in the previous 28-day mid-cycle no
  longer count as this cycle's. `Procedure_Changes.md` still lists them, noting
  "Reported in the previous mid-cycle (2612).", and `Procedures.json` shows them as unchanged.
  A chart deleted and re-added in the mid-cycle is no longer listed as deleted.

---

## 3.0.0-beta.15
### Updates
- Feature #399 - Before **Go back now** installs an older release, the update window names the
  profiles it can't read and offers **Export…**, so you can bring them back with **Import…** after
  updating again.

### AIRAC Service
- New **Alias File Exports** card on the General tab: alias commands now go only into
  `Combined_Alias.txt`, the one alias file vNAS takes. Set **Also export each sub-service's own alias
  file** to **Yes** to also get `Airports.txt`, `Faa_Chart_Recall.txt` and the rest. While it's
  **No**, a run deletes those files an earlier run left in `Aliases\`, and File Names hides them.

### File Conversions
- Feature #401 - ERAM to GeoJSON leaves out SAA objects in every layout, since they're of little use
  on VATSIM. The results say how many were left out.

### Settings
- Feature #399 - Settings saved by a newer FE-Buddy that this one can't read are moved to
  `%APPDATA%\FE-Buddy\Reverted` and replaced with the newest backup it can read, or the defaults.
  FE-Buddy says so once when it opens.

---

## 3.0.0-beta.14
### AIRAC Service
- Bug #395 - An ROI can cross the antimeridian (AM), the 180° meridian west of Alaska: write it with
  one longitude past ±180, such as SW 44, -206 / NE 90, -124. Type the Southwest Longitude east of the
  Northeast one (154 and -124) and saving asks whether the ROI crosses the AM. The lines such an ROI
  keeps are split at the AM, even with **Split GeoJSON at the Antimeridian** off.

### Map
- Bug #395 - A box drawn across the AM saves as drawn, for the default ROI and a tab's own. A box
  drawn or resized to the top or bottom of the map reaches 90° (or -90°), not about 85°.

---

## 3.0.0-beta.13
### Updates
- Bug #379 - FE-Buddy left open while another Windows account updates it now notices and offers a
  restart, warning about unfinished work. Runs and file conversions wait until it restarts.
- #374 (W3-14) - A failed update check says "Could not check for updates" instead of calling you
  offline.

### Dashboard
- #374 (W3-3, W3-16) - The activity log keeps up with busy runs and shows the newest 2,000 entries
  (the log file keeps them all). An entry logged while it opens no longer goes missing.

### AIRAC Service
- #374 (W2-1) - The General tab's **Save** and **Undo last save** no longer change other tabs'
  settings.
- #374 (D2-46) - The General tab remembers Current or Next, not a cycle number, so it opens on the
  cycle in effect. A saved Next that isn't published yet opens on Current, with a note.
- #374 (W1-14, W2-10) - Switching cycles keeps your unsaved ticks in the lists built from the cycle.
- #374 (C1-1, W2-9, W2-8) - A cycle that won't load says why instead of "Loading" forever, and
  picking it again tries again. A current cycle that can't be loaded says to check your connection
  and your PC's clock. **Run** waits until the picked cycle's lists are in.
- #374 (W2-11, C1-2, C1-3) - A problem before a run starts says so instead of closing FE-Buddy. A
  stopped run no longer leaves a cycle unusable, and Procedure Charts' previous-cycle data can't
  fail a run.
- #374 (C3-18) - An empty `Combined_Alias.txt` is no longer written.
- #374 (W2-12) - Duplicate alias review: with no line kept, each command keeps its last line, the
  one CRC runs.
- #374 (W2-5, W2-37) - The Review tab names each alias file as written (File Names renames
  included), leaves out alias files a run stopped at the duplicate review deleted, and mentions the
  ROI only when the tab uses one.
- #374 (W2-22) - File Names: a new name can't clash with any other file in the same folder, renamed
  or not.
- #374 (W4-8, W5-3, W5-2) - CRC ERAM Defaults: a value the run would refuse (a bcg of 50, a style
  of Dotted) is marked on the card instead of failing the run, errors show on hover on the
  drop-downs, and the note says the values are saved in your settings profile.
- #374 (W1-13) - Procedure Charts: unticking every `Procedures.json` field gives none of them, not
  the 8 defaults.
- #374 (W1-15) - Procedure Charts no longer keeps the previous cycle's chart lookups after a cycle
  switch.
- #374 (C2-3) - Airways: an airway shorter than the waypoint buffer stays in `Airways.txt`.
- #374 (C3-16) - NAVAIDs: the "nothing written" message is right when NASR has no NAVAIDs.
- #374 (W1-7, C3-1) - Telephony: the "real operator" note leaves out expired U.S. special call
  signs, as the run does. A virtual airline list saved by beta.4 or earlier is no longer read.
- #374 (W1-8) - Add Custom Aliases: a run refuses a GitHub page that isn't a file, and a credential
  for a plain `http` address, as the tab does.
- #374 - Fewer pauses: switching cycles or tabs, Procedure Charts, Telephony, Add Custom Aliases and
  the Review tab do their work in the background, and each tab's page is kept once built.

### File Conversions
- #374 (C5-1) - DAT and SCT: two sources with the same name no longer overwrite each other. The
  second is written as `ZOB (2)` (SCT: its folder), with a note.
- #374 (W4-7) - A source folder that can't be read says why, instead of "does not exist".
- #374 (C5-8) - ERAM to GeoJSON: the card-mode warning says each element carries filter 0.
- #374 (U1-6) - Source files are counted in the background, so typing a folder doesn't pause.

### Map
- #374 (U1-9) - Panning is smooth: the drawing moves instead of being redrawn, and the grid labels
  stay on the edges.
- #374 (W6-3) - Towered Airports no longer includes an airport whose only tower code is `TRACON`.
- #374 (N1-23) - GeoJSON files must be UTF-8, as the GeoJSON standard says. Any other file is
  refused with "save it as UTF-8".
- #374 (W7-1, W3-1, W7-22) - The base map loads in the background, clicks no longer write the
  settings file each time, and the menus' shadows no longer fall on the toolbar.

### Info
- #374 (W6-6, W3-4) - The **Alias Command Guide** and **News** open without rebuilding each time.

### Settings
- #374 (W2-1, W3-10) - **After this update, set your Facility, coordinate precision and default ROI
  again**, and check the AIRAC Service's General tab, which starts on its defaults. They're now
  saved in their own place.
- #374 (C6-2) - Settings from 3.0.0-beta.3 or earlier aren't carried over. To bring them in, use
  **Import…** on `%APPDATA%\FE-Buddy\UserConfig.json`, before any **Reset FE-Buddy…**, which deletes
  that file.
- #374 (C4-12, W1-18) - Settings from beta.4 or beta.5 still load, but a Procedure Charts tab that
  used the ROI's airports with no facilities opens on None: choose ROI again. Procedure picks saved
  as full names by beta.8 or earlier show as missing: remove them and add them again.
- #374 (N1-4, W7-3) - A save can no longer wipe your settings file while it's briefly locked, and a
  file that can't be written shows an error instead of closing FE-Buddy.
- #374 (W3-15, W7-2, W3-13) - **Reset FE-Buddy…** no longer says backups are always deleted, shows
  FE-Buddy's mark while a reset runs, and won't copy your profiles into FE-Buddy's own folder.
- #374 (C5-23) - An ROI corner of `NaN` or `Infinity` is refused.
- #374 - Fewer pauses: importing, switching profiles, the Facility list and the file pickers work
  in the background.

### Installing and uninstalling
- Bug #375 - The installer's shortcuts use the MSI's icon instead of the exe's, so Windows can't
  show a cached 2.x icon.
- #374 (C1-5) - Setup reopens FE-Buddy as the signed-in user, never as the administrator who
  approved the install.
- Bug #378 - Declining Windows' admin prompt shows "Setup didn't run", not "up to date".
- #374 (O1-30) - If the setup window can't open, Windows Installer's own window takes over instead
  of the install being cancelled.

### Look and feel
- FE-Buddy starts faster, and each page opens without a pause the first time: FE-Buddy is now
  precompiled.

### Dev notes
- #374 - Sessions S1 to S6, S11 and S14 of the
  [3.0 pre-release code review](https://github.com/Nikolai558/FE-BUDDY/blob/3.0.0-beta.13/docs/Developers/Projects/GH_Issue-374/000_ReadMe.md):
  bug fixes, work moved off the UI thread, GUI rules moved into Core, old-version and unused code
  removed, naming and file moves, and the developer docs and house rules.
- `build.ps1` publishes with ReadyToRun.
- #374 (O1-1) - CI runs Build, Test and Installer on every pull request, docs-only ones too.
- #374 (W7-27) - Only `--dev` starts a dev launch; `--devmode` is gone.
- #374 (W7-4) - The crash report also catches exceptions off the UI thread.
- #374 (O1-23, O1-42, O1-2, T1c-26, T2-8, T2-9) - The installer counter is written without a BOM,
  `DEV-CleanBuild.bat` clears every `bin` and `obj`, Any CPU builds the tests, and three tests no
  longer depend on the clock, the culture or build output.

---

## 3.0.0-beta.12
### AIRAC Service
- Procedure Charts: a renamed chart recall help command must be letters and numbers only.
- Feature #371 - Procedure Charts no longer labels a chart at one of your own facility's airports with
  "its route has a fix there" (or `routeFixInFacility` in `Procedures.json`). It's still included.

### Info
- Feature #370 - The **Alias Command Guide** (and its exports) and the **Alias Command Practice** use
  your chart recall help command's name from Procedure Charts.

---

## 3.0.0-beta.11
### AIRAC Service
- Procedure Charts: `Faa_Chart_Recall.txt`, and its part of `Combined_Alias.txt`, now starts with
  `.helpCHARTRECALL`, a `.note` command that shows how an instrument approach's (IAP's) chart recall
  command is put together. The new **Chart Recall Help Command** card turns it off or renames it.
- Bug #365 - `Procedure_Changes.md` links every page of a multi-page chart, not just the first.
- Feature #367 - Procedure Charts can include departures and STARs at other airports whose route has
  a fix in your facility, so you see their changes.

### Info
- The **Alias Command Guide** (and its Markdown and HTML exports) lists `.helpCHARTRECALL` under
  Chart Recall as being for instrument approaches (IAPs) only, and the **Alias Command Practice**
  asks for it.

### Look and feel
- Feature #364 - FE-Buddy opens where you last closed it, at the same size, and maximized if it was.
  It's never out of reach: if that screen is gone, it opens in the middle of your main screen, and if
  the screen is now smaller, it shrinks to fit. The new **Main Window** card in Settings turns this
  off, or moves the window back to the middle of the main screen now.

---

## 3.0.0-beta.10
### AIRAC Service
- Bug #361 - FAA Chart Recall: an approach's runway no longer keeps a leading zero, so a runway the
  FAA prints as both `RWY 06` and `RWY 6` gets one command, `.aaaI6c`, instead of `.aaaI06c` and
  `.aaaI6c`. `ILS Z OR LOC RWY 04L` at DTW is now `.dtwIZ4Lc`.

### Info
- Bug #361 - **What's New**, the **Alias Command Guide** (and its Markdown and HTML exports) and the
  **Alias Command Practice** show runways without a leading zero, and the practice now hints to
  leave the zero out.

---

## 3.0.0-beta.9
### AIRAC Service
- Feature #346 - A faster start: the AIRAC Service opens as soon as the current cycle is ready, about
  3 seconds after FE-Buddy starts instead of 9, while the next and previous cycles finish loading.
  Picking one that's still loading waits for it. All three now load in about 6 seconds instead of 9.
- Procedure Charts: **Additional Procedures to Include** and **Additional Airport-Specific Procedures
  to Include** now take departures (SIDs and ODPs) and arrivals (STARs) only, and keep each by its
  name without its number, so it stays included when the FAA renumbers it: `BRWNZ FOUR (RNAV)` is
  listed as `BRWNZ`, which brings in `BRWNZ FIVE (RNAV)`. Each listed name shows what it brings in
  this cycle, or that it brings in nothing.

### Settings
- Bug #354 - The **Reset FE-Buddy** window keeps its size when **Delete my settings** is picked, and
  scrolls instead of running off the bottom of the screen.
- **Import Settings**: each choice of where the settings go now explains itself in a tooltip
  instead of the text under it.

### Installing and uninstalling
- A new setup window in FE-Buddy's own look replaces the old grey installer dialogs. It says up front
  whether it will install, update, go back from a pre-release, repair or uninstall, and why a version
  can't be installed.

### Dev notes
- Launch parses only the 9 NASR groups FE-Buddy reads (`NasrCsvGroups.InUse`) instead of all 24,
  with `NasrCsvParser.ParseAsync(directory, groups)`. Reading a group that wasn't parsed names it in
  the error. The log says how long each cycle's parse took.
- Feature #346 - Dev launch: a Debug build started with `--dev` (the **FE-Buddy (Dev launch)**
  profile) runs only the launch steps ticked on Settings' Developer card, shows **DEV LAUNCH** in the
  status bar, and loads a cycle it skipped when something needs it.
- The MSI's setup window is a new project, `FeBuddy.Installer.UI`: WPF on net472, run as the MSI's
  embedded UI. It links the app's theme files, so it follows the app's look. The stock WixUI dialogs
  stay as the fallback for PCs that disable embedded UIs.

---

## 3.0.0-beta.8
### Updates
- Bug #332 - In the update window, **Installed**, **Latest** and **Channel** now sit on the same
  line as their values instead of a little above them.

### AIRAC Service
- Clearer wording on the General tab, the What You'll Get footer ("in the General tab"), and the
  Airports and Airways alias lines.
- FE-Buddy Properties is now **FE-Buddy Helper Properties**, with a clearer description.
- Feature #350 - **Procedures** is now **Procedure Charts**, so it isn't mistaken for Arrivals and
  Departures. Their What You'll Get examples now show the whole `.FF` command.
- Procedure Charts: **Procedures at Any Airport** is now **Additional Procedures to Include**, and
  **Airport + Procedure** is now **Additional Airport-Specific Procedures to Include**, which now
  comes first. Each says which versions of a procedure it includes.

### File Conversions
- ERAM to GeoJSON: clearer descriptions of `Geomaps.xml` and its output in the picker.

### Info
- Bug #349 - The hover highlight on the **Open →** links, and on What's New's **View the guide →**,
  now surrounds the text instead of sitting above it.

### Installing and uninstalling
- Feature #351 - The first time FE-Buddy 3 opens on a PC, a short welcome points you to Info and
  the Discord. Anyone who already has FE-Buddy 3 settings won't see it.

### Look and feel
- The collapsed menu on the left no longer cuts off the right edge of its icons, and centers them in
  their highlight.

---

## 3.0.0-beta.7
### AIRAC Service
- What You'll Get now lists the files each output writes, with what goes in each and any notes, and
  says where to turn the outputs on and off. Airports' Outputs card is gone: its details are here now.
- Clearer wording on the General, ARTCC Boundaries, and Airports tabs, and on the Area, What Files
  Do You Want?, Split GeoJSON at the Antimeridian, and CRC ERAM Defaults cards. File names show as
  code.
- Clearer wording on the Airways, NAVAIDs, Fixes, and Wx Stations tabs. Their Outputs and Station
  Data cards are gone: their details are in What You'll Get.
- Airways: **Split into** is now the **File Layout** card, and **High and Low Files** is now **High
  and Low Airway Classification**.
- Airways: "Only airways that cross the ROI" is now under **ROI** on the Area card, where it applies.
  Picked with **Everything**, it used to do nothing without saying so.
- NAVAIDs: `Navaids.txt` now has every NAVAID type. The **NAVAID Types** card narrows the GeoJSON only.
- Clearer wording on the Departures and Arrivals tabs. Their Outputs cards are gone: their details are
  in What You'll Get.
- Clearer wording on the Procedures and Telephony tabs. Their d-TPP Data and Telephony Data cards
  are gone: a missing d-TPP Metafile now shows in an amber box at the top of Procedures, and
  Telephony's What You'll Get links the FAA pages it reads.
- Procedures: the cards that add to the area name the documents they add to, and while
  `Faa_Chart_Recall.txt` is on, say they don't apply to it. **Procedures at Any Airport** takes ENTER
  as well as **Add**.
- Departures and Arrivals: **Amendment Date** now asks first whether to keep only recently amended
  procedures. It names the selected cycle, and What You'll Get names the oldest cycle kept ("in the
  last 3 cycles (since cycle 2608)").
- The Area card no longer leaves a gap above **ROI** on tabs with no ARTCCs choice.
- ARTCC Boundaries: with one file per ARTCC and altitude, the ARTCCs ticked earlier no longer narrow
  the CRC ERAM Defaults and File Names lists while the area is ROI or Everything.
- Every run that makes an alias file now writes `Combined_Alias.txt`, the one alias file vNAS takes.
- Concatenate Aliases is now **Add Custom Aliases**: one card that asks whether to add your own alias
  files to `Combined_Alias.txt`. Its buttons are now **Add local file** and **Add remote file**, and
  the FE-Buddy Alias Files card is gone. Your choice and files are kept.
- File Names is one **Rename Files** card now: the files are listed under **Yes**.
- Preview Settings shows each tab's What You'll Get, then only the settings it leaves out, such as the
  ROI's corners. The sub-services are listed one per line.
- Review: file names in the run's messages show as code, and **Output** names the folder.

### File Conversions
- File Conversions no longer pauses the first time you open it.
- Clearer wording on the ERAM to GeoJSON, DAT to GeoJSON, and SCT2 to GeoJSON pages.

### Map
- Feature #345 - Opening Map collapses the menu on the left, so the map has the room. Leaving Map
  expands it again, unless you collapsed or expanded it yourself.

### Settings
- FE-Buddy now warns when a GitHub token is within 57 days of expiring: in the run, in Settings ▸
  Credentials ▸ **Check**, and under **Systems**, which also flags a token GitHub rejects. Saved GitHub
  tokens are checked in the background at startup.
- Clearer wording on the Settings Profile, GeoJSON Files, Credentials, and Updates cards. Facility
  Profile is now **Facility**, Updates is **Updates / Update Channel**, and Reset FE-Buddy is
  **Reset / Uninstall**, with its two buttons one above the other.

---

## 3.0.0-beta.6
### AIRAC Service
- Bug #333 - The What You'll Get card, now **What You'll Get with the Current Settings**, no longer
  indents its first line. Each file's tag heads its lines, and each line after the first starts with
  a chip in place of AND, OR and PLUS, so the lines read as one sentence: "Every arrival **for**
  airports in ZOB **and only** those amended this cycle". **for** and **in** say where, **but only**
  and **and only** narrow, and **along with** adds. What narrows one file further is listed under
  **Outputs include**. A line about the ROI says which one: "the default ROI", or "the ROI specific
  to the Airports sub-service" when the tab has its own.
- Bug #334 - What You'll Get lists ARTCCs and facilities with "and", not "or": the list is
  inclusive. On Procedures, the airports listed add to the area, and the alias line names only the
  documents that are on. Lists use the Oxford comma.
- Feature #335 - Each tab has an **Area** card near the top: one choice of what it covers, and only
  that one applies. **ARTCCs**, **ROI** or **Everything** on ARTCC Boundaries, Departures and
  Arrivals; **ROI** or **Everything** on Airports, Airways, NAVAIDs, Fixes and Wx Stations;
  **Facilities**, **ROI**, **Everything** or **None** on Procedures. Telephony has none.
  - For the ROI, pick **The default ROI** or **An ROI specific to** the tab, with its corners or
    **Pick on map…**. It replaces the Region of Interest card, and the ARTCC lists move into it.
  - Procedures' Airports, Procedures at Any Airport and Airport + Procedure cards add to the area,
    even outside it. With **Everything** they grey out, keeping their lists. The Airports card's
    "Also every airport inside the region" is gone: pick **ROI**.
  - The tab flags **ARTCCs** with none ticked, and **ROI** with no ROI set.
  - Your settings carry over: a tab gets the area it used. One that used its ARTCCs and an ROI
    together starts on its ARTCCs (Procedures: its facilities); the ROI is kept for when you pick it.
- Arrivals: the tab says "arrivals" rather than "STARs".
- Procedures: the STAR chart type shows as **STARs (STAR)**, and What You'll Get says STAR. It's
  still sent as the d-TPP's `STR`.

---

## 3.0.0-beta.5
### AIRAC Service
- Bug #338 - Telephony: the virtual airline list downloads on Windows 10 again. It now comes straight
  from the two sources VATSIM-Radar builds it from - GNG's fictional airlines and VATSIM-Radar's own
  list on GitHub - each kept and fallen back on by itself, and downloaded at most once a day. It's now
  called the **Virtual Airline List (GNG + VATSIM-Radar)**.
- Bug #339, Feature #336 - Telephony: only one card is written for each 3LD and telephony. A virtual
  airline with a real operator's (`AAL AMERICAN`, `VIR VIRGIN`) is left out, and so is one of the
  list's with one of yours; the Review tab names them, and the tab flags yours.
- Feature #337 - Telephony: a part of the list that couldn't be downloaded is named in amber, with
  why and which copy is used instead.
- A download that fails now says why in full: the Review tab and the log name the underlying cause
  (a TLS error, say), not just "see inner exception".

---

## 3.0.0-beta.4
### AIRAC Service
- Departures: an airport the FAA's data leaves out of a departure's bodies (its routes from the
  runways) now gets only the transitions, not every other airport's bodies. FDK's CONLE no longer
  draws BWI's runway routes.
- Bug #316 - Airports: class airspace that NASR gives no hours for (always in effect, like PHX's
  Bravo) now shows `ALL` under its `HRS:`, as attendance does. An airport with no class airspace
  still shows none.
- Bug #317 - Telephony: the VATSIM-Radar Virtual Airline List now comes from VATSIM-Radar's own data
  (about 700 virtual airlines, up from about 250), so ones like NWR and WAT are no longer missing.
- Feature #328 - Airports, NAVAIDs and Telephony cards: a blank line above the first card and a line
  break after the last, and where one command shows several cards, an indented `+` between them
  instead of `---`.
- Feature #323 - `Procedure_Changes.md`: a chart shared by several airports (a STAR, say) is listed
  under every one of them, with "Also serves" naming the others, instead of under one airport only.
- Feature #313 - Every card says which files its settings change, with a coloured tag on its title
  row: **Alias**, **GeoJSON**, **Changes** or **JSON**, matching the General tab's columns. A tag
  is struck through while that file is off.
- Bug #314 - A card whose files are all off is greyed out, with a note saying where to turn them on.
  The Region of Interest card on Departures and Arrivals stays active with GeoJSON off, since it
  narrows their alias file too; on NAVAIDs it now greys out, since it never touches the alias file.
  On Airports, Airways and NAVAIDs it says what the region does to each file.
- Feature #314 - Each sub-service tab starts with a **What You'll Get** card: what its files will
  hold, one filter per line, joined by AND, OR or PLUS (for example, "SIDs and obstacle departures
  AND in ZOB AND amended in the last 4 cycles"). It follows your settings as you change them, and
  Preview Settings shows the same lines for each tab.
- Feature #313, Docs #325 - The AIRAC Service's cards are reworded to be shorter and plainer. Each
  alias file's description shows the command to type, with an example, and Custom Alias Files on
  Concatenate Aliases says simply how to add a file. Airways' **Designations to Include** card is now
  **Airway Types to Include**, and its **Split into** list reads **High and Low** or **Airway types**.
- Feature #326 - Concatenate Aliases: each custom alias file is one line - its name, how it stands,
  **Check** and the order buttons - until you click it open for its address and credential. A new
  web address, or a file **Check** has help for, opens by itself.
- Feature #318 - Duplicate alias commands: on Preview Settings, choose to have the run stop before
  the alias files are saved and ask which line keeps each duplicated command, and leave out or
  rename the others (a new command is checked against every command in the run, your custom alias
  files' included). The choices are saved and made in every later run, so only new duplicates ask
  again; they're listed on Preview Settings, where each can be removed.

### Map
- Feature #312 - Your Files: **Show all files** shows or hides every file at once, and right-clicking
  a file offers **Deselect all files except this one**. **Clear all** is now **Reset**.
- Feature #327 - **Ctrl + click** a line, dot or label on the map to see its properties in a panel
  beside it: a GeoJSON feature's properties as the file has them (with a button to copy them as
  JSON), or what the AIRAC data says about a live airport, runway, NAVAID or ARTCC boundary. Every
  shape under the pointer is listed, and drawn highlighted until you close the panel.

### Settings
- Feature #324 - You no longer need to uninstall FE-Buddy between versions: settings saved by beta.2
  or later are kept. When a later version changes how settings are saved, it updates yours at launch
  and keeps a copy of the old file (`UserConfig-v1.Default.json` and so on, beside the profile).
  Settings exports carry the same version, so an older export still imports.
- Feature #324 - Settings profiles: keep a whole set of settings for each facility, or one for
  testing, and switch between them at the top of Settings, with **New…**, **Rename…** and
  **Delete…**. Your update channel, the News you've read and FE-Buddy's GitHub token are the same in
  every profile. Your settings so far become the **Default** profile.
- Feature #324 - **Import…** asks where a file's settings go: into a new profile, added to the
  profile in use, or in place of its settings.
- Bug #321 - Credentials: **Create a token on GitHub** now looks like a button, not a heading.

### Look and feel
- Bug #322 - The Systems box no longer says every cycle is ready while a d-TPP Metafile is missing:
  AIRAC data turns amber and names the cycle, and when that's the only issue the box reads *Ready
  except next d-TPP Metafile* rather than "1 needs attention". A next cycle the FAA hasn't published
  is shown as such.

### Dev notes
- Settings files and exports are stamped with a settings layout (`UserConfigVersion`). Renaming,
  moving or re-formatting a saved setting now needs a new layout and a step in
  `UserConfigMigrations`; `UserConfigLayoutTests` fails without one. See Settings Reference,
  "Changing the layout".
- Settings are one file per profile, `%APPDATA%\FE-Buddy\User Configurations\UserConfig.<Profile>.json`,
  plus `Shared.json` for the settings every profile shares and the profile in use. `UserConfigFile`
  hides the split. beta.3's `UserConfig.json` is moved in as Default.

---

## 3.0.0-beta.3
### AIRAC Service
- Feature #308 - On the General tab, a sub-service's **Include** now matches its files: untick its
  last file and it's left out, tick a file and it's back in. Unticking **Include** unticks its files,
  and ticking it ticks them all.
- Feature #309 - Procedures ▸ Airports takes a list: type or paste up to 100 FAA or ICAO IDs
  (separated by spaces, commas or new lines) and press **Enter** or **Add**. Any it can't add stay in
  the box with the reason under it: not an airport this cycle, already listed, or already included
  by a ticked facility or the region of interest.

### File Conversions
- File Conversions opens on a picker: choose the **Source** (FAA Radar Video Map .dat files, Legacy
  Sector File (.sct2) or FAA ERAM Adaptation Files, then Geomaps.xml) and the **Output**, then
  **Continue** to that conversion's settings. The back arrow returns to the picker, and a
  conversion's results now show under its **Convert** button.

### Dev notes
- File Conversions has its own screen, `FileConversionsView`, instead of `TabbedServiceView`: the
  picker is a tree of `ConversionChoice`s in `FileConversionsViewModel`, and each conversion keeps
  its last run's results. `TabbedServiceViewModel.HasStepNavigation` is gone (only File Conversions
  turned it off).

---

## 3.0.0-beta.2
### Updates
- Bug #299 - Updating no longer changes your update channel. The first launch keeps the channel of
  the version you installed, and only Settings ▸ Updates changes it, so an Alpha tester stays on
  Alpha through the betas and 3.0.0. **Alpha testers:** the clean uninstall clears your channel and a
  beta starts you on Beta, so choose **Alpha** in Settings ▸ Updates and Save once.

### Installing
- Uninstall FE-Buddy completely, removing its settings, before installing this version: settings
  saved by beta.1 aren't read. A settings backup from beta.1 still imports, but the AIRAC Service's
  renamed settings (the General tab's outputs, CRC-ERAM default choices, Region of Interest corners,
  Airways and Concatenate Aliases) come back at their defaults.

### AIRAC Service
- Airports no longer warns about 108 airports outside the US whose ICAO ID is the same as their FAA
  ID. Each still gets its one command, and its card shows the ID once (`CYAM`, not `CYAM - CYAM`).
- Departures, Arrivals and ARTCC Boundaries start with your Settings ▸ Facility Profile ARTCC
  ticked, as Procedures already did, until you first save the tab.
- Departures and Arrivals explain **Amendment Date**, with an example of what "the last 4 cycles"
  keeps and leaves out.
- When no Region of Interest is set, each tab, Settings and the Map page say so in amber, with how
  to set one.
- The Review tab's **Output** card shows how many files the run wrote and **Open output folder**;
  the file list and its **Show files** button are gone.
- Symbols that carry exactly the same properties are written as one feature (a MultiPoint), so
  Symbols files are much smaller: without FE-Buddy Properties, a whole Airports or Fixes Symbols file
  is one feature. Labels stay one feature each.
- The General tab's sub-services are a table: **Include**, then **Alias**, **GeoJSON**,
  **Procedure Changes** and **Procedures JSON**. It replaces the on/off switches on each tab's
  Outputs card, which now just shows what's on. Everything is ticked until you first save. A file a
  sub-service doesn't make is greyed out, and each box has a tooltip.
- A sub-service left out stays in the list to the left, greyed out, with a tooltip saying what it
  is and how to include it.
- The Upload to vNAS card is gone: every file is ready for vNAS. GeoJSON always goes in `Geojson`
  and alias files in `Aliases`; there is no `Upload_to_vNAS` folder.
- CRC-ERAM defaults are chosen at the top of each tab's **CRC ERAM Defaults** card - none (the
  default), every GeoJSON file, or specific files - and can go on any GeoJSON file.
- vNAS Alias Upload is now **Concatenate Aliases**. It combines every alias file the run makes, then
  your own, into `Aliases\Combined_Alias.txt`, which you can rename on the File Names tab. Combining
  is on until you turn it off. The tab is no longer ticked on the General tab: it comes in by itself
  while a sub-service makes an alias file.
- With no custom alias files, the Review tab warns that `Combined_Alias.txt` holds only FE-Buddy's
  aliases, since uploading it would remove your facility's own from vNAS.
- A custom alias file's GitHub address is shown as its Raw link (`…/raw/refs/heads/main/…`) once
  you leave the box, whichever form you pasted.
- When **Check** finds GitHub won't show a custom alias file, it asks whether the repository is
  private and points you to the GitHub token guide - or, with a credential chosen, to the guide's
  troubleshooting.
- A custom alias file on this PC with no alias commands in it can't be saved.
- Airways no longer has **None** under "split into". Turn GeoJSON off for Airways on the General tab
  instead.
- On the General tab, a cycle whose NASR data is ready but whose d-TPP Metafile isn't out yet reads
  *partial* in amber, with a red note. Hovering it says when the FAA usually posts it and what
  waits for it: Procedures' files, and adding procedures on the Procedures tab. *Ready* is green and
  *failed* red.
- A tab with problems lists all of them in a red box at its top, not just the first, and outlines
  each card with a problem in red, marked **Needs attention**.
- Preview Settings tells you to click the tabs with a red dot on the left to see what to fix.

### File Conversions
- DAT to GeoJSON warns that the cropping distance applies to every file in the conversion, since a
  set of RVMs often needs different distances.
- ERAM to GeoJSON has a new **Raw Plus** layout: Raw's one file per map with every feature carrying
  its own look, but lines that share every property are joined and so are symbols, into far fewer
  features.
- ERAM to GeoJSON's By Filters and By Attributes layouts group matching symbols into one feature
  too. Raw still writes one feature per element.

### Map
- The toolbar shows the zoom as a percentage of your home view (Home is 100%); type one and press
  Enter to go to it. Hold **Shift** while turning the wheel to zoom 1% at a time.
- In a narrow window the toolbar wraps onto a second row instead of hiding its last buttons.

### Look and feel
- All text is 10% larger.
- Checkboxes are square and radio buttons round, so a choice of one is easy to tell from a choice
  of several. A long option label wraps onto a second line in a narrow window instead of being cut
  off.
- Choosing AIRAC Service, File Conversions or Info in the menu opens it at its start (the first tab,
  or Info's main page), and every tab opens scrolled to the top.

### Dev notes
- Airways' settings block takes `GenerateGeojson` like every other sub-service; `OutputBy` is only
  `HighLow` or `Designation`.
- Renamed to match today's names: config nodes `Services.AiracService.Airways` and
  `.ConcatenateAliases`; keys `CrcDefaultsScope`, `CrcDefaultsFiles`, `Roi.OverrideCorners`,
  `DefaultRoi.Corners`, and `DefaultRoi.FilterByRoi` as `Y`/`N`. In code, `VnasAlias*` became
  `ConcatenateAliases*` and `CombinedAlias*`.
- Removed the fallbacks for beta.1's settings (the tabs' own output keys, `AllVnasFiles`, the
  `vNAS_Alias.txt` rename, Airways' `None`, ERAM's `ByFilter`/`ByObject`, Airports' `lat`/`lon`), the
  clean-up of the retired per-cycle `stations.cache.xml`, and the two `AiracService.RunAsync`
  overloads without supplemental data.
- Removed the unused placeholder sub-service tab (`PlaceholderSubServiceViewModel`/`View`) and
  `SubServiceDescriptor.IsImplemented`, which every sub-service set to `true`.

---

## 3.0.0-beta.1
### Installing and uninstalling
- FE-BUDDY removes an old FE-BUDDY 2.x it finds still installed (one that never moved to 2.9.x's
  installer, or that was there when you installed 3.x by hand), so you no longer end up with two
  FE-BUDDYs in Installed apps, on the Desktop and in the Start menu. It also removes a leftover
  "FE-BUDDY 2.x" entry in Installed apps that could no longer be uninstalled.

---

## 3.0.0-alpha.5
### Dashboard
- Feature #286 - The activity log has a **Clear** button that empties it on screen and resets its
  counts, so after several runs you can see just the next one. The log file keeps every entry.

### AIRAC Service
- Telephony ▸ **Virtual Airlines**: **Include the VATSIM-Radar Virtual Airline List** adds the
  virtual airlines VATSIM-Radar's community keeps on GitHub (about 250), each with its own `--VA--`
  card after yours; every run downloads the latest list. With it included, a virtual airline you
  add that is exactly the same as one on the list is turned away with a warning; one that differs
  at all is added, with a note, and gets a card of its own.
- The **Upload to vNAS** card now gets the order right: a ticked alias file goes into
  `vNAS_Alias.txt` ahead of your custom alias files, so yours win.

### Info
- The **Alias Command Guide** has its own Info page: read the whole guide in FE-Buddy, colours and
  all, exactly as it exports, with the export button at the top. What's New's card now points to
  it (Info ▸ Alias Command Guide) with **View the guide →**, instead of exporting the guide itself.
- The guide never wraps a command: its Syntax and Example columns are as wide as their longest
  command, a syntax is split into lines only between its parts, and the description takes the
  rest of the width. The web page, the Markdown and the app's page all match, with reworded notes
  and descriptions, a link to FE-Buddy at the top, no About section, and *Page updated on …* at
  the bottom.
- The guide is easier to scan: short points in bold with bullets under them, each example command
  on a line of its own, what each In-Scope Reference card shows as a list, and procedure names
  explained one rule to a bullet. The web page's own source is indented like an outline, so it is
  easier to edit by hand too.
- New **Export Alias Command Practice** on the Alias Command Guide page: a web page that quizzes
  your controllers on real charts, procedures, airways and ISR cards. They type the command; it
  turns green or red, says what looks missing or out of place ("Looks like you forgot to include
  the variant Y and the runway ID suffix R"), then shows the right command and how it's built.

### Dev notes
- The documentation is shorter and checked against the code: fewer pages (Settings blocks and the
  UserConfig reference are one Settings reference; the Core and app structure pages are one Code
  structure page; the release checklist is part of Releasing; MSI version numbering is part of
  Versioning), and the planning archive, the old design notes, the 2.x manual and the root
  `FE-Buddy_3.0_Whats_New.md` are gone.

---

## 3.0.0-alpha.4
### AIRAC Service
- Telephony ▸ **Virtual Airlines**: add your facility's virtual airlines (3LD, telephony and
  virtual organization) and each gets its own `.id` commands and a card marked `--VA--`, shown after
  any real operator that shares the command.

### File Conversions
- ERAM to GeoJSON: the warnings about GeoMap defaults CRC can't use now name the value (`DME`, a
  missing BCG) and say what CRC will draw instead (`vor`, BCG 1), without listing every valid style.
- ERAM to GeoJSON ▸ **From the XML, filling gaps from the card** now also replaces an XML default
  CRC can't draw (such as a `DME` symbol style) with the card's, and an element's own value CRC
  can't draw now gives way to its object's default instead of CRC's.
- ERAM to GeoJSON ▸ CRC ERAM Defaults Source: each option has a one-line description, and hovering
  over it explains in plain words what it does, with an example.

### Info
- New **What's New in v3.0?** page: what changed since FE-Buddy 2.x at a glance, and the new chart
  recall commands with their approach type codes and examples.
- **Export FE-Buddy Alias Command Guide** (on the What's New page) saves a guide to every FE-Buddy
  alias command for your controllers, with real examples, as a web page, Markdown or both, easy to
  restyle and post on your facility's website. You only pick the format and the folder.

### Settings
- GeoJSON Files ▸ Maximum Coordinate Precision has a new **Do not round** option: FE-Buddy writes
  every coordinate exactly as it is in the source data, never rounded or changed.

### Look and feel
- Names and values in the Review tab's messages (`vor`, `bcg`) show in the code font.
- Review tab: warnings and routine messages have a gap between each, and each group has a copy
  button that copies all its messages, ready to paste.
- FE-BUDDY is now set in Segoe UI everywhere, the font it has always shown. A PC with the
  Montserrat or Jost fonts installed used to show those instead in places.

---

## 3.0.0-alpha.3
### Updates
- Bug #275 - **On 3.0.0-alpha.2? You won't be offered newer alphas until you open Settings ▸
  Updates, choose Alpha and press Save** (or download the new alpha from the releases page).
  - Why: alpha.2 checks the Stable channel unless Alpha is saved, whatever you chose in 2.x, and
    pressing Save in Settings for any other reason saved Stable too.
  - From this version on, the channel follows the version you're running until you choose one,
    and Save stores the channel only when you change it.
  - If you pressed Save on alpha.2 without choosing Alpha, Stable is still saved after you update,
    so choose Alpha once more.
- Feature #266 - Your update channel now matches the version you're running until you choose one
  (an alpha is on Alpha, a beta on Beta, and so on).
  - Saving a different channel in Settings ▸ Updates checks it straight away.
  - Choosing a more stable channel while on a pre-release offers to take you back to that
    channel's latest release (**Go back now**).
- When an update is available, a red **Update available!** badge appears beside the version at
  the top of the window, taking turns with the new version's number. Click it to update. After
  **Later** it turns amber for the rest of the session. There is still no pop-up.

### AIRAC Service
- Feature #110 - Airways ▸ Buffer Airway Waypoints: choose how far lines stop short of fixes and
  of NAVAIDs (0 to 10 NM each; they start at 2.5 NM and 5 NM, as before).
- `Airports.txt`: each airport's card now ends with:
  - its attendance hours (**ATNDCE HRS**, left blank for an airport with no tower), and
  - its airspace class with the hours that airspace is in effect (**HRS**), one schedule per line.
    This used to be in the middle of the card.
- `vNAS_Alias.txt` now lists FE-BUDDY's aliases first, between a start line and an end line, and
  your custom alias files after them. CRC uses the last copy of a command, so **your commands now
  replace FE-BUDDY's** instead of the other way round.
  - Reusing a `vNAS_Alias.txt` (old layout or new) as your custom file still leaves its FE-BUDDY
    aliases out.
  - The Review tab lists the commands yours replace.
- Procedures ▸ Procedures at Any Airport: the procedure box now shows what you type or pick, and a
  new **Cancel** button clears it.
- The sub-services are in a new order, on the General tab and in the tab rail: ARTCC Boundaries,
  Airports, Airways, Arrivals, Departures, NAVAIDs, Fixes, Procedures, Telephony, Wx Stations,
  vNAS Alias Upload.
- Fixed: on the Review tab, the duplicate-alias-command check stayed on "working..." after a quick
  run had finished.
- Fixed: Airways didn't load the defaults from a hand-edited settings file with no output switched
  on (the other tabs already did).

### File Conversions
- ERAM to GeoJSON now writes the same layouts as the original ERAM_2_GEOJSON tool, with the same
  file names:
  - **By Filters** (`CENTER_CENTER-MAP\Filter_01\Filter_01_Lines.geojson`,
    `Multi-Filter_02_03_08\…`), **By Attributes** (`BCG 01_Filters 01_Type AAV_Group 64_Object
    ZOB3NM_Style Solid_Thick 1_Lines.geojson`) and **Raw** (`CENTER_CENTER-MAP.geojson`). Hover
    over a layout on the tab to see its folders.
  - These replace Object Type, Map Group, Filter Index and Similar Attributes. Saved settings that
    used them load as By Attributes or By Filters.
  - Output goes to `ERAM_TO_GEOJSON` (was `ERAM to GeoJSON\<source file>`). Each run asks before
    emptying it, and converts one Geomaps file.
  - The CRC ERAM Defaults still apply to every layout. Optional `feb.*` properties
    (`feb.mapObjectType`, `feb.lineObjectId`, `feb.symbolId`, …) replace the old tool's `E2G_*`
    ones.
  - Every label on a symbol is converted (before, only the first was), text ERAM keeps hidden is
    left out (it used to be drawn), and an element with no filters shows at every filter setting
    (filter 0).
  - `ConsoleCommandControl.txt` is back: put the export's `ConsoleCommandControl.xml` beside
    `Geomaps.xml` and each run lists the brightness and filter menus - each button's label,
    position and groups, and which maps use each menu - as the old tool did.
- Bug #151 - Lines in sector files and ERAM GeoMaps that are written backwards (each segment ends
  where the one before it starts) are now joined into whole lines instead of one line per segment.
  The files are smaller, and dashed lines no longer restart their pattern at every segment.

### Settings
- **Reset FE-Buddy** starts over as if FE-BUDDY had just been installed. It deletes the downloaded
  AIRAC, Telephony and Wx Station data, logs and settings backups, and - if you choose - your
  settings (offering to save a copy first) and saved credentials, then restarts.
- GeoJSON Files no longer has an FE-Buddy Properties section: choose them on each tab's FE-Buddy
  Properties card instead.

### Installing and uninstalling
- Feature #267 - **Uninstall FE-Buddy…**, on Settings' Reset FE-Buddy card, removes FE-BUDDY the
  same way Windows does from Installed apps.
  - It first tells you what goes (the program, its data, your settings and saved credentials) and
    what stays (your output folder), and offers to save a copy of your settings.
  - If Windows can't remove a saved credential, it tells you how to delete it yourself.
- Uninstalling now also removes the install folder when an early 2.x build left its
  `FE-BUDDY_LOG.txt` there.
- If you first installed FE-BUDDY 2.8 or earlier, the extra, blank FE-BUDDY shortcut on your
  Desktop and in your Start menu is now deleted when FE-BUDDY starts. It pointed at the old copy
  of FE-BUDDY, which the move to the installer removed.
- Crash reports are now saved with the logs, in `%APPDATA%\FE-Buddy\Logs\febuddy-wpf-crash.txt`,
  instead of in `%TEMP%`, so uninstalling removes them. FE-BUDDY deletes the old `%TEMP%` copy the
  next time it starts.

### Look and feel
- Folder names and paths in descriptions and messages (`Upload_to_vNAS`, `Aliases`, the output
  folder in Settings, …) now show in a code font, like `code` in News posts.
- The Outputs cards' tick box now reads just **Alias file**, and the "At least one output must stay
  on" note is gone (FE-BUDDY still stops you turning off the last output, and says why).
- CRC ERAM Defaults card: each file's panel is darker than the card, files with several types (the
  NAVAID types, Airways High / Low / Other) have a box for each type, and panels side by side line
  up.
- Airways ▸ High and Low Files: each drop-down sits closer to its airway type.
- File Names: the new-name box sits to the right of its file, and moves under it only when the
  window is too narrow.
- Scroll bars can be grabbed anywhere across their width (before, only a sliver at the left edge
  worked).
- Fixed: tick boxes and options hid the first underscore of a file name (`Fix_Symbols.geojson`
  showed as `FixSymbols.geojson`).

### Dev notes
- Every file is UTF-8 without a byte-order mark, and a unit test now fails on any file that has one.

---

## 3.0.0-alpha.2
- Bug #251 - Fixed Airways losing its High and Low Files choices when you switched to another tab,
  which left the tab flagged with errors that you couldn't clear by saving again.
- Bug #256 - Links in News posts on the Dashboard can now be clicked, and posts show their formatting.
- File and folder pickers (Map ▸ Load GeoJSON, File Conversions, Settings, custom alias files) now
  open in your output folder, or on the Desktop if you haven't set one (#253).
- The Info screen's Manual link is now **User Guide** and opens the 3.0 guide. A new
  **FAQ / Troubleshooting** link opens the FAQ (#254).
- Bug #259 - News posts on the Dashboard no longer show their title twice.
- Bug #258 - Fixed a News post not showing when its PostId was invalid.
- (Dev notes)
  - News moved to `News.md` at the repository root (#260). `FeBuddy/FeBuddy.Core/News.md` now holds
    only a final "please update" post for 3.0.0-alpha.1, which still reads that path.
  - A News post with a missing or invalid PostId is logged as skipped instead of disappearing
    silently, and a test now fails the build if any post in `News.md` has one.

---

## 3.0.0-alpha.1
- FE-BUDDY 3.0 is a from-scratch rewrite with a new interface. This first alpha is for testers:
  expect rough edges, and keep 2.x handy.

### Output
- Everything for a cycle goes into one `AIRAC_<cycle>` folder: `Aliases`, `Geojson`,
  `Publication_Docs` and `Upload_to_vNAS`. File names say what they hold, e.g.
  `Airports_Symbols.geojson`, `Airports.txt` (was `ISR_APT.txt`), `Navaids.txt` (was `ISR_NAVAID.txt`).
- Every output has options: pick which files to write, how to split them, and what goes in them.
- The File Names tab lists every file a run will write, by folder, and lets you give any of them
  your own name (the Departures and Arrivals per-procedure files keep theirs). A file a changed
  setting adds is flagged until you name it or choose to keep FE-BUDDY's name.
- Maps can be limited to a Region of Interest (draw it on the Map).
- Mark any file for vNAS and it goes into `Upload_to_vNAS`, with CRC-ERAM style defaults you set
  (brightness group, filters, line style, symbol, text size). Marked alias files and your own custom alias
  files are combined into one `vNAS_Alias.txt`, each under a heading naming where it came from.
- Coordinates are rounded rather than cut off, to 6 decimals by default (adjustable). Features can
  also carry extra information for your own tools (`feb.*` properties) if you turn it on.

### Aliases
- Airport (`.aptLAX`), NAVAID (`.navABQ`) and telephony (`.idAAL`) commands show a labelled,
  multi-line card. Airports add the facility type, longest runway, elevation, pattern altitude,
  airspace class, FSS, CTAF and weather frequency.
- Chart recall commands use the full runway (`.laxI24Lc` for RWY 24L; 2.x wrote `.LAXI4LC`, so
  different runways could share one command), and visual approaches are spelled out per runway
  (`.sfovQUIETBRIDGE28Rc`).
- An identifier used by more than one NAVAID or airline is one command showing every match,
  instead of duplicate commands. The duplicate-command report lists each duplicate's file and ARTCC.
- NAVAIDs cover every FAA type, including VOTs, fan markers and marine NDBs (untick the ones you
  don't want), and leave out NAVAIDs the FAA lists as shut down.
- Telephony adds U.S. special call signs (e.g. `.idNASA`).
- Departure and arrival fix commands are split into `Departures.txt` and `Arrivals.txt`, and each
  airport's list has only the fixes of procedures that serve it.
- The airway alias file can cover every FAA airway or only those in your Region of Interest.

### Video maps (GeoJSON)
- Airways: one symbol and one label per point, instead of one per airway where airways share a
  point (on a low-altitude map, about half the labels were stacked duplicates).
  - Split them High / Low, choosing which file each airway type goes in (High, Low or Both; J and
    Q start in High, V and T in Low), or one file per designation (J, V, Q, T, ...), and leave out
    designations you don't need.
  - The DME-cutoff airway files are replaced by the Buffer Airway Waypoints option: lines stop short
    of each waypoint so they don't run through the symbols.
- Runways: draws runways 2.x left out (about a third more in a typical area), including water
  runways.
- Airport labels show the FAA ID (`BFL`) instead of the ICAO ID (`KBFL`), and names with `&` are
  no longer written as `&amp;`.
- NAVAIDs: one map for every type, or one map per type, replacing the separate VOR and NDB maps.
- Fixes: one map, or split by fix use (waypoint, reporting point, VFR waypoint, ...), by chart,
  or by chosen chart + fix use combinations.
- ARTCC boundaries: split High / Low, High / Low / Unlimited, or one file per ARTCC and altitude
  (so your own ARTCC can be styled apart from its neighbours), for every ARTCC or only the ones
  you pick.
- Wx station labels no longer end in a stray space.

### SIDs and STARs
- Each airport's procedures are in their own folder (`Geojson\<ARTCC>\<airport>\`), and each
  procedure can have lines, fix symbols and fix labels (2.x drew lines only).
- Pick which procedures to write: by ARTCC, by Region of Interest, and only those amended recently
  if you like. Obstacle departures are optional.
- Each segment is drawn once. 2.x repeated segments that transitions share, drawing about half
  again as many lines.
- Each airport's STAR map has only its own runway transitions (2.x also drew other airports',
  e.g. SNA's DSNEE drew LGB's).

### Procedure changes
- One `Procedure_Changes.md` for all your facilities, with New, Changed and Deleted sections and a
  link to every chart (and to the previous cycle's chart for deletions). A STAR serving several
  airports is listed once, and continuation pages are folded into their chart.
- Choose what it covers: whole facilities, airports in your Region of Interest, chosen airports or
  single procedures, and which chart types (minimums, hot spots and LAHSO charts are off by default).
- Catches deleted charts 2.x missed.
- `Procedures.json` has the same information for other tools, with the fields you choose.

### Everything else
- File Conversions: DAT, SCT2 and vERAM files to GeoJSON.
- Map: check GeoJSON files, draw and edit your Region of Interest, and view the AIRAC layers.
- Settings: import and export your settings, pick your update channel, and store a GitHub token
  securely in Windows Credential Manager (with a step-by-step token guide).
- If you set `FEBUDDY_GITHUB_TOKEN` for FE-BUDDY 2.x, delete it: 3.0 doesn't use it, and Windows
  keeps it as plain text. FE-BUDDY tells you once if it is still set
  ([how to delete it](https://github.com/Nikolai558/FE-BUDDY/blob/3.0.0-alpha.1/docs/Users/FAQ-and-Troubleshooting.md#i-set-febuddy_github_token-for-fe-buddy-2x)).
- The update window shows the notes for every release you are missing, then downloads and runs
  the installer for you.
- Installs with the same Windows Installer (MSI) as 2.9 and upgrades an existing 2.9 install in place.
- (Dev notes)
  - Rewritten in WPF on .NET 10, with the logic in a separate, unit-tested FeBuddy.Core library.
  - Semantic versioning (alpha, beta, rc) shared by the app and the installer.
  - Automated release pipeline: pre-flight checks on the pull request, then a drafted release.

---