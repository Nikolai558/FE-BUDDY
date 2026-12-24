# FE-Buddy News
<!--
PostId format =  yyyy-mm-dd.#
  - Date/Time is always Zulu (GMT) time.
  - # = sequential number for the number of posts this day. The First post of the day is 1, while the third post is 3.
  - A new post's PostId must be later than every PostId already here. FE-Buddy marks a post as new
    only when its PostId is later than the newest one the user has already seen.
  - A post without a valid PostId (wrong format, or # of 0) is not shown in FE-Buddy.
  - Links can be relative to this file, which sits at the repository root: [User Guide](docs/Users/User-Guide.md).
-->

News concerning all things FE-Buddy will be posted here with the most recent post at the top.

---

## 2026-12-24
<!--
PostId: 2026-12-24.1
-->

**Version 3.0.0 Compiled!**

FE-Buddy 3 is stable

- **The first stable release of FE-Buddy 3**: the same as 3.0.0-beta.16, with nothing changed since
- **On the Stable update channel, or still on 2.x?** 3.0.0 is now offered to you too
- **What's new in 3.x?** It's all in the [change log](ChangeLog.md), under the pre-releases

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0)!!!

---

## 2026-12-01
<!--
PostId: 2026-12-01.1
-->

**Version 3.0.0-beta.16 Compiled!**

Procedure changes ready for the FAA's new 56-day metafile following the [29OCT2026 FAA Charting Notice](https://www.faa.gov/air_traffic/flight_info/aeronav/safety_alerts/media/TERM_26-07_CN_XML_mod_useraction_where_cn_flg_is_Y.pdf)

- **No double counting**: in a 56-day d-TPP cycle (like 2613), changes the FAA already reported in the previous 28-day mid-cycle no longer count as this cycle's
- **Still listed**: `Procedure_Changes.md` keeps them, marked "Reported in the previous mid-cycle (2612)."; `Procedures.json` shows them as unchanged
- **Deleted and re-added in the mid-cycle?** The chart is no longer listed as deleted

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.16)!!!

---

## 2026-10-31
<!--
PostId: 2026-10-31.1
-->

**Version 3.0.0-beta.15 Compiled!**

One alias file by default, no more SAAs, and a safer way back

- **Just `Combined_Alias.txt`**: alias commands now go only into `Combined_Alias.txt`, the one alias file vNAS takes. Want `Airports.txt`, `Faa_Chart_Recall.txt` and the rest too? On the AIRAC Service's **General** tab, set **Also export each sub-service's own alias file** to **Yes**
- **Heads up**: while it's **No**, a run deletes the sub-service alias files an earlier run left in `Aliases\`
- **ERAM to GeoJSON**: SAA objects are now left out, since they're of little use on VATSIM. The results say how many
- **Going back to an older release?** **Go back now** first offers to export the profiles that release can't read, so you can **Import…** them after you update again
- **Settings from a newer FE-Buddy** that this one can't read are set aside in `%APPDATA%\FE-Buddy\Reverted`, and FE-Buddy tells you when it opens

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.15)!!!

---

## 2026-10-20
<!--
PostId: 2026-10-20.1
-->

**Version 3.0.0-beta.14 Compiled!**

ROIs across the antimeridian, and boxes up to the poles

- **ROI across the antimeridian (AM)**: an ROI can now cross the 180° meridian west of Alaska. Draw it across on the **Map**, or type it with one longitude past ±180, e.g. SW 44, -206 / NE 90, -124
- **Typed it as 154 and -124?** Saving asks whether the ROI crosses the AM, and writes it the right way if it does
- **Map**: a box drawn or resized to the top or bottom of the map now reaches 90° (or -90°), not about 85°

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.14)!!!

---

## 2026-10-19
<!--
PostId: 2026-10-19.1
-->

**Version 3.0.0-beta.13 Compiled!**

Fewer pauses, and a big round of fixes

- **Please set these again**: your **Facility**, coordinate precision and default ROI in Settings, and the AIRAC Service's **General** tab, start on their defaults after this update
- **Faster**: FE-Buddy starts quicker and each page opens without a pause the first time. Switching cycles, tabs and profiles, panning the **Map** and the activity log no longer hold up the window
- **General tab**: opens on the cycle in effect (Current or Next), and its **Save** and **Undo last save** only touch its own settings
- **Updated from another Windows account?** An open FE-Buddy now notices and offers a restart
- **Fixes**: switching cycles keeps your unsaved ticks, a cycle that won't load says why, DAT and SCT conversions no longer overwrite a file that shares a name, and a save can't wipe a briefly locked settings file
- **Coming from beta.3 or earlier?** Your settings aren't carried over. Use **Import…** in Settings on `%APPDATA%\FE-Buddy\UserConfig.json`

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.13)!!!

---

## 2026-10-14
<!--
PostId: 2026-10-14.2
-->

