## 2026-12-29 - 1.1.1.31 - Optional rotation commands

- **Fixed missing `/rotation` messages from command triggers.** Loot Goblin skips the command when Rotation Solver Reborn is unavailable and continues processing the other triggers.

## 2026-12-26 - 1.1.1.30 - Compact map and farming windows

- **Updated the map workspace.** Refresh sits beside the queue heading. Wide layouts show the map list and run details together, with prices and Use price actions on the same row.
- **Updated Alexandrite farming.** Current resources and run status share the top of the window. Controls wrap at narrow widths.
- Support the combat backend bundled in God Mod Companion for combat and preset handoff.

2026-12-25 - 1.1.1.29 - Dependency update

- **Updated ECommons to 3.2.1.15.** The bundled dependency uses the current ClientStructs placeholder signature.

2026-12-24 - 1.1.1.28 - Guide window

- **Fixed the Guide dimming the game and blocking the main window.** The guide opens in its own window so you can keep using the plugin while reading.

2026-12-17 - 1.1.1.27 - First map run guide

- **Added a first map run guide.** Open **Guide** from the main window for map queue and party settings on the opener, and FrenRider travel settings on the other characters.

2026-12-14 - 1.1.1.26 - Localized retainer menus

- **Fixed retainer map retrieval on translated clients.** Loot Goblin reads the item inventory label from the game, including on global clients using a Traditional Chinese text patch.

2026-12-13 - 1.1.1.25 - BossMod Reborn combat startup

- **Fixed BossMod Reborn combat startup.** Loot Goblin uses God Mod Companion's published combat and movement presets and resumes the selected preset when map combat starts.

2026-12-07 - 1.1.1.23 - CN retainer map retrieval

- **Fixed CN retainer map retrieval.** Loot Goblin locates the localized Summoning Bell and recognizes the retainer item inventory option.

2026-12-06 - 1.1.1.22 - Party restoration after World Visit

- **Fixed party restoration after map shopping.** Loot Goblin uses native same-world and cross-world invites after returning from a World Visit.

2026-11-28 - 1.1.1.20 - Backdrop resource cleanup

- Release background blur and image resources while window fonts load or if glyph validation fails. The configured backdrop returns once fonts are ready.

2026-11-28 - 1.1.1.19 - On-demand interface resources

- Load window fonts and text shaping when the interface opens, then release them when it closes.
- Allocate background rendering and audio resources only while their appearance features are in use.

2026-11-27 - 1.1.1.18 - BossMod preset refresh

- **Fixed BossMod preset refresh.** Loot Goblin retains the existing `FRENRIDER - RANGED` preset and its selection if a refresh fails.

2026-11-22 - 1.1.1.17 - Linux compatibility pilot

- **Fixed bundled navigation data lookup** by using the plugin path supplied by Dalamud. This build is available for Linux testing through the normal plugin updater.

2026-11-19 - 1.1.1.16 - Combat AI command state

- Let normal combat AI updates try again when neither command was accepted.
- Remember accepted On requests when outdoor suppression ends so normal Off handling can resume.

2026-11-15 - 1.1.1.15 - Startup font loading fix

- Fix a startup error when loading the bundled UI fonts.

2026-11-15 - 1.1.1.14 - Bundled UI fonts

- Use AethertekUI's shared OFL-licensed Selawik Regular, Semibold and Bold so UI text no longer depends on Windows-installed fonts.
- Preserve the existing text sizes, CJK language faces and Dalamud language/game-symbol merges.

2026-11-14 - 1.1.1.13 - GodMod compatibility

- **Added GodMod support:** Use a single compatible GodMod or BMR provider for automatic combat; multiple BossMod providers block preset activation.
- **Updated combat commands:** Route default combat commands through `/gmai` when using GodMod; preserve custom lists, overrides and command order.
- **Updated preset safety:** Verify preset modules and strategies before an AI on command, and require a new run after provider replacement.
- **Updated danger detection:** Include GodMod hazards in outdoor combat suppression and the BossMod danger display.

2026-11-12 - 1.1.1.12 - Highlight contrast

- Add Highlight contrast (0–100%) to Appearance and Colour, defaulting to 50% when absent. Preserve saved zero and custom values.
- Use AethertekUI 0.3.2 for clearer controls and selection states while retaining palettes, native styling, opacity, language and existing plugin behavior.

2026-11-11 - 1.1.1.11 - Per-request AutoDuty control

- **Added map-run IPC option:** Set keepAutoDutyEnabled to true to leave AutoDuty enabled for that request.
- **Startup defaults:** Omitted or false continues disabling AutoDuty; manual starts and DAD retain that behavior.
- **Request lifetime:** Keep the option within its admitted run; ReAction disabling remains unchanged.

2026-11-08 - 1.1.1.10 - Shared UI refresh

- Update the shared UI library with the reviewed text/control and glass-rendering changes while retaining existing controls and map-run behavior.

2026-11-08 - 1.1.1.9 - Supported map-run IPC

- Add supported map discovery, requested run counts, queued start/status and owned cancellation IPC around the existing normal map and Alexandrite runners, including Mysterious Maps. Preserve the separate gather IPC contract.
- Scope optional automatic FATE-sync suppression to the admitted run. Keep saved map queues and settings untouched, preserve later manual changes, and report native rejection, failure and confirmed completion separately.

2026-11-04 - 1.1.1.8 - God Mod Companion Dhog healer rotations (I745)

- Use Dhog WHM, SCH, AST and SGE in the distributed ranged preset; remove Xan healer modules and duplicate HealerAI while preserving other job strategies.
- Require registered God Mod Companion rotations and matching loaded preset strategies for automatic BMR healer activation. Warn clearly when unavailable; preserve manual presets, movement-only presets and optional rotation providers.

2026-11-04 - 1.1.1.7 - BMR factory commands and ADS repair cities (I724/I734-I737)

- Make the factory landing/duty commands use BMR for attacks and movement, selecting the packaged role combat preset rather than its movement-only preset. Keep optional external rotations and custom command batches available.
- Migrate exact previous factory lists once, globally and per character. Preserve custom lists, inactive overrides, finish commands and later choices.
- Offer all seven cities for both traveling NPC repair modes, preserve saved mode IDs and local repair, and require the exact ADS capability before new no-inn city dispatch.

2026-11-01 - Automatic BMR targeting on combat activation (unversioned)

- Clear BMR manual targeting before LootGoblin enables its passive combat AI so it can acquire enemies and approach them while RSR handles actions. Withhold activation if the targeting command cannot be dispatched; preserve later commands in custom batches.

2026-10-31 - Typed RSR activation triggers (unversioned)

- Send exact /rotation Auto and /rotation Manual triggers through RSR's current operating-mode IPC after applying the configured targeting preference. Count activation only when IPC accepts it, without a chat fallback. Preserve custom commands, extra arguments, cancellation, command order and per-character overrides.

2026-10-29 - Shared appearance and Glasswork backgrounds (1.1.1.4)

- Add native styling and movement/resize lock controls to titlebars, Settings and /lg or /lootgoblin commands: style [on|off], lock and unlock. Preserve map profiles, native identities, fonts and opacity/fade.
- Adopt shared Glasswork only on structural backgrounds. Retain independent style blur preferences, initially 75% Frost enabled for Glassmorphism. Add Waves, all three Lights effects, Image mode and the native image picker; screenshot pause starts off and is available in Colour and Transparency.
- Ship the adapter Glasswork DLLs and MIT notice. Local checks remain separate from game/GPU, detached-window, picker and screenshot acceptance.

2026-10-26 - 1.1.1.3 - Shared appearance materials

- Add Glassmorphism, Spatial and Cyberpunk across Main, Settings, Alexandrite, appearance popups and font status while retaining Auto, Picker and LCARS, the six original font roles and native actions.
- Add independent material palettes, individual/current-palette resets, four LCARS colour choices, and Glass animation, numeric speed and three separately editable wave colours. Preserve wave choices during palette resets and allow editing with animation off.
- Translate the new controls in all fifteen catalogs. Preserve existing map, purchase, navigation, party, integration and configuration behavior.

2026-10-23 - LCARS appearance (unreleased)

- Add LCARS after Auto and Picker, with segmented Main/Settings/Alexandrite headers, inset framed panels, coloured collapsing sections, outlined actions and blue switches. Retain conditional Start/Stop/Pause/Resume, map columns and all existing settings tabs.
- Add default-muted UI tones shared by Main, Settings and the native titlebar speaker, plus the existing Krangle shortcut. Keep manual RGB values and original automation settings; translate new controls in every supported catalog.
- Pin the consumer workflow to the published AethertekUI baseline. Keep the current plugin version unchanged.

2026-10-20 - Independent UI colours

- Add Auto (default) and Picker in Colour and Settings, with independent Background, Controls and Text choices. Preserve the existing automatic palette, saved manual choices, native controls and unrelated settings. Translate the editor in every supported language.

2026-10-11 - Culture-safe external settings and timestamps (I538)

- Read ADS utility completion timestamps using the JSON timestamp contract so the same UTC instant is retained across system locales and calendars.
- Format fractional healing settings for RSR's current-culture parser while retaining the same thresholds, settings and dispatch order.

2026-10-11 - Native titlebar runtime status (I536)

