# User guide

Every screen and option in FE-Buddy 3.0. New here? Start with [Getting started](Getting-Started.md).
Unfamiliar words are in the [glossary](Glossary.md).

**Contents:** [The window](#the-window) · [Dashboard](#dashboard) · [AIRAC Service](#airac-service) ·
[File Conversions](#file-conversions) · [Output files](#output-files) · [Map](#map) ·
[Settings](#settings) · [Info](#info)

---

## The window

- **Menu (left)** - the arrow at its top collapses it to icons.
- **Systems (foot of the menu)** - one dot for the worst of Internet, AIRAC data, Updates and, when
  one needs attention, your saved GitHub tokens; click it for a dot each. Green is fine, amber needs a look or is still working, red isn't working.
  A cycle whose d-TPP Metafile isn't out yet turns AIRAC data amber; when that's the only thing, the
  box says *Ready except next d-TPP Metafile*. **Re-check** runs the checks again.
- **Top** - the version (hover it for the update status) and the AIRAC status. When there's an
  update, a red **Update available!** badge appears beside the version: click it, then **Update
  now**. FE-Buddy updates and reopens, keeping your settings.
- **Bottom** - the time in Zulu.

## Dashboard

- **Top card** - what FE-Buddy is, the Discord link, and when the next AIRAC cycle starts.
- **News** - posts from the FE-Buddy team. The button lights up when there's one you haven't seen.
- **Activity log** - what FE-Buddy did this session, folded away to start: a chip opens it, filtered
  by level. The full log is in `%APPDATA%\FE-Buddy\Logs`.

## AIRAC Service

Where you make files, every one ready for vNAS. The tabs run down the left:

| Tab | What it is |
|---|---|
| **General** | The cycle, which sub-services run, and the files each makes. |
| One per sub-service | Its settings. Greyed out while it's left out on General. |
| **File Names** | New names for any of the files the run will write. |
| **Preview Settings** | What the run will do, and the **Run AIRAC Service** button. |
| **Review** | Appears when you run: progress, then what the run did. |

The screen waits until the AIRAC data has downloaded. It opens at **General** each time you choose it
in the menu; edits on the other tabs are kept.

Each card's title row tags the files its settings change: **Alias**, **GeoJSON**, **Changes**
(`Procedure_Changes.md`) and **JSON** (`Procedures.json`), in the same colours as the General tab's
columns. A tag is struck through while that file is off, and a card whose files are all off is
greyed out. Where a card changes two files differently, a line for each says how.

Each sub-service tab but Add Custom Aliases starts with **What You'll Get with the Current
Settings**: what its files will hold, under each file's tag, one filter per line. Read top to
bottom, chips and all, it's one sentence: "Every arrival **for** airports in ZOB **and only** those
amended in cycle 2610". **for** and **in** say where, **but only** and **and only** narrow the lines
above, and **along with** adds to them. Where its files get different things, each file has its own
lines, and **Outputs include** lists what narrows one file further (Procedure Charts:
`Procedure_Changes.md` keeps only what changed). Under **outputs** are the files it writes, each with
what goes in it, then any **note** on them. Its last line says where those outputs are turned on and
off: the General tab. Procedure Charts and Telephony list their files on an **Outputs** card instead.
While **Alias File Exports** is **No**, a tab's alias file is listed as `Combined_Alias.txt`, and a
note under it (on the Outputs card for those two) says its own file isn't exported.

### Saving

Each tab saves on its own: **Save**, **Undo all changes** (drops unsaved edits) and **Undo last
save** are in the bar above and below it. An **amber** dot beside a tab's name means unsaved edits;
they're saved, after asking, when you run. A **red** dot means something to fix: the tab lists every
problem in a red box at its top and outlines each card concerned in red. Hover a red box for why.

### General tab

- **AIRAC Cycle** - Previous, Current or Next, with its effective date and status: *ready*, *partial*
  (the [d-TPP Metafile](#procedure-charts-tab) isn't out yet, so Procedure Charts writes nothing; hover the row
  for when to expect it), *failed*, or *not yet published* (the FAA releases a cycle a few weeks
  early).
- **Sub-Services** - tick **Include** for each sub-service to run, and the files it makes:
  **Alias**, **GeoJSON**, and Procedure Charts' **Changes** and **JSON**. All are on
  until you first save. Unticking **Include** unticks its files, and ticking it ticks them all; untick
  its last file and it's left out, tick one and it's back in. One left out is greyed out in the list
  to the left and keeps its settings. Add Custom Aliases comes in by itself while an alias file is
  ticked.
- **Alias File Exports** (while an alias file is ticked) - every alias command goes into
  `Combined_Alias.txt`, the one alias file vNAS takes. **Also export each sub-service's own alias file**
  is **No** to start; **Yes** also saves `Airports.txt`, `Faa_Chart_Recall.txt` and the rest in
  `Aliases\`. Hover it for the files your choices make.

### The cards most tabs share

The tabs that write GeoJSON share these cards (ARTCC Boundaries has no What Files Do You Want?, and
Wx Stations no FE-Buddy Helper Properties); Procedure Charts, Telephony and Add Custom Aliases have their
own.

- **What Files Do You Want?** - which of **Lines**, **Symbols**, and **Text** to write, each with the
  files it makes. Symbols with exactly the same properties are written as one feature (a MultiPoint),
  so Symbols files stay small; labels are always one feature each.
- **FE-Buddy Helper Properties** - optional `feb.*` fields that tell you what each object is in a
  GeoJSON viewer. CRC ignores them. One that differs from point to point, such as an ID, keeps each symbol a
  feature of its own.
- **Area** - near the top: which part of the cycle the tab covers. Pick one; only it applies.
  **ARTCCs** (ARTCC Boundaries, Departures and Arrivals: the ones you tick), **ROI**, or
  **Everything**. For **ROI**, pick **The default ROI** (Settings or the Map page) or **An ROI
  specific to *tab*** and type its corners or **Pick on map…**. If you type a Southwest Longitude
  east of the Northeast one, such as 154 and -124, saving asks whether the ROI crosses the
  antimeridian (AM); yes saves it as drawing it on the map would (-206 and -124). A tab you've
  never saved starts on its ARTCCs if any are ticked, otherwise the ROI if a default ROI is set,
  otherwise Everything. Procedure Charts has an Area card of its own.
- **CRC ERAM Defaults** - CRC's "Map Defaults": how CRC draws a file, written as a hidden feature at
  its top ([vNAS docs](https://docs.virtualnas.net/data-admin/video-maps/#map-defaults)). At the top
  of the card, choose which GeoJSON files get them: **No CRC-ERAM defaults** (to start), **Every
  GeoJSON file from this tab**, or **Only the files I tick**. Then fill in every box shown; the lists
  offer only values CRC accepts. They're saved with your settings, so it's a one-time setup.
  Airways, NAVAIDs, ARTCC Boundaries, and Fixes can ask for a set per class (High or Low, NAVAID
  type, altitude, fix group), so their files can look different.

### ARTCC Boundaries tab

Each ARTCC's boundary as lines. No Symbols, Text or alias file.

- **Area** - the ARTCCs you tick, drawn in full; every boundary inside the ROI, clipped at its
  edge; or every boundary.
- **File Layout** - **High and Low** (the default; an UNLIMITED boundary goes in both), **High, Low,
  and Unlimited**, or **One file per ARTCC and altitude** (`ARTCC-Boundary_ZOB-HIGH_Lines`, …), to
  style your own ARTCC apart from its neighbors.
- **Split GeoJSON at the Antimeridian** - leave it on: ZAK, ZAN, ZAP, and ZOA cross ±180°, and most
  GeoJSON viewers, CRC included, need the lines split.
- ZAK, ZAP and ZWY have two overlapping oceanic rings at one altitude; the `feb.type` property tells
  them apart.

### Airports tab

- **Files** - `Runways_Lines`, `Airports_Symbols`, and `Airports_Text` (FAA ID and name). With
  **ROI** as the area, only the airports inside it.
- **`Airports.txt`** - an `.apt` command for each FAA ID, and the ICAO ID if it's different, showing
  the airport's card in CRC: name, tower type, ARTCC, longest runway, elevation, CTAF, weather, hours,
  and airspace class. It covers every operational airport; the area only limits the GeoJSON.

### Airways tab

- **File Layout** - **High and Low** (`Airways_High`, `Airways_Low`) or **Airway Types**
  (`Airways_J`, `Airways_V`, …). For High and Low, the **High and Low Airway Classification** card
  puts each airway type in High, Low, or Both, by type rather than altitude: J and Q start in High, V
  and T in Low, and any other type must be chosen. For no Airways GeoJSON, untick its **GeoJSON** box
  on the General tab.
- **`Airways.txt`** - a command per airway that draws its waypoints, e.g. `.J3F`.
- **Airway Types to Include** - untick one to leave it out of the GeoJSON and the alias file.
- **Buffer Airway Waypoints** (off to start) - stops lines short of each waypoint so they don't run
  through the symbols: 2.5 NM around fixes and 5 NM around NAVAIDs to start, up to 10 NM. A leg too
  short for both gaps isn't drawn.
- **Split GeoJSON at the Antimeridian** - leave it on.
- **Area** - with **ROI**, an airway is included when its line crosses the ROI, and is clipped to it.
  Under ROI, while the alias file is on, choose whether it gets **Every airway** or **Only airways
  that cross the ROI**. With Everything, it gets every airway.

### Departures and Arrivals tabs

Departures covers SIDs, and ODPs unless you untick **Include obstacle departures (ODPs)**. Arrivals
covers STARs. Otherwise the two tabs work the same.

- **Files** - Lines (shared segments drawn once), Symbols and Text for each procedure, in a folder
  per airport: `Geojson\<ARTCC>\<airport>\<airport>_<procedure>_Lines.geojson`. Arrivals add `STAR`
  (`LAS_BLAID_STAR_Lines.geojson`).
- **Alias file** - `Departures.txt` or `Arrivals.txt`: a command per airport and procedure that draws
  its fixes (`.laxDOTSSf`, `.lasBLAIDf`). A STAR lists its transitions first, then its bodies. The
  Alias Command Guide, under Info, has more examples and the exceptions.
- **Routes** - each airport gets the bodies the FAA's data assigns it (all of them when the
  procedure has no assignments), plus every transition. When the data assigns bodies to some
  airports but not others, a departure's left-out airport gets only the transitions, and a STAR's
  gets every body.
- **Area** - the ARTCCs you tick (an arrival serving airports in two ARTCCs goes with each airport's
  own), the ROI, or everything. With **ROI**, **Which Departures (or Arrivals) the ROI Keeps**: every
  procedure for an airport inside it, or any procedure with a fix inside it. The area limits the
  alias file too.
- **Amendment Date** - **No** for every procedure, or **Yes** for only those amended in the last *N*
  cycles (1 is the selected cycle only; What You'll Get names the oldest cycle kept), the last *N*
  days (counted from today, not the cycle's effective date), or since a date.
- **Names** - the FAA computer code without its version (`DOTSS2.DOTSS` is `DOTSS`; a STAR's runs the
  other way, so `AALAN.BLAID2` is `BLAID`), or the name without punctuation when there's no code
  (`O'HARE` is `OHARE`).
- **CRC ERAM Defaults** - one set for every procedure's Lines, Symbols or Text.

### NAVAIDs tab

- **NAVAID Types** - all on to start; an unticked type is left out of the GeoJSON. The alias file
  always has every type. NAVAIDs marked SHUTDOWN are always left out.
- **File Layout** - **All-in-One File** (`NAVAIDs_Symbols`, `NAVAIDs_Text`) or **One File per Type**
  (`NAVAIDs_VORTACs_Symbols`, …).
- **Files** - Symbols, and Text: the identifier, then the name and type (`CGT` /
  `CHICAGO HEIGHTS VORTAC`).
- **NAVAID Symbol Style** - with **All-in-One File** and CRC-ERAM defaults on the Symbols file: **By
  NAVAID type** (you choose the fan markers' symbol), or **The same symbol for every NAVAID**.
- **`Navaids.txt`** - a `.nav` command for each identifier and each name, showing the name, type,
  frequency, and ARTCCs. NAVAIDs that share an identifier (`ABQ` is a VORTAC and a VOT) share one
  command. It covers every operational NAVAID; the types and the area only limit the GeoJSON.

### Fixes tab

A symbol and a label (its identifier) for every NASR fix. No Lines or alias file.

- **File Layout** - **All-in-One File** (the default: `Fix_Symbols`, `Fix_Text`), or one file per
  fix use (`Fix_WYPNT_Symbols`), per chart type (`Fix_ENROUTE-LOW_Symbols`; a fix on several charts
  goes in each, one on none in `Fix_NO-CHART_Symbols`), or per fix use and chart type combination you
  add under **Combinations** (`Fix_ENROUTE-LOW-WYPNT_Symbols`). Untick any fix uses or charts you
  don't want.
- **Area** - with **ROI**, a fix is included when it's inside the ROI.

### Procedure Charts tab

Built from the FAA's **d-TPP Metafile** - its index of approach plates, SIDs, STARs, airport
diagrams and the rest - not NASR. The FAA posts it only 15-18 days before a cycle starts; until then
the cycle is *partial*, and the run goes ahead without Procedure Charts' files.

- **Outputs** (on or off on the General tab) - `Procedure_Changes.md` (what changed this cycle) and
  `Procedures.json` (every current chart) for the airports you pick, and `Faa_Chart_Recall.txt`
  ([chart recall commands](#faa-chart-recall-commands) for every chart at every airport, not just the
  ones you pick). While `Faa_Chart_Recall.txt` is on, the cards below say they don't apply to it.
- An amber box at the top says when the cycle's metafile is missing, or, with
  `Procedure_Changes.md` on, when the previous cycle's is (deleted charts then go unlinked).
- **Area** - which airports the documents cover: **Facilities** (every airport of the ones you
  tick), **ROI** (every airport inside it), **Everything** (every airport in the metafile), or
  **None**. Nothing is clipped.
- **External Procedures in Our Airspace** (on to start) - also includes the procedures at airports
  outside your facility (Settings ▸ Facility) that have a waypoint inside it: any point of any body
  or transition that NASR puts in your ARTCC, high or low. A changed one counts if its route did
  before or does now, so one that left your airspace still shows. It covers departures (ODPs and
  SIDs) and arrivals (STARs) only, for now, and only the chart types ticked under **Chart Types**
  come in. It needs a facility set in Settings, and isn't used with **Everything**.
- **What the cards add** - even outside the area: the **Airports** you list (FAA or ICAO ID),
  **Additional Airport-Specific Procedures to Include** (one airport's version of a procedure), and
  **Additional Procedures to Include**, by name (every version of it). With **Everything** they
  aren't used, and keep their lists. **Chart Types** sets which kinds of chart a whole airport adds;
  a procedure picked by name is always included.
- **The two procedure cards take departures (SIDs and ODPs) and arrivals (STARs) only**, each listed
  by its name without its number, so it stays included when the FAA renumbers it: pick
  `BRWNZ FOUR (RNAV)` and `BRWNZ` is listed, which brings in `BRWNZ FIVE (RNAV)` once that replaces
  it. Under each one, the card shows what it brings in from the cycle picked, or, in amber, that the
  cycle has none by that name. A few names are shared by two procedures (`OCEAN FOUR`, a departure,
  and `OCEAN THREE`, an arrival): listing the name brings in both.
- **Airports** takes a list: type or paste up to 100 IDs, separated by spaces, commas, or new lines,
  and press Enter or **Add**. Any it can't add stay in the box, with why underneath: not an airport
  this cycle, already listed, or already included by the area. **Additional Procedures to Include**
  takes Enter or **Add** too.
- **Procedures.json Fields** - the optional fields the JSON carries.
- **Chart Recall Help Command** - whether `Faa_Chart_Recall.txt` starts with a `.note` command that
  shows how an instrument approach's (IAP's) chart recall command is put together (on by default),
  and its name: `.helpCHARTRECALL`, or one you type, letters and numbers only (the dot is added for
  you). For any other chart,
  the note points to your facility's command guide or FE-Buddy's. It greys out while
  `Faa_Chart_Recall.txt` is off.

**`Procedure_Changes.md`** has a section per facility: yours first, then the rest alphabetically,
then "Other". Each lists the airports that changed, Class B first. A changed chart links to the FAA's
comparison PDF, a new one to its chart, and a deleted one to its last chart. A chart with more than
one page links each page the same way, the rest on a "More pages" line, and says when a page is
different from its chart: "(unchanged)" links to a page that didn't change, "(new page)" to one
added to a chart that isn't new, and "(removed)" to the last version of one taken off a chart that's
still in use. A STAR at several airports is listed under each, with "Also serves" naming the
others. A chart that's there only for its route says so: "In ZDC: its route has a fix there
(DUCKY, OTTTO)", naming up to five. A chart listed only for a change from the previous mid-cycle (the
28-day edition the FAA publishes between its 56-day ones) says "Reported in the previous mid-cycle
(2612)." **`Procedures.json`** lists the same airports' current charts,
and marks those with `"includedBecause": "routeFixInFacility"` and their `facilityFixes`. Neither is
shown for a chart at an airport in your own facility.

#### FAA Chart Recall commands

One `.OPENURL` command per page of every current chart, after the help command (`.helpCHARTRECALL`,
unless you turned it off or renamed it):

```
.dtwI22Lc .OPENURL https://aeronav.faa.gov/d-tpp/2609/00058IL22L.PDF  ; DETROIT METRO WAYNE COUNTY-ILS OR LOC RWY 22L
```

A command is `.`, the airport's FAA ID in lower case, the chart's code, then `c`; page 2 onwards adds
the page number (`.dtwHHOWEc2`). An approach's code is its type, variant and runway, one command per
"OR" part (`ILS Y OR LOC Y RWY 22L` is `.dtwIY22Lc` and `.dtwLY22Lc`), with no leading zero on the
runway (`RWY 06` and `RWY 6` are both `6`); a departure's or STAR's is its
name without the version (`JALEX3.JALEX` is `JALEX`); the airport diagram is `APD`. **Info ▸ Alias
Command Guide** has every code, with examples for your controllers.

There's no command for `HI-` and `COPTER` charts, PRM, Category II/III, converging and numbered
(`VOR-1`) approaches, GLS and LOC/NDB parts, AAUP pages and alternate minimums. A chart FE-Buddy
doesn't know yet is named on the Review tab - please report it.

### Telephony tab

Writes `Telephony.txt` for every operator in the FAA's list: an `.id` command for its 3LD and one
for its telephony (`.idAVA`, `.idAVIANCA`; just one when they're the same, `.idNASA`), each showing
the operator's card. Operators that share a command show a card each. Telephony has no area.

- **Virtual Airlines** - add your facility's own (3LD, telephony and virtual organization). Each gets
  the same two commands and a card marked `--VA--`, after any real operator with the same 3LD or
  telephony.
  Only one card is written for each 3LD and telephony: a virtual airline with a real operator's is
  left out (the tab flags yours), and so is one of the list's with yours.
  - **Include the Virtual Airline List (GNG + VATSIM-Radar)** adds several hundred virtual airlines
    after yours: the list VATSIM-Radar shows, built from GNG's fictional airlines and VATSIM-Radar's own
    additions. Runs download each part at most once a day; **Download the latest list** fetches both
    now. A part that can't be downloaded is named in amber, and its last copy is used.
- The operators come from FAA Order JO 7340.2, Chapter 3 (Sections 1 and 4, linked from What You'll
  Get), downloaded every run. Entries with no three-letter designator or no telephony, and expired
  special call signs, are left out.

### Wx Stations tab

A symbol and a label for every US and US-territory station that reports METARs, from
aviationweather.gov's station list (not NASR), downloaded every run. No Lines or alias file.

- **What Files Do You Want?** - Symbols, and Text: the ICAO ID, then the IATA ID and site name
  (`KDTW` / `DTW_Detroit/Metro Wayne Cnty`).
- **Area** - with **ROI**, a station is included when it's inside the ROI.

### Add Custom Aliases tab

vNAS takes one alias file per facility, so every run that makes an alias file writes
`Aliases\Combined_Alias.txt`: every sub-service's alias commands, then - if you answer **Yes** - your
facility's own, which win because CRC uses the last copy of a command. Upload that one file. The tab
is greyed out while no sub-service makes an alias file.

Your files are added in the order listed. Each is one line - its name, how it stands, **Check** and
the order buttons - until you click it open for its address and credential:

- **Add local file** needs a file holding alias commands. For **Add remote file** on GitHub, paste
  the file's page or its Raw link; FE-Buddy shows it as the Raw link. Never put a password or token
  in the address: for a private repository, choose a **Credential**
  ([GitHub token guide](GitHub-Token-Guide.md)).
- **Check** reads the file now. If GitHub won't show it, Check asks whether the repository is private
  and points you to the token guide - or, with a credential chosen, to its
  [troubleshooting](GitHub-Token-Guide.md#if-something-goes-wrong).
- Every run reads them fresh. One that can't be read is left out with a warning: don't upload until
  it's fixed. With none at all, the Review tab warns that uploading would remove your facility's own
  aliases from vNAS.
- A `.FeUseOnly` line in your files moves to the top.

### File Names tab

Choose **Yes** to rename files: every file the run will write is listed under it, by folder,
following the other tabs' settings.

- Every file starts ticked: untick the ones that keep FE-Buddy's name (**Rename none** unticks them
  all) and type a new name, without the extension, for the rest - `ZOB High` becomes
  `ZOB High.geojson`. A ticked file with no name, such as one a later setting adds, turns the tab red.
- A name can't be empty, contain `\ / : * ? " < > |`, end in a dot or an extension, be a name Windows
  reserves (`CON`, `NUL`, …), be over 100 characters, or match another file's.
- Departures and Arrivals GeoJSON files can't be renamed: there's one per procedure.
- While **Alias File Exports** (General tab) is **No**, the sub-services' own alias files aren't listed.
  Their new names are kept for when it's **Yes**; `Combined_Alias.txt` is always listed.

### Preview Settings tab

What the run will do, tab by tab: each tab's What You'll Get, then the settings it leaves out, such
as the ROI's corners, FE-Buddy properties and CRC ERAM defaults. A red tab blocks the run; unsaved
changes are saved first (you're asked). **Run AIRAC Service** starts it. If the
cycle's folder already has files, choose **Overwrite files** (other old files stay), **Delete all
files** (emptied first, not to the Recycle Bin) or **Cancel**.

**Duplicate Alias Commands** (while an alias file is in the run) - what the run does when more than
one line of the alias files uses a command, since CRC can only run one of them:

- **List them in Duplicate_Alias_Commands.txt** (to start).
- **Stop and let me choose, before the alias files are saved** - the run opens a window with each
  command's lines. Choose **Keep** for one, and **Leave out** or **Rename to** for the others; a new
  command can't be one the run already uses, your custom alias files' included. **Save choices and
  finish the run** carries on; **Stop the run** ends it with no alias file and no
  `Combined_Alias.txt` saved.

Your choices are saved and made in every later run, whichever option is picked, so only a new
duplicate asks again. **Saved Choices** lists them; remove one to be asked again, and the Review tab
says when one no longer matches a duplicate.

### Review tab

Progress, then **Errors**, **Advisories** (output you might expect but won't find, and why),
**Results** for each sub-service (each group of messages has a copy button), and **Output**: the
folder and how many files were written, with **Open output folder**.

## File Conversions

Converts files you already have into GeoJSON; it doesn't need the AIRAC data. Pick the **Source**
(for ERAM, then the **File**) and the **Output**, then **Continue** to that conversion's page; the
back arrow returns to the picker. Each page has **Source Files** - every matching file in a folder
(remembered), or files you pick (forgotten when FE-Buddy closes) - and **CRC ERAM Defaults**,
written into every file unless you untick **Include**. The **Convert** button at the foot runs it
(offering to save first), and the results show under it. A record that can't be read is skipped and listed there.

### DAT to GeoJSON

Source **FAA Radar Video Map .dat files**: FAA `.dat` RADAR Video Maps, one `.geojson` each, with the
same name. CRC ERAM Defaults: Lines only.

- **Cropping** - keep only what's within this many NM of the map's point of tangency; blank converts
  the whole map. A line crossing the edge is cut there, not dropped. The distance applies to every
  file in the run, so convert maps that need different distances separately.

### SCT2 to GeoJSON

Source **Legacy Sector File (.sct2)**: VRC sector files (`.sct2` or `.sct`), each into a folder of
its own: `ARTCC`, `ARTCC-HIGH`, `ARTCC-LOW`, `LOW-AIRWAY`, `HIGH-AIRWAY`, `GEO`, `LABELS` and
`REGIONS` (as filled areas), plus a file per diagram in `SID\` and `STAR\`. Airports, VORs, NDBs and
fixes aren't written; their names only locate points. Lines are joined back up, so files stay small
and dashes stay dashed. CRC ERAM Defaults has a Lines panel and a Labels panel. VRC colours aren't
carried over.

### ERAM to GeoJSON

Source **FAA ERAM Adaptation Files**, file **Geomaps.xml**: the `Geomaps.xml` of an ERAM adaptation
export, into an `ERAM_TO_GEOJSON` folder. Each map is named after its `GeomapId` and button label:
`CENTER_CENTER-MAP`.

- **Source Files** - `Geomaps.xml`, or a folder (the whole unzipped export works). One per run.
- **Output Layout** (hover each for the files it writes):
  - **By Filters** - a folder per set of filters (`Filter_01\Filter_01_Lines.geojson`). The fewest
    files.
  - **By Attributes** (the default) - a file per look, named after it. The most files, and the
    easiest to rename for your GeoMaps.
  - **Raw** - one file per map, one feature per element, each carrying its own look. A reference to
    check the others against in CRC.
  - **Raw Plus** - Raw, but with far fewer features.

  In every layout but Raw, lines that share every property are joined and such symbols become one
  feature (a MultiPoint); labels stay one feature each.
- **CRC ERAM Defaults Source** - **From the XML**, **From the XML, filling gaps from the card** (what
  gives a look to objects with no BCG or filters) or **From the card only**. Hover each for
  an example. The CRC ERAM Defaults card shows only when the card is a source.
- **FE-Buddy Helper Properties** - optional `feb.*` fields saying where each feature came from.
- With the export's `ConsoleCommandControl.xml` beside `Geomaps.xml`, it also writes
  `ConsoleCommandControl.txt`: the console's brightness and filter menus, and the maps on each.
- **Each run empties `ERAM_TO_GEOJSON` first** (it asks before it does). Move out anything you want
  to keep.

A value CRC can't draw (a `DME` symbol, say) is left out, and the results say what CRC will draw
instead. Text ERAM keeps hidden is left out, and ERAM's colours aren't carried over.
SAA objects (`MapObjectType` `SAA`) are always left out, in every layout: they're of little use on VATSIM,
and the results say how many were left out.

## Output files

Every AIRAC Service run of a cycle writes into one `AIRAC_<cycle>` folder in your output folder
(Settings ▸ Default Output Directory, inside `FE-Buddy_Output` if that's on):

```
<output folder>\
└── FE-Buddy_Output\
    ├── AIRAC_2610\
    │   ├── Duplicate_Alias_Commands.txt   (when the run wrote an alias file)
    │   ├── Aliases\                       Combined_Alias.txt: every sub-service's alias commands
    │   ├── Geojson\                       every GeoJSON file
    │   └── Publication_Docs\              Procedure_Changes.md, Procedures.json
    ├── DAT to GeoJSON\
    ├── SCT2 to GeoJSON\
    └── ERAM_TO_GEOJSON\                   emptied by every ERAM run
```

- Every file is ready for vNAS; for the aliases, upload only `Combined_Alias.txt`.
- A folder is only made when something goes in it, and an empty file isn't written.
- The conversions replace any file of the same name.

**`Duplicate_Alias_Commands.txt`** lists every alias command that more than one line uses across the
run's alias commands (CRC runs only one of them), grouped by ARTCC - yours first - then `TELEPHONY` and
`OTHER`, each line under the name of its section of `Combined_Alias.txt`. The Review tab warns when there are any. A duplicate your choices settle (see
[Preview Settings](#preview-settings-tab)) isn't listed.

## Map

A map for checking GeoJSON files and setting your Region of Interest. **Set ROI…** in Settings and
**Pick on map…** on a tab open the same map in a window. Opening Map collapses the menu on the left
to give the map room, and leaving Map expands it again, unless you collapse or expand it yourself.

- **Toolbar** - hover a button for what it does. A map opens where the last one was left.
- **Zoom** - the box beside the zoom buttons shows the zoom as a percentage of your home view
  (Home is 100%); type one and press Enter. The wheel zooms 25% a notch, or 1% with **Shift** held.
- **Base map** - US states, coastlines and lakes, gridlines, and their opacity. Your choices apply to
  every map.
- **Default Region of Interest** - **Edit ROI**, drag a box (or type its corners), then **Save**.
  **Shift + drag** draws and saves in one go. A box can cross the antimeridian (AM), the 180°
  meridian west of Alaska; typed corners that look the wrong way round ask whether it does. In a map
  window, the button is **Use this ROI**.
- **AIRAC Cycle** - pick a cycle, then:
  - **Live data** - ARTCC boundaries, towered airports and VOR / VORTAC / TACANs, straight from the
    FAA data, no run needed.
  - **Output of the AIRAC *cycle* run** - the gear picks any GeoJSON file that cycle's run wrote. Pick
    another cycle and the same files from its run are shown.
- **Your Files** - **Load GeoJSON…** opens files from anywhere. One that can't be drawn says why.
  **Show all files** shows or hides them all; right-click a file for **Deselect all files except this
  one**. **Reset** takes them all off the map.
- **Home View** - **Use current view** sets where **Home** takes you (and where the very first map
  opens); **Reset** goes back to the contiguous US.
- **Properties** - **Ctrl + click** a line, dot or label to see what it is: a file's properties as
  written (and where it is in the file), or what the AIRAC data says about a live airport, runway,
  NAVAID or boundary. Overlapping shapes are listed, top first (up to 25), and drawn highlighted. A
  polygon is picked at its outline. The copy button copies a file's properties as JSON. **Esc**
  closes the panel.

## Settings

Press **Save** at the top to keep your changes (credentials and the Main Window card save at once).
**Export…** and **Import…** share your setup, leaving out this PC's own (update channel,
credentials, FE-Buddy's GitHub token, which News you've read, where the window was). An import asks
where the settings go - a new profile, added to the profile in use, or in place of its settings -
and shows what will change first.

- **Settings Profile** - a profile is a whole set of settings: keep one for each facility, or one
  for each kind of run (say, GeoJSON every few cycles and aliases every cycle). Choose one in the
  list to switch to it; **New…** makes one (a copy of the profile in use, or every default),
  **Rename…** and **Delete…** act on the one in use. The update channel, which News you've read,
  FE-Buddy's GitHub token, your saved credentials and the Main Window card are the same in every
  profile.
- **Facility** - your ARTCC (ticked to start on the tabs that pick ARTCCs, and listed first in
  reports), and the **Default Output Directory** (the Desktop to start, with a `FE-Buddy_Output`
  folder inside unless you untick it).
- **Default Region of Interest** - **Set ROI…** opens the map. A tab whose area is **ROI** uses it,
  unless you pick **An ROI specific to *tab*** there.
- **GeoJSON Files** - **Maximum Coordinate Precision**: 5, 6 (the default) or 7 decimal places, or
  **Do not round**. **File Layout**: single line (much smaller files), or pretty-print to read in a
  text editor.
- **Credentials** - tokens and passwords for protected downloads, such as a private GitHub alias
  file. Kept in Windows Credential Manager and removed when FE-Buddy is uninstalled. See the
  [GitHub token guide](GitHub-Token-Guide.md).
- **FE-Buddy's GitHub Requests** - advanced: a GitHub token for FE-Buddy's own update checks, News
  and update downloads, to get past GitHub's limit of 60 requests an hour. Most people never need it.
- **Updates / Update Channel** - the update channel (Stable suits almost everyone; Beta and Alpha
  are for development, not early access). It's set when FE-Buddy first starts and only changes
  here - updating never changes it. **Check for updates now** and **Open the Releases Page**.
- **Main Window** - **Remember window size and position** (on to start): FE-Buddy opens where you
  last closed it, maximized if it was. If that screen is gone, or its title bar would be out of
  reach, it opens in the middle of your main screen instead; on a screen now too small for it, it
  shrinks to fit. **Reset window size and position** moves it to the middle of your main screen now.
- **Reset / Uninstall**:
  - **Reset FE-Buddy…** - start over as if newly installed. Downloaded data, logs and settings
    backups always go; you choose whether to keep your settings and credentials. Your output folder
    is never touched.
  - **Uninstall FE-Buddy…** (installed copies only) - the same as uninstalling it from Windows
    Settings, with the option to save a copy of your settings first.

## Info

- **What's New in v3.0?** - what changed since FE-Buddy 2.x, including the new chart recall commands.
- **Alias Command Guide** - every alias command FE-Buddy makes, explained for controllers with real
  examples.
  - **Export FE-Buddy Alias Command Guide** saves it as a web page, Markdown or both, for your
    facility's website.
  - **Export Alias Command Practice** saves a web page that quizzes your controllers: they type the
    command for a chart, procedure, airway or ISR card, or the chart recall help command, and it says
    what's wrong and how the right one is built.
  - Both show the help command by the name saved on Procedure Charts and say it's for instrument
    approaches (IAPs) only. With the help command or the alias file off, they show `.helpCHARTRECALL`
    and say a facility may have renamed it or left it out.
- Links to this guide, the FAQ, the change log and the issue tracker.