**Version 3.0.0-beta.12 Compiled!**

Your help command's own name, and less clutter at home

- **Alias Command Guide** and **Practice**: they now use the chart recall help command name you saved on Procedure Charts
- **Chart Recall Help Command**: a new name must be letters and numbers only
- **Procedure Charts**: charts at your own facility's airports no longer get the "its route has a fix there" label. They're still included

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.12)!!!

---

## 2026-10-14
<!--
PostId: 2026-10-14.1
-->

**Version 3.0.0-beta.11 Compiled!**

Your neighbors' procedures, and a window that stays put

- **Procedure Charts**: the new **External Procedures in Our Airspace** card also brings in departures and arrivals at airports outside your facility that have a waypoint inside it, so you see their changes. It's on to start, and needs your facility set in Settings
- **Chart recall help**: `Faa_Chart_Recall.txt` now starts with `.helpCHARTRECALL`, which shows how an approach's chart recall command is put together. The new **Chart Recall Help Command** card turns it off or renames it, and the **Alias Command Guide** and **Practice** cover it
- **FE-Buddy remembers its window**: it opens where you closed it, at the same size, and maximized if it was. Settings ▸ **Main Window** turns this off
- **Fix**: `Procedure_Changes.md` links every page of a multi-page chart, not just the first

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.11)!!!

---

## 2026-10-12
<!--
PostId: 2026-10-12.3
-->

**Version 3.0.0-beta.10 Compiled!**

One command per approach runway

- **FAA Chart Recall**: runways no longer keep a leading zero. The FAA prints some runways as both `RWY 06` and `RWY 6`, which gave one chart two commands; now it's just `.aaaI6c`. `ILS Z OR LOC RWY 04L` at DTW is now `.dtwIZ4Lc`
- **What's New**, the **Alias Command Guide** (and its exports) and the **Alias Command Practice** show the new runway format, and the practice hints to leave the zero out

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.10)!!!

---

## 2026-10-12
<!--
PostId: 2026-10-12.2
-->

**Version 3.0.0-beta.9 Compiled!**

A faster start, and a new installer

- **Faster start**: the AIRAC Service is ready about 3 seconds after FE-Buddy opens instead of 9. The next and previous cycles finish loading behind it
- **New setup window** in FE-Buddy's own look replaces the old grey installer. It tells you up front whether it will install, update, repair or uninstall
- **Procedure Charts**: the two **Additional ... to Include** cards take departures and arrivals only, and keep each by name without its number, so `BRWNZ` stays included when the FAA renumbers it. Each shows what it brings in this cycle
- **Import Settings**: each choice now explains itself in a tooltip
- **Fix**: the **Reset FE-Buddy** window no longer runs off the bottom of the screen

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.9)!!!

---

## 2026-10-12
<!--
PostId: 2026-10-12.1
-->

**Version 3.0.0-beta.8 Compiled!**

Clearer names, and a welcome for new users

- **Procedures is now Procedure Charts**, so it isn't mistaken for Arrivals and Departures. Its add cards are now **Additional Airport-Specific Procedures to Include** (first) and **Additional Procedures to Include**
- **Arrivals and Departures**: What You'll Get shows the whole `.FF` command each alias runs
- **First launch**: a short welcome points new users to **Info** and the Discord
- **FE-Buddy Helper Properties** (was FE-Buddy Properties) has a clearer description
- **Visual fixes**: the update window's labels, the hover on Info's **Open →** links, and the collapsed menu's icons

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.8)!!!

---

## 2026-10-11
<!--
PostId: 2026-10-11.1
-->

**Version 3.0.0-beta.7 Compiled!**

Easier to read, from AIRAC Service to Settings

- **Clearer wording** on every AIRAC Service tab, File Conversions, and Settings. File names show as code
- **What You'll Get** now lists each file a tab writes and what goes in it, so most **Outputs** cards are gone
- **Every run writes `Combined_Alias.txt`**. Concatenate Aliases is now **Add Custom Aliases**: just say whether to add your facility's own alias files
- **GitHub tokens**: FE-Buddy warns you 57 days before one expires, under **Systems** and in the run
- `Navaids.txt` now has every NAVAID type
- **Map** collapses the menu on the left to give the map room, and **File Conversions** opens without a pause

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.7)!!!

---

## 2026-10-09
<!--
PostId: 2026-10-09.1
-->

**Version 3.0.0-beta.6 Compiled!**

Clearer filters on the AIRAC Service tabs

- **New Area card** on each tab: pick **ARTCCs**, **ROI**, or **Everything** (Procedures adds **None**). Only the one you pick applies
- For the ROI, use **the default ROI** or give the tab **its own**
- **What You'll Get with the Current Settings** now reads like a sentence: "Every arrival · **for** airports in ZOB · **and only** those amended this cycle"
- **Procedures**: the airports and procedures you list are added even outside the area you pick
- Your settings carry over. A tab that used its ARTCCs and an ROI together starts on its ARTCCs

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.6)!!!