- Show the current runtime stage and reason in native titlebars, including completed/target run counts while farming Alexandrite. Restore the packaged Settings icon.
- Add default-on Show titlebar status and Detailed titlebar status controls in Appearance. Detailed off retains the concise state and available run counts; hover retains the full reasons and warnings. Preserve automation and current save routes. No release version change.

2026-10-11 - Native titlebar appearance shortcuts (I532)

- Add Language, Compact, Transparency and Colour to applicable native window titlebars through AethertekUI. Reuse current editors and save routes, retain main visibility preferences and grouped Settings, remove the moved body shortcuts and their unused spacing, and preserve existing action order, title clipping, motion, opacity and release versions.

2026-10-10 - Packaged BMR movement presets

- Bundle FrenRider's six BossMod presets and refresh their named definitions when a map run starts. Before enabling BMR, confirm its saved AI and active selections use the current job's passive tank, melee or ranged preset, leaving combat actions to the existing rotation commands. Stop activation visibly if installation or selection fails; retain custom command lists and release version 1.0.0.5.

2026-10-10 - Compact defaults and main appearance controls (I521)

- Apply Compact on once, with main Compact and Transparency controls hidden. Keep density, transparency and independent visibility choices in Appearance settings; preserve later choices, opacity, automation and unknown saved fields. Advance the release from 1.0.0.4 to 1.0.0.5.

2026-10-09 - Tight compact list grids (I503/I509)


- Apply the adjacent-row style to the compact map queue and let its editors set row height, retaining run counts, inventory sources and gather/buy controls.

2026-10-09 - Separate XA Slave log-tools shortcut (I512)

- Add Open XA Slave log tools beside the existing manual support exporter when XA Slave is loaded. The new action opens Utility > XA Mods only; preserve the Copy / ZIP button, its handler and cap warning. No automatic cleanup, provider loading or settings changes.

2026-10-09 - Manual Dalamud support log export (I506)

- Add Copy / ZIP Dalamud log and Open Export Folder to the existing settings/support interface. At 100 MiB or above, warn that logging may have stopped and recent activity may be missing; require another explicit click to export. Exports stay local and can be shared or removed manually. Preserve saved settings and release versions.

2026-10-08 - GitHub Actions shared-library repair

- Build against published AethertekUI main so current shared APIs are available. Retain repository-specific read-only SSH deploy keys, which do not expire, and disabled credential persistence. Publish library APIs before consumer changes.

2026-10-07 - Packaged image branding and operator guidance (I500/I497/I499)

- Use the existing packaged icon in Main branding/titlebars with aspect-ratio fitting and a stable reserved box. Preserve native titlebar controls, saved geometry, motion and complete-window opacity. Copy the original icon beside direct and packaged DLLs as icon.png while retaining the nested images copy.
- Refresh concise README guidance for appearance, focus fade, titlebar shortcuts and this plugin's existing setup/automation controls.
- Probe the optional Hindi menu caption once per existing font generation. Disable only that choice with an ASCII caption when unavailable; retain selected-catalog checks and show explicit ASCII Hindi failure status with a saved Use English action (I499).

# Changelog

## Unreleased - Button sizing (I491)

- Use font-aware Toolbar sizing for ordinary buttons and reduce the main run-action heights while retaining complete labels and icons. Preserve fonts, native IDs/actions, requested widths and small/dense controls.
- Current Debug/x64 compilation passes. Final actual-product native checks pass 9714 assertions across 32 focused scenes and 112 pointer activations, with integer exit 0 in all 2 routes. Coverage uses English/Hindi captions, original exercised font roles, both densities, 100/150 percent scale and enlarged text; game/GPU acceptance remains separate.

## Unreleased - CJK atlas construction

- Request a 4096 x 4096 managed atlas and merge one bundled Noto CJK face per font role for the selected language, including Simplified and Traditional Chinese aliases. Preserve existing font sizes, glyph ranges, Windows and symbol fonts, and font lifecycle.

## Unreleased - Native titlebar shortcuts

- Add Settings, Alexandrite, Start, state-dependent Pause/Resume and Stop shortcuts while retaining every body control. Share the existing run admission and compound handlers, including Start's enable step and paused Stop's configuration semantics, with live checks and translated state/blocker feedback.
- Reserve the current title and native button width before window motion, and clip custom title painting before the real controls. Debug/x64 compilation passes; native rendering and game acceptance remain separate.

## Unreleased - ADS final-coffer handoff

- Keep ADS running when a handed-off treasure duty completes and select its transient sweep-without-exit option through the existing operator API. Require an acknowledged current-duty sweep result before automatic LootGoblin or ADS exits, preserve completion/party timing and all four exit settings, and hold visibly on cancellation or unavailable results. Remove the ownership-loss Stop/Leave bypass and clear handoff/exit state for the next run.

## Unreleased - GitHub Actions dependency alignment

- Pin the existing AethertekUI Actions checkout to published revision `6c193cf06ac67f954c549cafc2033ac0efdd630a`, which includes the Hindi text host and renderer. This fixes missing-text-API compilation after a consumer is published before its library; local workflow validation and hosted build results are separate.

## Unreleased - Hindi integration

- Add the complete 1,365-entry Hindi catalog through the existing embedded resource route and append the Hindi language choice. Route UI measurement, painting, tooltips and retained editing through the shared Windows shaping host, retaining original controls, IDs, font roles, configuration and automation. Validate shaped glyphs before native atlas checks.
- Debug x64 compilation passes with seven existing warnings and zero errors. The focused native checker passes 5,739 checks against exact current product/core bytes, covering compiled catalogs, six original font roles, complete Hindi caption ink, original IDs/actions, retained Unicode editing and opaque status values at both densities and 100%/150% scale. Game/GPU/IME acceptance remains separate.

## Unreleased - Window appearance and transparency

- Add the Window appearance settings section with retained colour, compact and language controls, independent main-window visibility preferences, and a main transparency switch. Save opacity/fade preferences through the existing configuration: 100% normal, automatic 50% after ten unfocused seconds by default; clamp opacity to 10 to 100% and delay to nonnegative values. Apply opacity once after native End and motion restoration for each window tree, including chrome, owned content and images. Build/configuration checks and game acceptance remain separate.


## 2026-10-05 - Rounded window chrome and native minimize (source adoption)

- Adopt rounded chrome and animated native minimize/restore through the native lifecycle for Main, Config, AlexandriteMap and font status. Preserve control identities, layout, saved geometry, actions and existing NoCollapse behavior.
- Compilation, native interaction and game acceptance for this source adoption remain pending verification.

## 2026-10-05 - Formatted-number font coverage

- Include the selected UI culture's number-group separator in the existing font requirements, including French narrow nonbreaking spaces in market prices. Preserve raw service values and the original font roles, sources and merge order.

## 2026-10-03 - AethertekUI adoption

- Implement the approved full and compact presentation for the main window, with grouped panels, a map queue table and a live Bot State/Party/Food summary. Settings and Alexandrite share the appearance and density choices.
- Add fourteen embedded UI languages, managed font coverage, and relative whole-theme colour selection through the header and Settings → Interface. Save selections through the existing plugin configuration and preserve semantic status colours and native control identities.
- Append Vietnamese, Brazilian Portuguese, Indonesian, Polish and Turkish to the existing language choices. Each catalog covers the same 1,357 keys, including help, controls, status and diagnostic messages, while preserving the original nine choices, raw service arguments and format placeholders.
- Search Settings using translated labels and existing English aliases, including appearance controls and conditional settings. Preserve the requirement that every search word match.
- Translate authored party and price-tooltip status arguments, format typed UI numbers with the selected locale, and preserve empty or numbered service-message arguments without altering raw names, IDs, commands or logs.
- Document the sibling AethertekUI build prerequisite and compilation-only verification route. Game font and screenshot acceptance remain pending.
- Show the current assembly version in the main title while retaining its native window identity. Keep translated controls and action captions on one line, reflow complete controls, and preserve readable rounded-up editors and previews. Numeric inputs retain the original zero-step defaults and reserve button space only for explicitly enabled steps.
- Measure queue headers, map names and editors in the active fonts; retain wider saved columns and horizontal access in narrow main, Settings and Alexandrite windows. Keep the existing actions and settings save paths.
- Use shared Pulse/Group/Utensils/Crystal/Terminal meshes for the live summary, party, Alexandrite and command affordances, with a filled support heart. Compact summaries keep their labels and values together when space allows.
- Align Current Run and Alexandrite values in measured translated columns, show empty map/location selections, and keep the Alexandrite crystal in its native title instead of repeating the heading. Match full-width open section and Alexandrite footer accent rules, with smaller compact section titles; retain extra live controls and diagnostic information.
- Fold optional dependency details into an Integrations disclosure while keeping required availability and dependency refresh directly accessible. Align required status values and use semantic dots with readable available text.
- Keep navigation status and condition indicators in the existing Navigation disclosure, avoid repeating an identical state detail, and wrap help/status text and guidance bullets against the visible pane even when wider controls require horizontal scrolling.
- Use the shared Target crosshair for Current Run, preserving the Location pin for location affordances, and retain the approved regular/compact detail-row spacing in its measured panel.
- Match the latest regular and compact references' darker backgrounds, panels, table headings, editors and secondary actions; keep relative accent recolouring and semantic status colours.
- Budget native summary-cell padding before distributing widths, avoiding an unnecessary horizontal scrollbar. Keep queue padding within the approved 44/36-pixel row cadence so its final row remains visible; retain the existing table, saved widths and controls.
- Keep secondary guidance readable using the theme's secondary foreground, retain outlined native controls, and size the shared compact checkbox consistently in the main header and Settings.
- Hide native English queue-heading ink while drawing translated captions, avoiding visible remnants below CJK labels while retaining native header identities and behavior.
- Match authored runtime messages using their ordered literal text instead of per-frame regular expressions. Preserve template priority, raw/empty arguments, repeated placeholders and final-newline handling while avoiding regex timeout failures during UI drawing.


## 2026-10-02 - Build and release repair

- Pin GitHub builds to SDK 10.0.201 and pass the downloaded Dalamud library path. Restore and build plugin projects with matching configuration, platform and runtime; stop on restore failure.
- Keep build tokens read-only and release writes in a separate job. Use packaged manifest versions for untagged releases.
- Local launchers build the plugin directly in the pinned environment and return its exit status.

All notable changes to LootGoblin will be documented in this file.

## [Unreleased] - 2026-07-25

### Added
- **BMR obstacle maps** - Added the saved **Obstacle maps on** switch in Advanced, defaulting to off. Every accepted Start and the end of every configured landing, duty-entry, or finish command batch send the selected state to BossMod Reborn, including character overrides and empty batches. VBM is unaffected; Stop does not restore the setting.
- **Settings search and setup guidance** - Search above the nine settings tabs highlights matching tabs by name, setting or alias, including hidden options. Every search word must match, ignoring case; Clear or closing settings resets the search. Brief tab guidance explains prerequisites, factory defaults and AutoRetainer discard timing without changing automation or defaults.
- **Session Emptor price hints** - Emptor v5+ now supplies one load/login batch of NQ minimum-listing hints for all known marketable maps at the current world, data-center, region, or reachable-regions-plus-Materia scope selected by market travel settings. Ceiling tooltips show price, world/location, age, scope, and session/staleness guidance; a separate **Use** action copies a positive hint without enabling the cart. A global manual refresh has a visible five-minute countdown, one bounded pending follow-up, and no automatic refresh on travel-setting changes.
- **Opt-in Emptor map purchasing** - Marketable map rows expose a default-off cart and per-map gil cap. After inventory, saddlebag, retainer, and gathering sources are exhausted, LootGoblin submits quantity-one Emptor orders, verifies every map in normal inventory, and can prepare up to three maps per trip, capped by remaining configured runs. One trip can therefore spend the configured per-map cap up to three times.
- **Emptor city and install controls** - The Marketboard tab keeps blank/Ul'dah requests compatible with Emptor v1-v3, offers every Emptor v4 city, blocks selected-city requests clearly on older APIs, and shows a large red missing-Emptor warning with copy-repository, `/xlsettings`, and `/xlplugins` buttons.
- **Marketboard travel and party restoration** - The Marketboard settings tab adds sticky-success or rotating world order, optional same-DC/local-region/OCE scopes, supported Lifestream world travel, strict leader/roster checks before disbanding, return-to-start verification, immediate/30-second party re-invites with configurable timeout continuation, and explanatory hover help for every setting, including disabled controls. Batched purchases finish before return and party restoration; only then may a deciphered batch map begin travel.
- **Configured-map gather IPC selection** - `MapGatherStartRequest.UseConfiguredMap` is a backward-compatible, default-false option. When true, LootGoblin selects the first active configured map that is still enabled, known, and gatherable, and rejects terminally when no such map remains. Requests that leave it false retain existing ItemId/MapName resolution, and both paths reuse the unchanged inventory-present run, gather-then-run, terminal status, and cancellation lifecycle.
- **Moogle Treasure Trove reminder** - On each character load, Loot Goblin now checks Eventy's public event schedule and shows one normal toast when a Moogle Treasure Trove event is active. The check uses a bounded timeout, six-hour memory cache, cancellation on unload, and silent failure behavior.
- **RSR hostile targeting** - Added a persisted Integrations setting for FrenRider's five hostile-target modes that applies through RSR IPC before `/rotation auto` or `/rotation manual` command triggers.

### Fixed
- Send `/bmrai forbidactions off` immediately before enabling BMR AI through configured triggers and combat restoration so it can move into attack range, preserving availability checks and dodge clearance.
- Apply DDUCK's 1.5-yalm dodge clearance before BMR activation through configured triggers, combat automation, and restoration.
- **Live coffer recovery target** - Existing one-shot coffer recovery now approaches 5y above the detected chest before resuming descent, landing, and interaction; JSON recovery remains available without a live coffer position, and portal recovery is unchanged.
- Accepted Start restores the approved current-job RSR healing settings once after acceptance checks, replacing customized thresholds. IPC failures are logged without blocking Start.
- **Automatic map allowance checks** - `/timers` now opens automatically only when the current character has an unlocked selected gathering job; disabled gathering no longer opens it.
- **Higher/Lower equal-card rerolls** - Solve Expected Value now waits for successful interaction and an observed resolution before retrying an equal card, and advances its estimated round only when the completed transition returns a different card.
- **Coffer recovery landing** - Non-underwater coffer approaches now bypass early ground/dismount shortcuts while airborne or mounted recovery is active, preserving the flight handoff at the configured range capped at 3y and less than 0.5y vertical difference.
- **Completed-duty exit** - Loot Goblin now stops dungeon progression on completion and uses the configured local-delay, party-departure, ADS-delay, or manual exit mode so the map owner can leave reliably.
- **BossMod outdoor suppression** - Outdoor BMR/VBM suppression now requires visible BossMod danger signals (BMR active module or VBM forbidden zones), shows the detected state in the main UI, and restores AI once the outdoor flow ends on foot.
- **Slope chest/portal approach** - Nearby overworld coffers and portals now get a bounded on-foot vnav approach on slopes before mounted recovery, and portal close nudge uses captured XYZ ground vnav instead of lockon+automove.
- **Close coffer recovery** - OpeningChest now walks to flat, nearby targetable overworld coffers before escalating to mounted flight recovery, avoiding mount attempts for live coffers within 10y and 0.3y vertical delta.
- **Existing deciphered-map flow** - When no maps remain in inventory but a treasure-map flag is already set, LootGoblin now proceeds from the existing flag instead of failing immediately
- **Saddlebag retrieval logout risk** - Replaced direct backend saddlebag `MoveItemSlot` use during map selection with a paced `/saddlebag` UI flow. X: log evidence showed logout immediately after direct move (`13:56:00.911 [Saddlebag] ... MoveItemSlot` then `13:56:01.090 Logout Type 2 Code 90002`).
- **Retainer map lookup parsing** - `XA.Database.SearchItems` now parses newline pipe rows (`Character|World|ContainerName|ItemName|ItemId|Quantity|IsHq`) instead of JSON, filters to current character/world retainer containers, and fails visibly when target retainer selection cannot be confirmed.

### Changed
- Build only the plugin project in GitHub Actions so test and regression projects do not block production artifacts.

- **Cleaner Emptor map controls** - The map queue now hides unavailable Emptor controls behind a red-X cart shortcut to Marketboard settings, where manual price refresh now lives.
- **Limsa marketboard default and dynamic cities** - Configuration schema v11 migrates new and existing blank/Ul'dah defaults to Limsa while preserving nonblank choices. Emptor v4+ city choices now come from `Emptor.GetCities`, with Ul'dah normalized back to the blank compatibility key and the existing built-in list retained only when city IPC is unavailable or invalid.
- **In-memory price handling** - Emptor price responses, including malformed replies, pending/no-data items, per-item errors, and missing/old v5 IPC, remain unavailable hints only. Loot Goblin does not persist prices, write ceilings automatically, call price IPC from ImGui drawing, or alter purchase/travel execution.
- **Immediate market stop ownership** - Stop, reset, and unload cancel only LootGoblin's recorded Emptor order once, abort only Lifestream travel that LootGoblin successfully started, clear market-search and batch runtime state (including pending batch decipher callbacks), and warn when manual world return or party restoration may still be required.
- **Dungeon object handling cadence** - Dungeon interaction retries now run on a 1-second cadence to match the faster proven chest/portal handling rhythm
- **Dungeon object scan overhead** - `FindDungeonObjects()` no longer target-swaps every candidate just to validate ordinary dungeon loot/progression objects, reducing per-scan overhead while preserving the dedicated ghost-object checks where they still matter
- **UI warning surface** - The main window now shows a red warning when LootGoblin is continuing from an already-set map flag without maps left in inventory
- **Saddlebag map move safety** - Saddlebag retrieval and market-batch storage open `InventoryBuddy`, wait for the addon to become visible and stable, rescan loaded containers, revalidate source/destination slots and counts, issue one move, require exact post-move slot/count confirmation, then close the UI. Two-run batches prefer saddlebag + inventory; three-run batches add a deciphered key item. Disabled saddlebag retrieval uses key item + inventory, and any later purchase/move/decipher failure warns and continues with secured stock.