---

## 2026-10-08
<!--
PostId: 2026-10-08.1
-->

**Version 3.0.0-beta.5 Compiled!**

A hotfix for Telephony's virtual airlines

- **Windows 10**: the virtual airline list downloads again
- The list now comes straight from its two sources: **GNG** and **VATSIM-Radar's GitHub**. Each is saved and falls back on its own copy, and runs download each one at most once a day (**Download the latest list** gets them now)
- **One card for each 3LD and telephony**: a virtual airline with the same 3LD and telephony as a real operator (`AAL AMERICAN`) is left out. The Review tab names them, and the Telephony tab flags yours
- If part of the list can't be downloaded, the tab says so in amber, with the reason
- When a download fails, FE-Buddy now gives the underlying cause (a TLS error, say), not just "see inner exception"

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.5)!!!

---

## 2026-10-07
<!--
PostId: 2026-10-07.1
-->

**Version 3.0.0-beta.4 Compiled!**

More from your beta feedback

- **No more uninstalling between versions**: your settings now carry over
- **Settings profiles**: keep a set of settings for each facility (or for testing) and switch at the top of Settings
- Every AIRAC Service card is tagged with the files it changes, and each tab starts with a **What You'll Get** summary
- **Duplicate alias commands**: have the run stop and let you pick which line keeps each one. Your choices are remembered
- **Ctrl + click** anything on the map to see its properties
- Fixes: the full VATSIM-Radar virtual airline list (about 700), `ALL` hours for full-time airspace, and a Systems box that flags a missing d-TPP Metafile

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.4)!!!

---

## 2026-10-05
<!--
PostId: 2026-10-05.2
-->

**Version 3.0.0-beta.3 Compiled!**

More from your beta feedback

- **File Conversions** starts by asking what you have: pick the source and output, then **Continue** to its settings. Results show right under **Convert**
- **General** tab: untick a sub-service's last file and it's left out; tick any file and it's back in
- **Procedures ▸ Airports** takes a list: paste up to 100 airport IDs and press **Enter**

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.3)!!!

---

## 2026-10-05
<!--
PostId: 2026-10-05.1
-->

**Version 3.0.0-beta.2 Compiled!**

Built from your beta.1 feedback

- **Uninstall FE-Buddy completely (removing its settings) before installing** - beta.1's settings aren't read
- The **General** tab is now one table: pick the sub-services and the files each one makes
- **Upload to vNAS is gone**: every file is ready for vNAS
- **Concatenate Aliases** builds the one `Combined_Alias.txt` to upload to vNAS
- Each tab lists its problems at the top and outlines the cards to fix in red
- Much smaller Symbols files, a new ERAM **Raw Plus** layout, and zoom shown as a percentage on the map
- Text is generally 10% larger and more readable

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.2)!!!

---

## 2026-10-04
<!--
PostId: 2026-10-04.1
-->

**Version 3.0.0-beta.1**

- Small beta release
- Special thanks to Matthew Kramer & Dave Wagner for initial feedback!

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-beta.1)!!!

---

## 2026-10-03
<!--
PostId: 2026-10-03.1
-->

**Version 3.0.0-alpha.4 Compiled!**

- New **What's New in v3.0?** page under Info
- Export an **Alias Command Guide** for your controllers (web page or Markdown)
- Add your facility's **Virtual Airlines** to Telephony
- New look: FEB logo and a Natural Earth base map

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-alpha.4)!!!

---

## 2026-09-30
<!--
PostId: 2026-09-30.1
-->

**Version 3.0.0-alpha.3 Compiled!**

**On alpha.2?** It won't offer you alpha.3 until you open Settings ▸ Updates, choose **Alpha** and press **Save**.

- Choose how far airway lines stop short of fixes and NAVAIDs
- ERAM to GeoJSON writes the original ERAM_2_GEOJSON tool's layouts
- Your custom aliases now replace FE-BUDDY's in `vNAS_Alias.txt`
- **Update available!** badge, plus Reset and Uninstall in Settings
- Lots of smaller fixes and polish

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-alpha.3)!!!

---

## 2026-09-29
<!--
PostId: 2026-09-29.1
-->

**Version 3.0.0.alpha.2 Compiled!**

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-alpha.2)!!!

---

## 2026-09-28
<!--
PostId: 2026-09-28.1
-->

**Version 3.0.0.alpha.1 Compiled!**

Check it out [HERE](https://github.com/Nikolai558/FE-BUDDY/releases/tag/3.0.0-alpha.1)!!!

---

## 2026-09-26
<!--
PostId: 2026-09-26.1
-->

**News Page Created!**

Nothing to really see here, move along...