### Validation
- Built `Debug x64` successfully from `z:\LootGoblin\LootGoblin.sln`
- Build result: `0 errors`
- Build produced `z:\LootGoblin\LootGoblin\bin\x64\Debug\LootGoblin.dll`
- Existing warnings remain in the project and were not introduced by this pass
- Runtime test steps for user: keep no enabled maps in inventory, place one enabled map only in saddlebag, start LootGoblin, confirm debug order `/saddlebag` -> `InventoryBuddy visible` -> `Move issued` -> `Count confirmed` -> normal decipher/open-map flow, with no logout `90002`.
- Retainer test steps for user: place an enabled map in XADB retainer rows, run `/lg fetchretainer`, confirm target map/retainer match or explicit parse/filter/selection error, with no blind retainer callback spam.

## [0.0.1.70] - 2026-03-05

### Fixed
- **Ignored coffers after combat** - All attempted/ignored coffers are now reset when combat starts, allowing re-interaction after combat ends (objects become targetable again post-combat)
- **Dungeon navigation** - Replaced blind forward movement with proper vnavmesh pathfinding to known dungeon start and door transition points

### Added
- **DungeonLocationData model** - New data file with known xyz locations for dungeon starts and door transitions
  - Territory 712: The Lost Canals of Uznair (6 rooms, left/right doors)
  - Territory 725: The Hidden Canals of Uznair (6 rooms, left/centre/right doors)
- **IsCharacterReady() helper** - Checks not in cutscene, not casting, not loading before dungeon navigation
- **Dungeon start navigation** - On first entry to a known dungeon, navigates to the start position via vnavmesh
- **Door transition navigation** - After door interaction triggers a floor change, navigates to the nearest known door transition point if within 10y
- Falls back to forward movement for dungeons without known location data

### Changed
- `attemptedCoffers` cleared on every combat transition (InDungeon, DungeonLooting, DungeonProgressing → DungeonCombat)
- Navigation flags reset on combat start to prevent stale navigation state
- Dungeon entry now resets all navigation tracking (dungeonStartChecked, attemptedCoffers, navigation flags)

## [0.0.1.69] - 2026-03-04

### Fixed
- **Portal ghost objects** - Applied `IsObjectTargetable()` check to `FindNearestPortal()` to filter out ghost portal objects that exist in ObjectTable but cannot be targeted
- **Multiple coffer handling** - DungeonLooting now navigates to and verifies each coffer individually before moving to progression objects
- Coffers are tracked in `attemptedCoffers` HashSet to prevent re-attempting the same coffer
- Each coffer gets 30-second navigation timeout before being marked as attempted

### Added
- Coffer navigation tracking with `cofferNavigationStart` timer
- 30-second timeout per coffer to prevent getting stuck
- 3-second minimum interaction time before marking coffer as attempted
- Extensive logging for coffer navigation, interaction attempts, and timeout handling

### Changed
- DungeonLooting now uses vnavmesh for all coffer navigation to ensure reliable pathfinding
- Coffers are attempted one at a time with full navigation and interaction before moving to next
- `attemptedCoffers` set is cleared when transitioning back to InDungeon (new floor)
- Portal detection now includes targetability verification to prevent ghost object issues

## [0.0.1.68] - 2026-03-04

### Fixed
- **Deciphering map while in dungeon** - Added BoundByDuty check in TickCompleted to prevent auto-starting next map while still inside dungeon instance
- **Ghost objects in ObjectTable** - Added targetability verification to filter out objects that exist in ObjectTable but cannot be targeted
- Objects that fail targetability check are now logged and excluded from interaction attempts

### Added
- **Extensive debug logging** - Added comprehensive logging throughout map run states for better visibility:
  - Territory change detection and map refresh
  - Object scanning results (loot and progression objects)
  - Targetability verification for each object
  - State transition reasons and object counts
  - Distance and EntityId for all detected objects
- `IsObjectTargetable()` helper method to verify objects can actually be targeted before attempting interaction

### Changed
- `FindDungeonObjects()` now filters results through targetability check to eliminate ghost objects
- All dungeon state transitions now include detailed logging of object counts and reasons
- InDungeon state logs territory info, BoundByDuty status, and scan results

## [0.0.1.67] - 2026-03-04

### Fixed
- **Map inventory refresh on territory change** - Bot now automatically refreshes map inventory when territory ID changes, preventing inventory index issues when gaining/losing maps between runs
- **Premature run completion** - Added 5-second grace period when chest disappears before declaring run complete, prevents FATE interference from causing false "run complete" state
- Chest disappearance now waits 5 seconds before checking for portal, ensuring brief empty object lists don't end the run prematurely

### Changed
- Territory change detection now triggers automatic map refresh via `InventoryService.ScanForMaps()`
- `TickOpeningChest` now tracks chest disappearance time and waits 5 seconds before transitioning to portal search

## [0.0.1.66] - 2026-03-04

### Fixed
- **Combat-ended looting** - After combat ends in dungeon, bot now checks for loot and transitions to DungeonLooting if chests/coffers/sacks exist
- **Sluice Gate detection** - Added partial matching for door names (door, gate, sphere) to detect "Sluice Gate" and other door variations
- **Door priority logic** - Doors are now only targeted if no loot exists within 50y (prevents targeting doors when loot is in other rooms)
- **Object detection robustness** - Improved partial matching for dungeon objects instead of exact string matching

### Changed
- `FindDungeonObjects()` now uses two-pass approach: first checks for loot within 50y, then filters doors based on loot presence
- Door detection uses partial matching: "door", "gate", "sphere" substrings
- Loot detection expanded with better partial matching

## [0.0.1.65] - 2026-03-04

### Fixed
- **Portal state toggling** - Fixed rapid toggling between "found portal" and "in dungeon" states that caused character to run in place
- Added 3-second grace period in `TickInDungeon` before checking for portal to prevent immediate state flip
- `TickCompleted` now only transitions to `InDungeon` when portal has disappeared from ObjectTable OR loading screen is active
- Portal interaction logic now has proper time to target, move to, and interact with portal before state change

## [0.0.1.64] - 2026-03-04

### Added
- **Territory change detection** - Tracks territory changes to detect floor transitions in dungeons
- **Arcane Sphere handling** - After territory change, if Arcane Sphere exists, target and move to it
- **Forward movement** - After territory change with no Arcane Sphere, move forward for 10 seconds to trigger area shift
- **Distance-based navigation** - All dungeon interactions now use <10y lockon+automove, >10y vnavmesh
- **Priority system** - Arcane Sphere prioritized first, then loot (chests/coffers/sacks), then progression (doors)

### Fixed
- **Dungeon looting** - Now properly uses lockon+automove for close targets (<10y) and vnavmesh for far targets (>10y)
- **Dungeon progression** - Now properly uses lockon+automove for close doors (<10y) and vnavmesh for far doors (>10y)
- Bot now actually moves to targets instead of just targeting them
- Proper stop movement logic for both lockon+automove and vnavmesh based on distance

### Changed
- `FindDungeonObjects()` now prioritizes Arcane Sphere first in sort order
- Arcane Sphere counts as loot priority (handled in DungeonLooting state)
- Floor counter increments on territory change instead of loading screen

## [0.0.1.63] - 2026-03-04

### Fixed
- **Dungeon detection** - Bot now checks ObjectTable for "Teleportation Portal" to determine if still outside vs actually inside dungeon
- If portal exists in ObjectTable, bot correctly stays in Completed state searching for portal instead of incorrectly transitioning to InDungeon state
- Prevents false "inside dungeon" state when still outside waiting for portal interaction

## [0.0.1.62] - 2026-03-04

### Changed
- **Reverted navigation approach** - All chest, portal, and dungeon object interactions now use `lockon + automove` instead of vnavmesh
- Short-range movement (chests, portals, dungeon loot/progression) uses simple lockon+automove for better reliability
- Interaction timing reduced to 1 second intervals for all objects (chest, portal, dungeon loot, dungeon progression)

### Added
- **Underwater descent** - Implemented Ctrl+Space keyboard hold/release pattern for underwater dismounting
- Descent triggers after 60 seconds of failed dismount attempts (underwater detection)
- `/gaction jump` for underwater portal Y-axis range (already present, documented)

### Fixed
- Chest interaction now properly approaches and interacts using lockon+automove
- Portal interaction uses lockon+automove for reliable short-range approach
- Dungeon looting uses lockon+automove instead of failing to path
- Dungeon progression uses lockon+automove for door/sphere interaction

## [0.0.1.61] - 2026-03-04

### Fixed
- **Portal interaction** - Bot now waits for `BoundByDuty` flag before transitioning to `InDungeon` state
- Portal interaction no longer transitions prematurely while loot is being distributed
- Removed card game skip spam when waiting for portal outside dungeon
- **Dungeon looting** - Fixed chest interaction to always set target and start navigation before interacting
- Dungeon chests now properly path to target instead of just clicking without moving

## [0.0.1.60] - 2026-03-04

### Changed
- **Error handling** - Bot now counts errors but never stops operations
- Removed 3-error limit that caused full bot shutdown
- `HandleError()` always retries from `SelectingMap` instead of transitioning to `Error` state
- `BotState.Error` now only used for lost connection (legitimate stop reason)
- Error count displayed as informational only in UI (changed "Retries" to "Errors")
- Removed obsolete `MaxRetries` and `StopOnError` config settings

### Fixed
- Bot no longer stops after encountering errors - continues running and retrying indefinitely
- More resilient operation in face of transient failures

## [0.0.1.59] - 2026-03-04

### Fixed
- **Navigation bug** - Replaced ineffective `/lockon` + `/automove` commands with proper vnavmesh pathfinding
- Bot now correctly navigates to chests, dungeon loot, and progression objects using `NavigationService.MoveToPosition()`
- All movement now uses vnavmesh for reliable pathfinding instead of simple automove toggle

## [0.0.1.58] - 2026-03-04

### Added - Phase 8: Dungeon Handling
- **Dungeon state machine** - New states: InDungeon, DungeonCombat, DungeonLooting, DungeonProgressing
- **Dungeon entry** - Detects BoundByDuty flag, initializes floor tracking
- **Combat handling** - Waits for combat to end without interfering with BMR targeting
- **Loot scanning** - Finds and interacts with coffers, chests, sacks (case-insensitive name matching)
- **Progression** - Finds and interacts with doors/spheres/progression EventObj objects
- **Door stuck detection** - If stuck at a door for 60s, tries the next closest door
- **Ejection detection** - Detects when BoundByDuty drops (wipe or wrong door) → returns to map loop
- **Floor tracking** - Increments floor counter on loading screens between rooms
- **Object logging** - Periodic datamining log of all dungeon objects for research
- **Card game stub** - TrySkipCardGame placeholder for future addon detection ("Open Chest")
- **BMR AI cleanup** - Disables /bmrai on dungeon exit or bot stop
- **Loading screen handling** - Waits for BetweenAreas flags during room transitions

## [0.0.1.57] - 2026-03-04

### Fixed - Target cleared during combat to prevent lockon issues
- **Fixed combat interference** - Bot now clears target during combat so player can fight freely
- **Root cause** - Bot was staying locked onto chest during combat, preventing free movement
- **Solution** - Added target clear check during combat: if target is chest, set to null

## [0.0.1.56] - 2026-03-04

### Fixed - Portal detection not working after combat
- **Fixed portal check** - Now checks for portal EVERY tick, not just before combat check
- **Root cause** - Portal check was before combat check, so during combat the method returned early and never rechecked for portal after combat ended
- **Solution** - Moved portal check to top of loop (after ClickYes) so it runs every tick regardless of combat state

## [0.0.1.55] - 2026-03-04

### Fixed - Dig command not executing after dismount
- **Fixed dig logic** - Now checks if dismounted BEFORE checking nav state, ensuring `/gaction dig` executes immediately after dismount
- **Root cause** - After underwater dismount, vnavmesh was still in "Flying" state, so the dig block was never reached
- **Solution** - Prioritize dismount check over nav state check, proceed with dig as soon as `!IsMounted()` and `dismountAttemptStart != MinValue`

## [0.0.1.54] - 2026-03-04

### Fixed - Combat detection and portal logging
- **Re-added combat gate** - Bot now waits during combat instead of spamming interaction attempts
- **Portal detection logging** - Added debug logs to track portal distance and detection
- **Combat state handling** - Returns early from TickOpeningChest when in combat, resumes after

### Note
Stackable maps (Seemingly, Ostensibly, Potentially, Conceivably Special) don't list tier in description but are equivalent to their expansion's party tier maps. Already correctly configured in TreasureMapData.

## [0.0.1.53] - 2026-03-04

### Fixed - Chest interaction loop and YesAlready pause
- **Removed combat-gated interaction** - Chest interaction now happens every 2s regardless of combat state (was blocking 2nd interaction)
- **YesAlready pause logging** - Added debug logs to track YesAlready pause/unpause state
- **Interaction throttle** - Increased from 1s to 2s to reduce spam
- **Combat handling** - Game handles interaction blocking during combat, bot just keeps trying

### Note
User's v0.0.1.52 edits added YesAlreadyIPC, underwater descent (Ctrl+Space), lockon+automove, and improved dismount logic. These are preserved in this version.

## [0.0.1.51] - 2026-03-04

### Changed - Simplified chest interaction to loop until portal appears
- **Removed combat state tracking** - No more InCombat state, chestInteractionCount, combatEndTime tracking
- **Simple loop solution** - TickOpeningChest now loops: check for portal → if no portal, navigate to chest → interact → repeat
- **Portal detection first** - Every tick checks if portal is targetable before trying chest interaction
- **No combat transitions** - Bot stays in OpeningChest state until portal appears, then transitions to Completed
- **Cleaner code** - Removed 100+ lines of complex combat/interaction tracking logic
- **YesAlready confirmation** - Confirmed we do NOT touch YesAlready state anywhere in codebase

## [0.0.1.50] - 2026-03-04

### Fixed - 2nd chest interaction after combat
- **InCombat→OpeningChest transition** - After 6s combat cooldown, now transitions back to OpeningChest state instead of trying one-shot interaction
- **chestInteractionCount tracking** - Tracks 1st (pre-combat) and 2nd (post-combat) chest interactions
- **Navigation to 2nd chest** - Bot now navigates to chest after combat instead of standing in place
- **Portal search timing** - After 2nd chest interaction + 3s wait, transitions to portal search
- **Counter resets** - chestInteractionCount resets in Start() and ResetAll()

## [0.0.1.49] - 2026-03-04

### Fixed - Yes/No dialog handling and timeouts
- **Generic ClickYesIfVisible()** - New method using FrenRider's AddonMaster.SelectYesno pattern, handles ALL Yes/No dialogs
- **Chest "Open the treasure coffer?" dialog** - Now auto-clicks Yes after chest interaction
- **Portal "Journey through the portal?" dialog** - Now auto-clicks Yes during portal search
- **Map decipher confirmation safety net** - TickOpeningMap also polls ClickYesIfVisible() in case async callback fails
- **OpeningMap timeout** - Increased from 15s to 30s (callback chain needs time)
- **OpeningChest timeout** - Increased from 60s to 120s (dialog + combat needs time)
- **YesAlready** - Confirmed NOT in our codebase; separate Dalamud plugin on user's system

## [0.0.1.48] - 2026-03-04

### Fixed - Multiple issues from testing feedback
- **Fixed re-pathfinding** - Was re-navigating every 30s unnecessarily; now only re-pathfinds if stuck (10+ seconds without moving 5+ yalms)
- **Send /bmrai on** - Now sent after landing, after dismount, and after chest targeting to enable combat AI
- **Portal interaction** - Now retries every 2s for 10s using FrenRider-style targeting, with /target fallback
- **Fixed FindNearestPortal** - Was using complex ObjectKind filter; now uses simple exact name match like chest
- **Reset retries on Stop** - RetryCount resets to 0 when Stop is clicked or bot completes
- **Added RESET button** - Next to Settings and Krangle; resets all plugin states (not saved configs)

## [0.0.1.47] - 2026-03-04

### Fixed - Chest detection using FrenRider pattern
- **Replaced complex ObjectTable scan** - Was filtering by ObjectKind + partial name matches
- **Now uses FrenRider-style** - Simple exact name match: `ObjectTable.FirstOrDefault(obj => obj.Name.ToString() == "Treasure Coffer")`
- **Added fallback targeting** - If ObjectTable fails, tries `/target "Treasure Coffer"` every 10s
- **Simplified chest detection** - Much more reliable, matches proven FrenRider targeting method

## [0.0.1.46] - 2026-03-04

### Fixed - Combat detection was blocking chest search
- **Fixed combat detection order** - Was checking combat at TOP of TickOpeningChest, preventing chest search entirely
- **Now searches chest first** - Only checks for combat if no chest found OR after chest interaction
- **Added debug logs** - Shows when combat detected without chest vs after chest interaction

## [0.0.1.45] - 2026-03-04

### Fixed - 4 critical bugs found via FrenRider code review
- **Fixed mount command** - Was `/gaction "mount"` (invalid), now `/mount "mount"` matching FrenRider pattern
- **Fixed landing state transition** - Async landing paths went to InCombat, skipping chest entirely
- **Fixed chest interaction** - `stateActionIssued` was reused for nav AND interact; added `chestInteracted` flag
- **Fixed combat end timer** - Was using state entry time (broken); now tracks actual combat end time
- **Reduced log spam** - Chest search logs every 5s instead of every tick

## [0.0.1.44] - 2026-03-04

### Fixed - Mount selection and chest interaction debugging
- **Fixed mount selection** - Now uses selected mount instead of hardcoded "Mount Roulette"
- **Increased chest timeout** - From 15s to 60s to prevent premature completion
- **Added extensive debug logging** - Chest detection, interaction attempts, state transitions
- **Detailed interaction logging** - Shows TargetSystem calls and object addresses
- **Timeout debugging** - Logs when states timeout with elapsed time

## [0.0.1.43] - 2026-03-04

### Fixed - Simplified chest interaction flow
- **Simple chest targeting** - Just find chest and interact, nothing complex
- **First interaction** - Triggers combat (no async delays, no state transitions)
- **Second interaction** - After combat ends, interact with chest again
- **Clear flow** - Chest → Combat → Chest → Portal/Complete
- **No remounting** - Bot stays focused on chest interaction

## [0.0.1.42] - 2026-03-04

### Fixed - Chest interaction and combat flow
- **Fixed chest targeting** - Now properly finds and interacts with "Treasure Coffer"
- **Correct flow sequence** - Land → /gaction dig → find chest → interact → combat → post-combat check
- **No more remounting** - Bot stays dismounted during chest interaction
- **Combat detection** - Properly waits for combat to start after chest interaction
- **Post-combat handling** - Rechecks chest for portal after combat ends

## [0.0.1.41] - 2026-03-04

### Added - Mount selector and navigation fixes
- **Mount selector UI** - Searchable dropdown with all game mounts
- **Mount configuration** - Save selected mount in settings
- **Fixed re-pathfinding** - Only re-nav if >5y from target after 10s
- **Navigation stability** - Prevents infinite re-pathfinding loops
- **Mount data loading** - Loads mount names from game data like FrenRider

## [0.0.1.40] - 2026-03-04

### Added - MountService and improved landing
- **MountService** - New service for mount management (like FrenRider)
- **Proper landing** - Uses MountService.ForceLand() instead of manual toggling
- **Mount cooldowns** - Prevents rapid mount/dismount spam
- **Mount state tracking** - Better detection of mounted/flying states
- **Fixed remount issue** - Should no longer remount after landing

## [0.0.1.39] - 2026-03-04

### Fixed - Proper landing with /mount command
- **Removed /vnav land** - Not a real command
- **Mount toggle** - Uses /mount once per second to trigger landing
- **Rate limited** - Maximum 1 attempt per second, 5 attempts total
- **Async landing** - Proper async/await pattern for landing attempts

## [0.0.1.38] - 2026-03-04

### Fixed - Landing at treasure location
- **X,Z proximity check** - Lands when within 5 yalms of target coordinates
- **Force landing** - Uses /vnav land command when close enough
- **Landing sequence** - Land → wait 2s → dismount → /gaction dig
- **Fixes flying too high** - No more infinite climbing at location

## [0.0.1.37] - 2026-03-04

### Fixed - Proper portal interaction
- **Teleportation Portal** - Now looks for correct portal name
- **Portal interaction** - Interacts with portal first to get popup
- **Journey confirmation** - Clicks yes to "Journey through the portal?"
- **Two-step process** - Interact → wait for popup → confirm

## [0.0.1.36] - 2026-03-04

### Fixed - Correct map content flow order
- **Fixed flow** - Dismount → /gaction dig → combat → /bmrai on → wait → check chest → portal detection
- **Combat handling** - Enables BMR AI when combat starts
- **Post-combat wait** - Waits 6 seconds after combat ends
- **Portal detection** - Checks for portal after chest interaction
- **Dungeon state** - Waits in dungeon until territory changes
- **Proper sequencing** - Now follows correct treasure map flow

## [0.0.1.35] - 2026-03-04

### Added - Full map content automation
- **/gaction dig** - Triggers map content when at flag location
- **Auto dismount** - Dismounts when arriving at treasure location
- **Re-navigation** - Re-navigates every 30s if stuck during flight
- **8-second wait** - Waits 8s before chest interaction (if not in combat)
- **Double-yes confirmation** - Sends two /click yes commands for chest loot
- **Chest interaction** - Finds and interacts with treasure coffer

## [0.0.1.34] - 2026-03-04

### Fixed - Use inventory order (no sorting) for correct index
- **Removed sorting** - Don't sort maps in StateManager selection
- **Inventory order** - Use natural inventory scan order for menu index
- **Correct index** - Now matches what user sees in /lg window
- **Simple solution** - No complex sorting, just use inventory order

## [0.0.1.33] - 2026-03-03

### Fixed - Add 1 for 1-based indexing in callback
- **1-based indexing** - Callback parameter uses 1-based, not 0-based
- **Correct offset** - Send `mapIndex + 1` to select the right map
- **Verified working** - Tested and confirmed correct map selection

## [0.0.1.32] - 2026-03-03

### Fixed - Sort maps by item ID to match game menu order
- **Item ID sorting** - Menu sorts maps by item ID ascending, not inventory order
- **Correct index** - Find target map position in sorted list
- **Log all maps** - Show sorted map IDs for debugging
- **Fixes wrong selection** - Previous versions used wrong sort order

## [0.0.1.31] - 2026-03-03

### Fixed - Simplified to always select index 0 (first map in sorted menu)
- **Skip menu reading** - AddonMaster entries not populating in time
- **Always index 0** - Game sorts maps, target is always first (checked)
- **Simpler approach** - Just fire callback with index 0 directly
- **Removes FindMapIndexInMenu** - Complex menu parsing not needed

## [0.0.1.30] - 2026-03-03

### Fixed - Wait for addon to populate with retry loop
- **Retry loop** - Poll addon up to 10 times (50ms intervals) until entries appear
- **Entry count check** - Only proceed when EntryCount > 0
- **Better logging** - Report how long it took to get entries
- **Fixes 0 entries** - Previous version checked too early before addon populated

## [0.0.1.29] - 2026-03-03

### Fixed - Use AddonMaster to read menu entry text and match by item name
- **AddonMaster.Entries** - Read actual menu entries instead of raw AtkValues
- **Text matching** - Match menu entry text against item name from game data
- **Correct approach** - AtkValues only contain UI data (strings/icons), not item IDs
- **Item lookup** - Use DataManager to get item name for target map ID

## [0.0.1.28] - 2026-03-03

### Debug - Log all AtkValues to understand SelectIconString format
- **Full debug** - Log every AtkValue with type and value
- **Pattern detection** - Identify the actual data structure used by the addon
- **Find item IDs** - Search all values for the target map ID
- **Adaptive parsing** - Calculate menu index based on discovered pattern

## [0.0.1.27] - 2026-03-03

### Fixed - Read menu order directly from SelectIconString addon
- **Critical fix** - Menu order does NOT match inventory order
- **Read addon** - Parse SelectIconString AtkValues to find actual menu positions
- **Correct index** - Now finds the map's true position in the sorted menu
- **Item IDs** - Reads item IDs from addon values instead of guessing from inventory

## [0.0.1.26] - 2026-03-03

### Fixed - Revert to 0-based indexing for SelectIconString callback
- **Index fix** - Removed the `+ 1` offset, callback uses 0-based indexing
- **Correct selection** - Now properly selects the first map (index 0) instead of second
- **Menu order** - FindMapIndexInMenu correctly identifies map position in menu

## [0.0.1.25] - 2026-03-03

### Fixed - Use 1-based indexing for SelectIconString callback
- **Index fix** - Changed from `mapIndex` to `mapIndex + 1` for callback
- **1-based UI** - Game UI uses 1-based indexing, not 0-based
- **Correct map** - Now selects the correct map from the decipher menu
- **Better logging** - Shows both 0-based and 1-based index values

## [0.0.1.24] - 2026-03-03

### Fixed - Use raw AtkUnitBase.FireCallback with manual AtkValue construction
- **Raw callback** - Direct `AtkUnitBase.FireCallback(2, atkValues)` call
- **Manual AtkValue** - Construct AtkValue array with Bool and Int types
- **Matches /callback** - Same pattern as `/callback SelectIconString true 4`
- **Detailed logging** - Stack traces and inner exceptions for debugging
- **2 parameters** - Bool (true) and Int (mapIndex) as shown in user's callback examples

## [0.0.1.23] - 2026-03-03

### Fixed - Use direct Callback.Fire for addon interaction
- **Direct callback** - Try `Callback.Fire(&addon->AtkUnitBase, true, (uint)mapIndex)` first
- **SND pattern** - This is how Something Need Doing actually does callbacks
- **Fallback method** - AddonMaster as backup if direct callback fails
- **Better error handling** - Separate error messages for each approach
- **Proper casting** - Convert mapIndex to uint for Callback.Fire

## [0.0.1.22] - 2026-03-03

### Fixed - Stop button now fully disables bot and null check for callbacks
- **Stop button fix** - Now acts like `/lg off`, sets Enabled=false and saves config
- **Null reference fix** - Added null check for AddonMaster.Entries[mapIndex]
- **Callback safety** - Verifies entry exists before calling Select()
- **Full disable** - Stop button no longer leaves bot in "enabled" state
- **Proper cleanup** - Bot fully stops and won't continue running

## [0.0.1.21] - 2026-03-03

### Fixed - Added extensive logging and slower timing for debugging
- **Map scan throttling** - Only scans inventory every 3 seconds to reduce log spam
- **Extended delays** - Increased menu wait from 300ms to 500ms for addon readiness
- **Detailed logging** - Added [CALLBACK] and [FIND] tags throughout the process
- **Step-by-step tracking** - Logs each phase of addon interaction
- **Addons found** - Logs addon addresses and visibility status
- **Entry count** - Logs how many entries are in the SelectIconString menu
- **Index tracking** - Shows which map index is being selected

## [0.0.1.20] - 2026-03-03

### Fixed - Use async/await pattern for addon interactions like SND
- **Async callbacks** - Changed to async/await pattern like Something Need Doing
- **Map selection** - Uses `await Task.Delay()` before addon interactions
- **Confirmation** - Async delay before clicking Yes button
- **Navigation stop** - Added `/vnav clearflag` to prevent old flag pathing
- **SND pattern** - Follows SND's async/await pattern, not yield()
- **Proper timing** - Waits for addons to be ready before interaction

## [0.0.1.19] - 2026-03-03

### Fixed - Install ECommons.Callback hook for addon interactions
- **Callback hook** - Added `Callback.InstallHook()` in Plugin constructor
- **Proper disposal** - Added `Callback.UninstallHook()` in Plugin.Dispose
- **Fixed pointer** - Use `&addon->AtkUnitBase` instead of cast
- **Addon interactions** - Callback.Fire now properly initialized
- **Required for callbacks** - ECommons needs hook installed for addon callbacks to work

## [0.0.1.18] - 2026-03-03

### Fixed - Use ECommons.Callback.Fire instead of /callback
- **Callback method** - Replaced `/callback` commands with `ECommons.Automation.Callback.Fire`
- **Map selection** - `Callback.Fire((AtkUnitBase*)addon, true, mapIndex)`
- **Confirmation** - `Callback.Fire((AtkUnitBase*)addon, true, 0)`
- **Proper API** - Uses ECommons internal callback system like Jaksuhn's SND
- **Added using** - `using ECommons.Automation;` for Callback access

## [0.0.1.17] - 2026-03-03

### Fixed - AddonMaster null reference with fallback
- **Map selection** - Added null checks and error handling for AddonMaster
- **Fallback method** - If AddonMaster fails, uses `/callback SelectIconString true [index]`
- **Confirmation fallback** - If AddonMaster.SelectYesno fails, uses `/callback SelectYesno true 0`
- **Robust error handling** - Won't crash if addon not ready, tries both methods
- **Updated SND repo** - Added memory: New SND is at https://github.com/Jaksuhn/SomethingNeedDoing

## [0.0.1.16] - 2026-03-03

### Fixed - Full auto map decipher with AddonMaster
- **Map selection** - Uses `AddonMaster.SelectIconString.Entries[index].Select()` 
- **Confirmation** - Uses `AddonMaster.SelectYesno.Yes()` for OK button
- **Complete automation** - Bot opens menu → selects correct map → confirms → continues
- Follows exact FrenRider pattern for addon interactions
- No more manual interaction required for map deciphering

## [0.0.1.15] - 2026-03-03

### Fixed - Add ECommons dependency for AddonMaster
- **Dependencies** - Added ECommons package for AddonMaster implementations
- **Map decipher** - Back to manual selection while investigating AddonMaster.SelectIconString API
- Previous v0.0.1.14 attempted AddonMaster but API methods need investigation
- Menu opens correctly with `/gaction decipher` using CommandHelper.SendCommand

## [0.0.1.14] - 2026-03-03

### Fixed - Version bump for testing
- Bumped version to ensure new release with auto map decipher functionality
- Previous v0.0.1.13 had same functionality but wasn't properly released

## [0.0.1.13] - 2026-03-03

### Fixed - Auto map selection and confirmation
- **Map decipher** - Now fully automated using `/callback SelectIconString true [index]`
- **Map selection** - Finds map index in menu and triggers callback automatically
- **Confirmation dialog** - Uses `/callback SelectYesno true 0` to click OK on "Decipher the [map name]?" dialog
- Complete automation: Bot opens menu → selects correct map → confirms → continues to DetectingLocation
- No more manual interaction required for map deciphering

## [0.0.1.12] - 2026-03-03

### Fixed - Map decipher menu opens
- **Map decipher** - `/gaction decipher` now properly opens the map selection menu using `CommandHelper.SendCommand`
- Follows FrenRider/HFH pattern: `UIModule.ProcessChatBoxEntry` for game commands
- Menu appears with all available treasure maps in inventory order
- TODO: Implement menu callback to auto-select correct map by index
- For now, user must manually select the map from the menu

## [0.0.1.11] - 2026-03-03

### Fixed - Critical Hotfix v5
- **Map decipher** - Use `CommandHelper.SendCommand` instead of `CommandManager.ProcessCommand`
- Follows FrenRider/HFH pattern: `UIModule.ProcessChatBoxEntry` for game commands
- v0.0.1.10 didn't actually send the command to the game client
- Now `/gaction decipher` should properly open the map selection menu

## [0.0.1.10] - 2026-03-03

### Fixed - Critical Hotfix v4
- **Duplicate Start buttons** - Removed duplicate "Enable Bot" button from Controls section, keep only "Start Bot" in Bot Control
- **Map decipher** - Switch to `/gaction decipher` command which opens the map selection menu
- Previous attempts failed:
  - v0.0.1.9: Context menu approach returned success but didn't actually decipher
  - v0.0.1.8: AgentInventoryContext.UseItem(itemId) returned success but no action
  - v0.0.1.7: /item command doesn't exist
  - v0.0.1.6: ActionManager.UseAction doesn't support treasure maps
- Current implementation opens decipher menu; TODO: Add menu callback to auto-select correct map

## [0.0.1.9] - 2026-03-03

### Fixed - Critical Hotfix v3
- **Map decipher** - Proper context menu approach: `OpenForItemSlot` + `UseItem` with container/slot parameters
- v0.0.1.8 returned success but didn't actually use the map in-game
- Now finds item in inventory, opens context menu for that slot, then triggers Use action
- This simulates the right-click → Use interaction that treasure maps require

## [0.0.1.8] - 2026-03-03

### Fixed - Critical Hotfix v2
- **Map decipher** - Replaced with `AgentInventoryContext.UseItem(itemId)` API; this is the correct way to use items from inventory in FFXIV
- Previous attempts failed:
  - v0.0.1.6: `ActionManager.UseAction` doesn't support treasure maps (always returns "not ready")
  - v0.0.1.7: `/item "Map Name"` command doesn't exist in FFXIV
- `AgentInventoryContext.UseItem` automatically searches all inventory containers and triggers the item use action

### Notes
- `AgentInventoryContext.UseItem(itemId, InventoryType.Invalid, 0)` is the proper API for using items
- Returns `long` result code (>= 0 = success)
- This is how the game internally handles right-click → Use on inventory items

## [0.0.1.7] - 2026-03-03

### Fixed - Critical Hotfix
- **Map decipher** - Replaced `GameHelpers.UseItem` with `/item "Map Name"` command; treasure maps require text command, not `ActionManager.UseAction` API
- **Map sorting** - Added missing "Special Timeworn" maps to `TreasureMapData.KnownMaps` with correct MinLevel values:
  - Seemingly Special (ID 24794, Lvl 70, SB)
  - Ostensibly Special (ID 33328, Lvl 80, ShB)
  - Potentially Special (ID 39593, Lvl 90, EW)
  - Conceivably Special (ID 39918, Lvl 90, EW)
  - Timeworn Br'aaxskin duplicate (ID 43557, Lvl 100, DT)
  - Timeworn Gargantuaskin (ID 46185, Lvl 100, DT)
- **Lowest tier first** - Now correctly sorts by `TreasureMapData.MinLevel` ascending (was defaulting unknown maps to 999)

### Notes
- v0.0.1.6 had critical bug: `UseItem` spam with "not ready" because `ActionManager` doesn't support treasure map items
- Special Timeworn maps are dungeon portal guarantee variants (e.g., Seemingly Special → Lost Canals of Uznair 100%)

## [0.0.1.6] - 2026-03-03

### Added - Phase 6: Map Selection, Location Detection, Chest Interaction
- **Map checkboxes** - Each map in inventory now has a checkbox; only checked maps run (unchecked = all)
- **Lowest tier first** - Bot processes checked maps sorted lowest MinLevel → highest (preserves best maps)
- **GameHelpers.cs** - `UseItem(itemId)` via `ActionManager.UseAction(ActionType.Item, extraParam:65535)` (FrenRider pattern); `InteractWithObject()` via `TargetSystem.InteractWithObject`
- **MapFlagReader.cs** - Reads `AgentMap.FlagMapMarkers[0]` after decipher; uses `XFloat`/`YFloat` world coords + `TerritoryId`; `FlagMarkerCount > 0` check
- **ChestDetectionService.cs** - Scans ObjectTable for `EventObj` objects named "Treasure"/"Coffer"; tracks nearest coffer and distance
- **GlobeTrotterIPC.TryGetMapLocation()** - Delegates to MapFlagReader; reads live AgentMap flag
- **StateManager - OpeningMap** - Calls `GameHelpers.UseItem()` to decipher map; waits 4s for flag to set
- **StateManager - DetectingLocation** - Polls `TryGetMapLocation()` each tick; auto-detects if already in zone (skips teleport); finds nearest aetheryte
- **StateManager - OpeningChest** - Finds nearest coffer; navigates within range; calls `InteractWithObject`; transitions to InCombat
- **ITargetManager** - Added as Dalamud `[PluginService]` in Plugin.cs
- **Config: EnabledMapTypes** (`List<uint>`), **ChestInteractionRange** (float, 5y), **AutoLootChest** (bool), **ChestOpenTimeout** (int, 10s)
- **ConfigWindow** - New "Chest Interaction" section: Auto Loot, Interaction Range slider, Timeout slider

### Fixed
- **Krangle Names / Un-Krangle button** - Removed square brackets from both states

### Notes
- Map decipher triggers a dialog in-game; bot uses `UseItem` then waits 4s for the flag to propagate
- `FlagMapMarker.XFloat` = world X, `FlagMapMarker.YFloat` = world Z (FFXIV convention)
- InDungeon remains a stub (Phase 8)

## [0.0.1.5] - 2026-03-03

### Added - Phase 5: State Machine & Bot Logic
- **StateManager** - Framework.Update-driven state machine (0.5s tick) with full workflow
- **BotState machine** - States: Idle → SelectingMap → OpeningMap → DetectingLocation → Teleporting → Mounting → WaitingForParty → Flying → OpeningChest → InCombat → InDungeon → Completed → Idle
- **Bot Control UI** - New "Bot Control" section in MainWindow with Start/Stop/Pause buttons, state + detail display, retry counter, current map and zone info
- **State logging** - Configurable per-transition debug log entries
- **Auto-start next map** - Optional: automatically run next map from inventory on completion
- **Retry logic** - Configurable max retries (0-10) on error before stopping
- **Config settings** - AutoStartNextMap, MaxRetries, StopOnError, EnableStateLogging in Bot Automation section

### Notes
- OpeningMap, DetectingLocation, OpeningChest are stubs pending Phase 6 (GlobeTrotter IPC + chest interaction)
- InDungeon is a stub pending Phase 8

## [0.0.1.4] - 2026-03-03

### Fixed
- **[Un-Krangle] button text** - Was incorrectly labelled "Unkreangle"
- **Map tier for older maps** - Now searches for "grade X" broadly, catching "classified as grade X" (pre-DT format) so all map tiers display correctly

## [0.0.1.3] - 2026-03-03

### Added
- **[Krangle Names] toggle button** - Click to toggle name obfuscation on/off for all player names

### Fixed
- **Map tier/level extraction** - Now parses from item description ("risk-reward grade X", "Level Y") instead of hardcoded lookup
- **Map tier accuracy** - Br'aaxskin now correctly shows Tier 17, Level 100 (parsed from description)
- **Party error on area change** - "Local player not found" changed to "Loading..." during zone transitions (not an error)

## [0.0.1.2] - 2026-03-03

### Added
- **Version display** - Assembly version shown automatically at top of main window
- **KrangleService** - Deterministic player name obfuscation for screenshots (from FrenRider)
- **Map tier display** - Shows actual map tier number (1-16) and item level instead of Solo/Party

### Removed
- **FrenRiderIPC** - Removed entirely (FrenRider is for other party members, not this character)
- **Navigation buttons** - Removed Fly to Flag, Mount Up, Stop Nav (will be automated by state machine)
- **Party buttons** - Removed Check Party, Wait for Mounts, Stop FrenRider (not needed as manual controls)
- **Solo/Party map tags** - Replaced with actual tier numbers

### Fixed
- **Debug log spam** - Party status only logs when member count or mount status changes
- **Player names** - Krangled in status display and party member list

## [0.0.1.1] - 2026-03-03

### Added
- **Phase 4: Party Coordination**
- **PartyService** - Detects party members, checks mount status via Character* cast (FrenRider pattern)
- **FrenRiderIPC** - Detects FrenRider plugin, stop/pause/resume commands
- **Party Coordination UI** - Shows member count, mounted/ready status, per-member details
- **Check Party button** - Manual party status refresh
- **Wait for Mounts button** - Waits for all party members to mount (with timeout)
- **Stop FrenRider button** - Sends FrenRider stop command
- **Party config settings** - Wait for Party, Require All Mounted, Allow Pillion Riders, Party Wait Timeout

### Changed
- Dependencies section now also shows FrenRider detection status
- ConfigWindow expanded with Party Coordination settings section

## [0.0.1.0] - 2026-03-03

### Added
- **Phase 3: Navigation & Teleportation**
- **NavigationService** - Core navigation coordination (teleport, mount, fly, stop)
- **CommandHelper** - Shared utility for sending slash commands to game (from FrenRider pattern)
- **VNavIPC expanded** - FlyTo, MoveTo, Stop methods via `/vnav flyto`, `/vnav moveto`, `/vnavmesh stop`
- **Fly to Flag button** - Sends `/vnav flyflag` to fly to current map flag
- **Mount Up button** - Mount Roulette via game action
- **Stop Nav button** - Stops vnavmesh navigation
- **Navigation UI section** - Shows state, mounted/flying/combat indicators, nav controls
- **Navigation settings** - Auto Teleport, Require vnavmesh, Nav Timeout slider in config
- **Map tier display** - Shows [Party] or [Solo] tag from item description (cyan/yellow)
- **FindNearestAetheryte** - Searches unlocked aetherytes by territory for cheapest teleport
- **TeleportToAetheryte** - Teleports via `/tp` command with safety checks (combat, between areas)
- **Condition checks** - IsMounted, IsFlying, IsInCombat, IsTeleporting helpers

### Changed
- Bot State in status bar now reflects actual NavigationState (color-coded)
- ConfigWindow expanded with Navigation settings section

## [0.0.0.9] - 2026-03-03

### Fixed
- **RSR detection** - Corrected InternalName from "RotationSolverReborn" to "RotationSolver" (RSR now detects properly)

## [0.0.0.8] - 2026-03-03

### Fixed
- **Map inventory scanner** - Now uses name pattern matching ("Timeworn" + "Map") instead of hardcoded ItemId list
- **Emergent map discovery** - Scanner will detect new maps added in future patches automatically
- **IPC plugin detection** - Added debug logging to diagnose InternalName mismatches
- **Lumina API compatibility** - Fixed Item sheet access (removed incorrect .Value/.HasValue usage)
- **Refresh Dependencies button** - Now properly rechecks all plugin availability

### Changed
- InventoryService now iterates through inventory containers and checks item names from game data
- All IPC checks now use case-insensitive string comparison
- Debug mode shows full list of installed plugin InternalNames for troubleshooting

## [0.0.0.6] - 2026-03-03

### Added
- **Treasure Map Inventory Scanner** - Detects all known treasure maps in player inventory
- **Map data model** - 16 known map types across ARR, HW, SB, ShB, EW, DT expansions
- **Map display** - Color-coded by tier (Solo/Party), shows expansion, dungeon indicator
- **Refresh Maps button** - Manual inventory rescan with 2-second cooldown
- **InventoryService** - Uses InventoryManager to scan for treasure maps (unsafe, pattern from ChocoboColourized)
- **MapDetectionService** - Detects when AreaMap addon is open
- **GlobeTrotterIPC** - Checks if GlobeTrotter plugin is installed and loaded
- **VNavIPC** - Checks if vnavmesh plugin is installed and loaded
- **RotationPluginIPC** - Checks RSR, BMR, VBM, Wrath availability
- **BMR marked with [Map AI]** tag - Has treasure map dungeon modules
- **Live dependency status** - Green/Red/Yellow status for all plugins
- **Refresh Dependencies button** - Manual recheck of all plugin dependencies
- **MapLocation model** - Territory, coordinates, nearest aetheryte
- **BotState enum** - Full state machine: Idle through Completed/Error
- **DrawPluginStatus helper** - Reusable status display for required vs optional plugins

### Changed
- MainWindow now has collapsible Treasure Maps, Dependencies, Commands sections
- Dependencies section shows real plugin availability instead of placeholders

## [0.0.0.4] - 2026-03-03

### Added
- **Enable/Disable toggle** - Bot can be enabled/disabled via UI button or `/lg on` / `/lg off`
- **Command arguments** - `/lg config`, `/lg on`, `/lg off`, `/lg status`
- **Status display** - Shows enabled state, bot state, login status, character name, party count
- **Dependency section** - Placeholder for vnavmesh and GlobeTrotter status checks
- **Commands section** - Collapsible reference for all slash commands
- **Debug log panel** - Scrollable debug log visible when Debug Mode is enabled
- **Chat output** - `[LootGoblin]` prefixed messages to game chat
- **Configuration: Enabled** - Master enable/disable for bot automation
- **Configuration: ShowMainWindow** - Option to show main window on login
- **Enhanced ConfigWindow** - Resizable, organized into sections (Bot, UI Settings)
- **Internal debug log** - Capped at 200 lines with timestamps

### Changed
- MainWindow now 420x400 minimum with multiple sections
- ConfigWindow now resizable (350x220 default) instead of fixed size
- Command help message updated to show available arguments

## [0.0.0.1] - 2026-03-03

### Added
- Initial project structure (Phase 0)
- Basic plugin skeleton with Dalamud services
- Main window with status display
- Settings window with debug mode toggle
- Slash commands: `/lootgoblin` and `/lg`
- Plugin manifest (LootGoblin.json)
- Dalamud repo manifest (repo.json)
- GitHub Actions auto-release workflow (build-release.yml)
- CopyPluginArtifacts target in .csproj (proven pattern)
- Project gameplan (PROJECT_GAMEPLAN.md)
- Plugin installation guide (HOW_TO_IMPORT_PLUGINS.md)
- Dummy icon.png placeholder
- .gitignore (excludes backups/ and learning/)

### Notes
- This is the foundation build. No automation features yet.
- Plugin loads, shows UI, saves configuration.
- Ready for Phase 1 feature implementation.
