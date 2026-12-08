# Changelog

All notable changes to **SkynettMiniMap** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [Unreleased]

## [2.5.0] - 2026-12-08

- Localized all first-time setup and Squad GPS onboarding prompts across all 22 languages and fixed corrupted arrow characters in setup instructions.
- Improved ease of access and clarity: added duplicate-launch tray notification, added Setup Guide to the system tray, added Paste code and Show code controls in Squad GPS, added Reset to defaults in Settings > Shortcuts, enlarged WPF slider thumbs and scrollbars, and added explicit owner/disconnect/admin/teleport confirmations.
- Fixed high-priority reliability bugs: eliminated UI-thread lock contention during relay roster polls, prevented 128-reconnect session lockout and separated host KICK from peer decode errors, rolled back failed group saves, fixed Zone Creator `.tsv` export/import filters and raised manual zone limit to match `ZoneStore.MaxZones`, stopped Zone Creator hover from stealing text focus, fixed `AdminPlayers` server selection and busy guards, fixed `SteamProfiles` negative caching, fixed `ScumAutoLaunch` disable/watcher recovery, and added SQLite `NULL` binding support.
- Improved performance and memory hygiene: eliminated GDI `Font` leaks in Admin/Spawn cards, cached `WpfMapState` reflection fields, cached localized Spawn search tokens, added A* `closedEpoch` pruning and freed build lists in `RoadRouter`, eliminated `GraphicsPath` churn in `ScumMap.HabitatAt`, preserved routes during origin-only squad route recalculation, and removed unused `HoldToProceed.cs`.
- Significantly improved WPF full-map frame responsiveness and click latency: stopped rebuilding the entire sidebar on every map left-click, replaced O(N) marker click scans with spatial-grid `HitTest`, retained the rasterized camera snapshot across consecutive pans/zooms, cached frozen brushes/pens in `DrawMapPass`, removed redundant native hover `ToolTip` popups and button hover alpha-opacity triggers on the layered window, skipped hidden-HUD updates while full map is open, and eliminated redundant toolbar/focus/bounds churn on idle refresh ticks.
- Fixed relay room assignment ordering before durable `remember()` and avoided redundant compact-mode announcements on peer disconnect.
- Bound loopback direct-host tests to `127.0.0.1` to prevent Windows Firewall prompts during automated test runs.

## [2.3.29] - 2026-11-29

- Simplified setup to one required tracking-key confirmation, with appearance and feature setup available as an optional continuation.

- Removed gamepad input and its setup path.
- Renamed the location sharing feature to Squad GPS. The host setup asks for the squad name and leader name before creating an invite.

## [2.3.28] - 2026-11-16

- Controller shortcuts now accept a single button as well as multi-button combinations. D-pad up is the new map default; the old default map/zoom pair migrates when it does not conflict with other saved bindings.
- D-pad up opens and closes the linked tactical overlay without injecting a second SCUM map-key press. Sidebar scrolling remains available on D-pad left/right. Synthetic controller and packaged UI checks cover the new default, migration, conflicts and close behavior.

## [2.3.27] - 2026-11-16

- Native XInput map shortcut now opens SCUM's configured map and the actual MiniMap tactical overlay together. A visible right-stick cursor can activate map controls and sidebar buttons, including Settings; left stick pans and B closes the linked map. Other controls include waypoints, context menu, zoom, follow, Routes and sidebar scrolling.
- Linked controller state is cleared on tactical close, setup entry, focus loss and shutdown. Packaged synthetic UI tests cover cursor visibility, movement, button activation and closing. Real-controller and live SCUM acceptance remain pending.

## [2.3.26] - 2026-11-16

- Coordinate capture now checks the clipboard sequence again after reading and defers processing when it detects a concurrent clipboard replacement. This reduces false copy responses and duplicate position updates.
- Settings now records the application version in the atomically replaced settings file. Existing profiles still read the legacy `.version` sidecar; a sidecar write failure no longer reports that an already committed settings save failed.
- Polished controller navigation throughout all five setup pages: ordered Up/Down focus, Left/Right value adjustment, cyan focus outlines and automatic scrolling, Back/Next shoulder shortcuts, and persistent controller hints. B returns a page or closes an open dropdown. Native and keyboard-mapped input share this navigation with duplicate-press protection. Back, page-rail and language changes now retain invalid numeric edits until corrected.
- Added a Steam Input map-mode prototype: F10 opens a keyboard-driven controller map and F11 closes it on release. A player-configured SCUM action set can use the same physical map button to enter/leave this mode; native XInput polling and HidHide capture are bypassed while it is open. The prototype needs live Steam/SCUM acceptance and does not change Steam layouts automatically.
- First-time setup now offers three input paths: number pad, no number pad/different key, and controller. Controller users can configure their buttons and optional isolation inside the guide; automatic tracking retains its matching SCUM/MiniMap Copy Location key requirement and the five-page, six-acknowledgement completion rules.
- Added optional HidHide integration to claim a selected gamepad while a MiniMap tool has focus. A separate verified-parent helper manages temporary device hiding, releases it after focus loss/exit, and keeps durable recovery records. Existing HidHide lists are preserved; conflicting/inverse configurations fail closed. The driver is installed separately. Real-driver, Xbox and Steam Input acceptance remains pending.
- Added opt-in Xbox/XInput controller controls in WPF Settings > Shortcuts, with saved button combinations, conflict checking, controller-slot selection and reconnect/focus release protection.
- Added a focused controller map browser with stick pan/pointer control, shoulder zoom, zone selection and visibility, destinations and ordered route stops. WPF dialogs support controller focus/selection; text entry still requires a keyboard. Without optional HidHide isolation, input is shared with SCUM; Steam Input visibility and real-game behaviour require hardware acceptance.
- Validate map presets and their encoded size before replacing saved preferences. Invalid values, oversized zone selections and failed replacements retain the previous file; temporary save files are unique and cleaned up on failure.
- Keep destination search usable when pasted text contains malformed Unicode, while preserving accent-insensitive matching.
- Keep legacy Settings open if Done cannot save, allowing a retry without dismissing the editor.
- Tidy coordinate-parser spacing and update the source-bundle development guide and current language count.

## [2.3.25] - 2026-10-24

### Lithuanian and Swahili

- Added Lietuvių (`lt`, including `lt-LT`) and Kiswahili (`sw`, including `sw-KE` and `sw-TZ`) across the WPF interface, setup, help, settings, groups, map labels, item catalogues and item properties.
- Existing language identities remain stable. Localized, English and item-ID search use the same canonical items; changing language preserves commands and custom waypoint names.
- Each language includes 820 interface strings, 16 map sections, 48 map categories, 242 map object types, 2,328 items and 136 item category/property labels. Native-speaker approval remains pending.
- Added optional Ona (Lietuvių) and Zuri (Kiswahili) navigation voices, each with 12 locally played synthesized clips including route recalculation.
- Admin player cards build in bounded batches of two per UI timer turn, with batched layout during construction. Page changes and resizes cancel obsolete batches; hiding pauses them and closing disposes the timer. Existing paging, card reuse and responsiveness assertions remain.
- Saved settings, key bindings, memberships and ownership are retained. The five-page setup remains required after an application version update.

## [2.3.24] - 2026-10-23

### Settings and precise placement

- Settings now has six task categories: General, Appearance, Tracking and voice, Shortcuts, Groups and routes, Tools and data. Related options stay together, secondary sections collapse, and only Done remains in the footer. Existing settings and key bindings are retained.
- Position the main map and compact minimap using one-physical-screen-pixel arrow controls. Main-map manual fields also have arrows. Done saves preview movement; Escape cancels it. Automatic fitting retains its established behaviour.

### Shared member colours

- Each member can choose one of 16 shared colours in Private positions. Their player arrow, routes and ordinary shared markers use that colour in all their code-based groups. The Windows-protected choice survives restart and renders consistently in v2.3.21–v2.3.23 clients too. Members may choose the same colour; colours are not reserved automatically. Danger/death warning colours remain distinct where already applied.
- Changing colour briefly reconnects eligible active groups without changing saved memberships, ownership or codes. Leave and host Disconnect are respected. A teammate following the previous identity may need to select Follow teammate again.

### Recovery and feedback

- Unreadable presets block Save until explicit backup/reset. Recovery retains a byte-identical adjacent backup before resetting; failed preset edits restore the previous in-memory list.
- Forget on this PC removes only the selected local saved group, frees its slot and never deletes the relay group. Owned groups have a permanent owner-control-loss warning; pending operations must be resolved first. Code replacement asks for confirmation. Copy reports success or a retryable clipboard failure.
- Your name has an explicit Save name action; Done also saves isolated edits. Failed name/Leave persistence retains the previous stored state. Disconnected cards use status wording instead of Leave group.
- Settings/setup Done stays open when a save fails. Invalid numbers show text/range errors and block category changes. Ordinary tools initially fit the monitor work area. Presets preserve automatic zoom. Route help explains owner colours, group visibility and session-only stops. Group fields/actions have accessible names; route text respects Windows reduced motion and exposes full detail.

### Installation, validation and limits

- Download and extract the complete application ZIP with matching assets. Existing preferences/keys remain; the mandatory five-page setup still appears after this version update. No relay deployment or protocol change is required.
- New copy is authored in all 20 app languages, including Finnish. The current guide and repeatable exact-package validation command are updated. Native-language approval, real-game, mixed-DPI, Narrator/high-contrast and OBS acceptance remain pending; local synthetic checks are not certification.
- Settings and its separate version sidecar are not one atomic transaction; a sidecar failure may follow a successful primary save. Large roster/zone-list redesign and persistent routes are deferred. Route stops and pings remain session-local. Nothing in this release changes relay capacity, traffic budget, notification preferences or earlier DM history.

### Detailed implementation notes

- Organize WPF Settings into six task categories, move positioning/data actions into their relevant pages, keep only Done in the footer, and group secondary options into collapsible sections. Validate numeric edits before category changes.

- Add one-physical-pixel positioning arrows for the main map and compact HUD, plus 16 persistent shared member-colour choices for routes and markers.

- Preserve unreadable map presets until an explicit backup/reset, and keep failed preset edits consistent with the saved list.
- Add local Forget group with owner-loss warning, confirm code replacement, acknowledge clipboard results, save isolated name edits, and label disconnected groups correctly.
- Fit ordinary tools to the initial work area, retain Settings/setup on save failure, and explain invalid numeric fields in text.
- Preserve automatic zoom when applying presets; correct route-owner/visibility/session guidance; add accessible group labels and respect reduced motion for route text.
- Update the current WPF guide and add repeatable exact-package validation. Remaining manual acceptance and known limitations are in `docs/WPF-MAJOR-RELEASE-WORKLOG.md`.

## [2.3.23] - 2026-10-23

- Retry dropped private-group connections quickly, then use progressively longer randomized delays. Explicit Leave and host Disconnect retain their existing behavior.
- Negotiate compact encrypted updates between current clients: retain unchanged routes and markers between full refreshes, while sending changes immediately. Automatically use full snapshots when an older client joins.
- Move durable membership writes and full registry serialization onto a worker, acknowledge only after saving, and signal fatal storage errors for service recovery. Add private aggregate health statistics and verify existing connection limits under synthetic load.
- Retain persistent offline groups, saved codes and ownership, settings and keys. Older saved groups need one Connect to enable automatic rejoining. Complete all five setup pages after updating.

## [2.3.22] - 2026-10-23

- Keep private groups available when the creator closes MiniMap. Remember active memberships and automatically reconnect on startup or after a dropped connection. Explicit Leave disables automatic rejoining.
- Retain encrypted member names in the relay registry and show offline members without live positions. Group owners retain Disconnect, code refresh and deletion controls. Existing saved codes and ownership remain compatible; older profiles reconnect after the next explicit Connect.


## [2.3.21] - 2026-10-22

- Fit the main map overlay to SCUM's playable window area and follow window movement/resizing. Add saved manual position and size, exact pixel fields, a draggable/resizable preview, monitor fill and recovery when a saved display is disconnected. Find the controls in Settings or the main-map sidebar; compact minimap placement stays separate.
- Present coalesced transparent-map camera input on the next Windows composition frame, retaining the previous timer as a fallback and cancelling pending work when the map hides. This improves drag pacing in local synthetic 4K checks; results on individual PCs can vary.
- Translate the new positioning controls into all 20 application languages. Preserve existing settings, key bindings and the mandatory five-page setup after updates.

## [2.3.20] - 2026-10-21

- Add Finnish (Suomi) throughout setup, settings, maps, search, routes, groups, host member controls and admin tools. All 787 interface strings, 16 map sections, 48 categories and 242 map object types have explicit Finnish entries.
- Add Finnish labels for all 2,328 item IDs and all 136 item categories and properties. Finnish, English and raw-ID searches resolve the same canonical items; display translations never change commands, saved IDs or personal names.
- Bundle optional Noora (Suomi) Finnish voice navigation, including recalculation. Distance phrases include their Finnish postposition and omit the English prefix.
- Add Finnish Discord rules, announcements, chat, voice, language management and FAQ controls. Preserve settings, keys and the mandatory five-page setup after updates.

## [2.3.19] — 2026-10-21

- Add a host-only Manage members window with a live list and individual Disconnect controls. Disconnect ends only that connection; the member can rejoin with the same code and other members stay connected. Member names remain encrypted to the relay; older clients appear with a temporary connection identifier.
- Lock tactical terrain to 0% at full overview and 100% at any zoom above 1×. Ignore legacy manual-opacity overrides and prevent saved presets or the toolbar from bypassing the rule.
- Raise and focus the setup guide above an already-running game when opening or restoring it. Keep its normal taskbar and minimize controls, and release its topmost state and input protection when switching away.

## [2.3.18] — 2026-10-21

- Stream tactical POI graphics for visible map cells in cancellable background batches, with bounded tile and pixel caches.
- Retain independent static and shared overlay layers on both maps, keeping player updates from rebuilding POIs, saved waypoints and route previews.
- Query POIs and labels spatially, cull off-screen player/waypoint geometry, and project only visible chunks of long routes while retaining HUD edge guidance.
- Keep the full POI catalogue searchable, existing member colors, settings and key bindings. Complete all five setup pages after updating.

## [2.3.17] — 2026-10-21

- Use the same 4-pixel line thickness for personal GPS, solo and shared squad routes, including pending previews and unverified legs. Preserve dashed guidance for unverified paths.
- Assign each group member a consistent color across live markers, names, saved waypoints, GPS destinations, route lines and edge arrows. Preserve warning colors for danger pings and death markers.
- Retain each profile's member color across reconnects and app restarts through a Windows-protected color seed, while generating a fresh network identity for each connection.

## [2.3.16] — 2026-10-20

- Add an opt-in Settings > General option to launch MiniMap when the local SCUM client starts and save/exit after the client has been absent for ten seconds.
- Keep a small independent watcher at Windows sign-in using a per-user scheduled task. Avoid duplicate launches and respect manual MiniMap exits until the next game session. Disabling the setting removes the task and stops the watcher.
- Translate the option and help into all 19 application languages. Keep saved settings, key bindings, existing input protections and the five-page setup after a version update.

## [2.3.15] — 2026-10-20

- Add saved Quickest, Shortest and Paved roads only choices in Routes, with background recalculation for GPS and multi-stop previews.
- Classify individual captured road segments against the exposed map: mesh names alone cannot distinguish paved roads and dirt tracks. Keep railway splines excluded.
- Calculate estimated travel time from road surfaces and dry approaches. Quickest uses 60 km/h paved, 30 dirt and 5 on approaches; include bounded dry road approaches in every mode, with distances and estimated time shown.
- Repair map-confirmed road gaps in B0, C3 and the Z3 coastal paved junction, retaining water, height and source-anchor checks. Reproduce the reported B2-to-Z4 lighthouse trip in all modes.
- Keep near-road starts and destinations on their nearby road rather than choosing farther approaches to trim road distance.
- Restore right-click Admin commands and Teleport here in the tactical map, using the current admin sender, busy/focus gates and clicked coordinates. Map teleport previews disclose that terrain height is unavailable (Z=0).
- Fix destination partial-edge optimization, shorter alternatives on the same edge and direction selection on closed splines.

## [Unreleased]

- Removed gamepad input and its setup path.
- Renamed the location sharing feature to Squad GPS. The host setup asks for the squad name and leader name before creating an invite.

- Retain Test-only solid/transparent launchers for renderer comparisons; normal releases continue to use the transparent tactical window.

## [2.3.14] - 2026-10-20

- Support virtual/software-generated keyboard input for MiniMap shortcuts, including remote play through Sunshine/Moonlight and on-screen keyboards. Route external key events through the existing focus, chat, inventory, modifier and repeat protections. Continue excluding MiniMap's own coordinate-copy and admin-command input, including late cleanup events.
- Restore SCUM map, chat and coordinate-copy key capture in Settings > Shortcuts. The SCUM and MiniMap key rebinding button now opens the binding editor instead of repeating the startup guide. Validate conflicting keys and retain the chosen bindings.
- Confirmed working by the reporting user after testing the TEST-branch package. Existing settings and bindings remain; complete all five setup pages after updating to this version.

## [2.3.13] - 2026-10-20

- Make tactical-map dragging and zooming lighter by moving the prepared static map image throughout the gesture, without rebuilding terrain/annotation drawings or queuing new raster jobs for each movement. Keep GPS, route guidance and player markers live. Newly exposed areas use the overview; full detail returns after the drag is released and input pauses for 200 ms.
- Retain separate terrain/grid/habitat, history, annotation and live-guidance visuals. Player and navigation updates reuse the static layers; tile completions refresh terrain without rebuilding annotations.
- Service the single coalesced camera frame at render priority so continuous queued input cannot postpone it. Keep lightweight preview active while a drag is held, and cancel held pointer state when the map is hidden.
- Preserve the working opacity slider, saved settings, key bindings and transparent map/HUD. Every user must complete the five setup pages after updating.

## [2.3.12] - 2026-10-20

- Coalesce rapid camera updates into one pending background redraw. During zoom/pan, transform the retained POI scene and label layout instead of rebuilding them on the input thread; refresh current-zoom clustering and labels when movement settles. Skip hover searches during camera movement. Filter actions immediately leave gesture mode.
- Rasterize frozen movement frames on a bounded background worker, capped at 1600 pixels on the longest side. Reproject the last completed image at the latest camera position while work is pending; discard obsolete frames and restore full-quality map drawing after movement stops.

- Keep compact minimap guidance clear: show route/GPS symbols and edge arrows without repeated destination/owner labels. Full names remain on the tactical map and in Routes; teammate edge names stay on one line.

## [2.3.11] - 2026-10-19

- Further reduce map drawing work by clipping grid segments to the viewport and rejecting off-screen text before formatting or composition, while preserving labels that cross viewport edges.

- Fix ticket #1022: keep the map opacity slider usable at every zoom level, apply the chosen transparency immediately and retain it across zoom changes and restarts. Keep the automatic opaque zoom default until the player explicitly adjusts opacity.
- Pan, zoom and opacity updates retain zone/location caches and avoid polling groups, rebuilding sidebar controls or writing settings for every pointer movement. Partition large-zoom POI drawings into reusable spatial groups and submit only visible groups to composition.
- Avoid drawing the terrain overview beneath a complete set of loaded tiles, bound world clipping to the visible viewport, and use faster bitmap sampling during camera movement before restoring smooth sampling after it settles.

- Connect route editing to search, map context menus and GPS cards. Search results and GPS destinations can become named route stops; stopping navigation retains the route for resumption.
- Organize routes, squad sharing/pings and map presets into linked pages. Add direct Routes and Map presets entries to the map sidebar and Settings, individual stop removal, and visibly unavailable pings when sharing or live tracking is unavailable. Retain preset text and focus during live updates.

## [2.3.10] - 2026-10-19

- Keep unchanged admin player cards when the viewport grows or shrinks; create or remove only the changed portion instead of rebuilding the entire visible page.

- Require the complete five-page configuration for every user on first installation and after every version update, including existing users with a saved guide opt-out. Remove the do-not-show checkbox; only final Done records completion for that version. Retain settings and key bindings. Remove the experimental arrow overlays and walkthrough coach.

- First-time and update setup now use five simpler pages: Getting started, Appearance with live preview, map/zone settings, tracking/zoom and optional sharing. Short explanations introduce the main choices; extra controls are collapsed under More options. Complete onboarding only with Done on the final page.

- Make Settings easier to read and adjust: larger controls and wrapped labels, clear selected tabs, a movable Settings window and live Appearance preview. Label shape and colour choices, show slider values, and keep changing native labels synchronized.
- Add increment/decrement buttons and visible valid ranges to numeric settings throughout Settings and detailed setup. Highlight invalid entries without silently replacing them or changing saved values. Disabled shared menu buttons cannot execute their actions.

- Let setup stay open while users Alt-Tab to SCUM and back. Setup is a normal, non-topmost window with taskbar/minimize controls; it retains checklist progress, and releases tracking/input protection when it loses focus.

- Replace the dense getting-started text with large, readable tick-box steps and separate number-pad/no-number-pad instructions. Default Num / users need no MiniMap rebinding; other users set SCUM first, then capture the same key directly in the guide.
- Show the checklist during first-time setup and after version updates, with no automatic-setup opt-out. Manual access remains in Settings. Preserve existing custom keys unless the user explicitly changes them.
- Use ordinary Next buttons instead of one-second holds in the setup wizard. Require acknowledgement of the checklist before continuing and show checked-step progress.

## [2.3.9] - 2026-10-18

- Fix tray Exit while admin controls are open: mark shutdown before closing native tools, then end the WPF message loop after the tray callback completes.

- Include the first-time setup guide in the app's Settings and the opening setup-wizard page, in all 19 languages. Explain full-ZIP extraction, SCUM display mode, Num /, matching replacement keys, wizard completion and a tracking check.

- Show the setup wizard after each application version update. Record completion only on its final page; retain saved settings and key bindings, and retry unfinished setup on the next launch.

- Dock admin controls just inside the WPF map's left edge by default. Drag the Admin Controls header to reposition the panel; retain its chosen position when reopening or expanding it, and keep it within the monitor's working area.

- Make the tray's explicit Admin commands action enable and open the controls. Replace the ambiguous WPF Settings toggle button with a checked enable setting and a separate Admin commands opener.

- Fix Admin commands silently doing nothing in the WPF interface. Open the existing command and teleport controls independently of the retired map window, whether the tactical map is open or closed.
- Keep the admin palette on screen, reuse it when reopened, and preserve dismissal, focus hiding and the admin-tools enable/disable setting.

## [2.3.8] - 2026-10-18

- Rebuild road navigation from classified server-captured roads, height-checked junctions and surveyed highway bridges. Exclude river and railway splines.
- Fill 59 map-confirmed road and junction gaps, including Rogoznica approaches and the western Z-island network. Verify northern B2 routes to all five Z-sector islands.
- Preserve water avoidance on road approaches, permit navigation from known bridge decks, and reject long direct-only shortcuts reported as road routes.
- Add compiler, map-survey, packaged-route and island-routing regressions.

## [2.3.7] - 2026-10-18

- Audit UI, hook, routing, group, clipboard, audio and shutdown ownership. Keep protected group writes and router cleanup outside locks used by the UI; publish stable group views and synchronized input activity.
- Decode tactical terrain details on one bounded worker, with an immediate overview fallback. Reuse map-label layouts and POI sidebar controls; publish clicks, scrolling and filter changes immediately.
- Remove edge fading and its setting. Keep map shapes, make 100% opacity solid, and use 16 as the default UI and map-label font size. Zoomed tactical terrain remains fully opaque.
- Add slow-storage, router-renewal, late-shutdown, worker-access and terrain-loading regressions using synthetic profiles and loopback networking.
- Finish navigation voice clips when the decoder reaches their end even if Windows continues reporting "playing", avoiding a timeout and delayed following cues.

## [2.3.6] - 2026-10-17

- Automatically start GPS navigation, background route calculation and the distance/ETA display when route stops are placed or edited. Keep the current stop when editing an active route; clear navigation when its final stop is removed.
- Explicit Stop still pauses navigation until another route edit or a manual restart. Received routes remain visible without taking over your selected navigation.
- Fix Clear route on the map, GPS card and shortcut so it removes local route stops, previews, shared publication and navigation together. Stopped routes also have an accessible Clear route button and enabled map-menu action.
- Reuse the completed own-route plan for navigation from its first stop instead of calculating the same journey twice.

## [2.3.5] - 2026-10-17

- Cache dense full-map POI composition as a frozen, bounded image on the existing background worker. Reuse it while positions and destinations change; retain vector detail at large zoom levels without allocating unbounded images.
- Present changed GPS destinations immediately, bypassing the routine refresh throttle and HUD text delay. Destination changes no longer invalidate unrelated zone and location caches.
- Marshal worker render notifications to the UI before entering WPF refresh, preserving the thread-ownership checks.
- Show approximate ETA and distance for direct guidance as well as road routes, including while road calculation is pending. Multi-stop navigation displays the next leg and the complete remaining journey; route previews also include estimated travel time.
- Show your planned route's distance and ETA directly on the full map as stops are placed, with an accessible Start route button. Keep full navigation details readable instead of truncating them.
- Advance the stop number correctly when consecutive route stops share coordinates.

## [2.3.4] - 2026-10-17

- Record dense full-map POI layers on a single bounded background worker using copied coordinates and frozen assets; the UI reuses retained drawings while panning and applies only current results. Cache immutable polygon bounds instead of recalculating them on every redraw. Measured median redraw recording fell from about 212 ms to 20 ms with 8,056 POIs and the same view settings.
- Enforce dispatcher ownership for control refresh and POI snapshots. Keep process-name lookup out of map mouse suppression, preserve paired button releases and use the validated game-window handle. Run background POI construction and squad previews at below-normal thread priority, restoring thread priority before returning pooled workers.
- Put Add route stop directly in the main context menu. Distinguish Navigate here (GPS) from Save location, with explanatory tooltips describing temporary destinations, persistent saved places and ordered route stops in all 19 languages.
- Add thread ownership, frozen-scene and dense redraw regressions; update the POI benchmark to wait for the requested drawing before measuring, and refresh older group/visibility fixtures to cover optional group names and all five player visibility controls.

## [2.3.3] - 2026-10-17

- Replace native map context popups with an interactive menu inside the existing map window. Opening and using every menu level no longer switches Windows foreground focus or creates popup windows that SCUM can immediately dismiss.
- Keep route actions, original click targeting, outside-click dismissal, scrolling, nested controls and monitor-edge bounds. Escape closes the menu first; hiding the map removes it. Ordinary gameplay focus remains unchanged.

## [2.3.2] - 2026-10-17

- Make map context menus capture the right-button gesture, keep its original click position, obtain popup focus and return focus to SCUM after dismissal. Right-clicks on the floating map details also open the map menu; hiding the map closes its popup.
- Let group creators delete a saved private group for everyone after confirmation. The relay disconnects its members, permanently retires its code and retains an owner-hash tombstone so deletion cannot be undone by replaying a create request. Interrupted deletion can be retried.
- Remove the direct-IP Host/Join button from private groups; group codes through the Oracle relay remain the available connection flow.

## [2.3.1] - 2026-10-17

- Add right-click squad navigation controls: add/remove route stops, undo, start/stop navigation, follow a teammate, and choose solo or shared route mode.
- Calculate every route stage automatically in the background as stops change. Coalesce rapid edits, discard obsolete calculations and clearly dash direct-only legs when road routing is unavailable.
- Automatically display other players' personal routes from encrypted stops and fresh positions. Solo routes use amber labels/lines; shared squad routes use cyan. Following a shared route updates with its owner's edits without rebroadcasting it or creating duplicate personal route publications.
- Preserve surviving stop identities when removing or changing route mode, and keep following the same stage when earlier stops change. Add an independent Routes visibility control per player.

## [2.3.0] - 2026-10-17

- Name private groups when creating them or rename saved groups. Names synchronize as encrypted group metadata and are saved with memberships without changing invite codes or refresh ownership.
- Draw teammates using the same directional player-arrow geometry as your own marker, following each player's heading. Turning changes redraw stationary teammates too.

- Add expiring Danger, Loot and Pick me up pings, with individually configurable shortcuts and right-click map actions. Pings use existing encrypted group sharing and expire after 60 seconds on each receiving client.
- Show teammate connection state and the age of their last captured position. Keep disconnected entries briefly, without showing old positions as live.
- Follow a moving teammate with bounded route recalculation; pause navigation when their position is unavailable and cancel it when a manual destination is chosen.
- Share ordered routes with up to 16 stops. Add stops from the map or current destination, follow another member's route, and advance within 40 metres of each stop.
- Save named map presets for looting, driving and exploring, including categories, layers, zoom, rotation, clustering and opacity. Presets remain local and apply only to their matching map.
- Hide the full map when switching to another application. Synchronize legacy close paths with the visible WPF window, release its mouse shield, and prioritize Escape/map dismissal over tracking gates.

## [2.2.0] - 2026-10-17

- Added persistent private group codes: create and copy a code, or paste a code and connect without home port forwarding or VPN setup. Players can save and join multiple groups; only the creator can refresh a code, disconnect its members and invalidate the previous code. Codes and separate owner credentials are protected with Windows DPAPI; sharing starts disabled.
- Added a separate lightweight relay service with pinned TLS, room isolation, connection/rate limits and a persistent 50 GB monthly traffic cutoff. No paid fallback is used.
- Updated first-time setup for persistent groups. Forward navigation requires a fresh one-second hold with progress feedback, including sidebar jumps and the final step; instant Skip and rapid Next clicks cannot bypass it.

## [2.1.4] - 2026-10-16

- Unclustered POIs now retain their marker objects across zoom changes and share frozen icon drawings by appearance, avoiding thousands of duplicate glyph builds while scrolling. The shared cache is bounded; all POIs remain available.
- Hidden POIs and zones still provide named click destinations, while preserving the exact clicked coordinates and leaving visibility settings unchanged. Unknown locations retain their grid-sector fallback.

## [2.1.3] - 2026-10-16

- The main map now opens and accepts map clicks without taking keyboard focus from SCUM, allowing held movement and vehicle controls to continue. Closing a map dialog returns focus to the game when appropriate. The outside-map mouse shield no longer blocks game clicks while SCUM owns focus; text-entry dialogs retain their normal input ownership.
- Location search (Delete by default) now searches the full POI catalogue even when POIs, zones or individual categories are hidden. Searching does not change map visibility settings.

## [2.1.2] - 2026-10-16

- Moved the keyboard hook to a dedicated input thread so map rendering cannot delay character movement. Physical input cancels coordinate-copy delivery immediately; injected-key cleanup and UI diagnostics run on the UI thread. Chat revision state is atomic, and held-key reconciliation runs on the keyboard thread.

## [2.1.1] - 2026-10-16

- Fixed mouse jitter and delayed gameplay input caused by the global mouse hook sharing the map-rendering UI thread. Mouse monitoring now has its own message thread, uses a thread-safe tactical-map visibility snapshot and queues UI cleanup separately.
- Added regressions proving that mouse monitoring continues while the UI thread is blocked and that the map mouse shield does not access WPF controls from the input thread. Confirmed smoother gameplay in a live user test.

## [2.1.0] - 2026-10-16

- Reduced lag with every POI enabled: reuse frozen icon drawings, cache formatted text and localized marker names, retain sorted category ordering while zooming, and avoid cluster-grid hash collisions. All locations remain available with clustering on or off; caches refresh for category/language changes and text-cache size is bounded.

- Expanded first-time setup into nine navigable pages covering key bindings, minimap size and shape, live appearance preview, opacity, rotation, clustering, grid and map layers, player/route/history colours, tracking, zoom, voice and private sharing. Reuses the live Settings controls; changes can be revisited and persist after setup. Added default-colour restoration and a modal POI category selector.
- Changing minimap shape preserves its opacity, independently of tactical-map transparency.

- Added per-player connection cards to the big-map sidebar with independent pills for live location, GPS waypoint, saved locations and death markers. View choices apply to both maps without changing sharing; connected players remain listed when coordinates are unavailable.

- Private sharing now includes the active GPS navigation destination, even when it has not been saved as a waypoint. Changing or clearing GPS updates the shared pin, and destinations outside the minimap view have a cyan edge arrow with the owner's name. The active destination is prioritised within the marker limit.

- Added a persistent Appearance switch for POI clustering on both maps. Disabling it shows individual category icons at every location; enabling it restores nearby count clusters. Clustering remains enabled by default.

- Added private group sharing of saved waypoints and death markers, including owner labels, live updates and deletions, hover details and navigation targets. Received markers remain temporary and read-only, and are not imported into local saves or re-shared as your own. Protocol 3 requires the updated build on every participant's PC.

- Added local UPnP WAN-address discovery when NAT-PMP cannot detect the public IPv4, without outside lookup services. Hosting automatically adds or reuses a verified Windows Firewall exception scoped to this executable and selected inbound TCP port. Address detection, firewall results and router forwarding now have separate status messages in every language.

- Fixed private sharing silently rejecting a player's location when their PC clock differed from the host's. Sharing sends capture age and increasing sequence numbers, preserves age during forwarding, and rejects stale or replayed samples. Both players must use the updated build. Player markers now show names without last-seen timestamps; friends outside the minimap view get cyan direction arrows with their names.

- Host group now queries the local NAT-PMP router for its public IPv4 and requests a temporary TCP mapping while hosting, without external lookup services, VPN accounts or relays. Leases renew during hosting and are withdrawn on stop. Unsupported routers, CGNAT and failed renewal show manual setup guidance. Hosting verifies a scoped Windows Firewall exception. Delayed detection preserves manual addresses and Join destinations; local adapters are listed separately. A mapping does not establish external reachability.

- Fixed the private positions dialog opening behind the active modal input layer. It now uses the normal owned, topmost dialog flow, focuses the name field, restores settings interaction on close and protects group-key entry from map shortcuts.

- Added an optional heading-up compact minimap with readable upright labels, rotating north indication and correctly projected destination guidance; the tactical map stays north-up.
- Reworked POI sizing and clustering: bounded icon sizes adapt to zoom, nearby locations combine into accurate count badges, and zooming in reveals individual category symbols. World-anchored clusters remain stable while panning or rotating, respect category filters, and expose member names on hover. Label spacing and density limits reduce clutter on both maps.
- Added opt-in encrypted private position sharing with in-app Host group / Join group controls, address, TCP port, display name and group key. Works over LAN, VPN or a forwarded TCP port. Peer names appear on both maps; stale positions expire after 30 seconds. Sharing is session-only and disabled by default.

- Disabled POI categories and the POI master switch now also exclude settlement-area destination naming. Clicking near a hidden town, city or village keeps the exact clicked coordinates and uses the grid sector instead of the hidden POI name.
- Clicking empty terrain or water on the tactical map places a destination even at 0% terrain opacity. A nearly transparent input surface prevents Windows from passing those clicks through to SCUM; the compact HUD remains click-through.
- Minimap recovery restores minimized/hidden WPF windows, keeps saved positions inside connected monitor work areas and periodically restores the HUD's non-activating topmost placement. The tray's Show/Hide action now controls WPF rather than the hidden legacy overlay, and a failed WPF refresh no longer stops its timer permanently.
- Zone TSV files can open MiniMap's importer from Explorer, including while WPF is already running. A localized **Name this map** prompt names the imported layer before review; Save commits the zones and Cancel preserves existing data. Settings registers the Windows Open With handler while respecting the user's existing TSV default app.
- Zone Creator supports Ctrl/Shift multi-selection, selection highlights and a selected count, combined type/layer/name filtering, selecting all filtered zones or matching colours, batch outline/fill/opacity changes, duplicate, rename and deletion. Opacity edits preserve individual fill colours; the controls and zone types are localized in all 19 languages.
- WPF automatically refreshes downloaded zone packs added, changed or removed under the executable's `zones` folder, including nested `zones/skynett/zones.tsv`. Background checks wait for a stable copy, retain working zones on invalid input, update map/search/filter options together and preserve profile annotations and saved visibility choices.

## [2.0.0] - 2026-10-14

SCUM MiniMap now uses WPF for its main map interface, settings, setup guide and Zone Creator. This release brings the recent interface work together with fixes for custom-zone visibility and idle performance. The existing tracking, routing, saved data and game-input protections remain behind the new interface.

## Map and controls

- The tactical map uses a transparent window and the bundled detailed SCUM terrain tiles. The surrounding blue background is removed and overlays are cropped to the world-map bounds.
- Expanding or collapsing the sidebar preserves the map centre, scale and viewport size.
- Floating controls beside the sidebar provide close, collapse/expand, Settings, setup help and removal of death markers. Tooltips describe their actions and change with the selected language. The duplicate sidebar close button is removed.
- The bottom controls show the current zoom, follow-player state and terrain opacity. Drag the left handle to move the controls and the right handle to resize them between 70% and 160%; the context menu restores their default layout. These layout adjustments last for the current session.
- The full map starts with 0% terrain opacity at 1×. Zooming above 1× uses fully opaque terrain; returning to 1× restores the saved base opacity. The compact minimap retains its own opacity setting.
- Display settings now control grid labels, grid opacity, label size, smart label placement, compact-map edge fading, zoom step and maximum zoom.
- Off-screen destinations show an arrow in the route colour at the viewport edge, including targets outside a circular minimap's crop. The arrow remains visible above edge fading and disappears when navigation is cleared.

## Settings, setup and navigation

- Settings and the five-step setup guide use WPF, with General, Shortcuts and Appearance settings views.
- The Settings hotkey opens and closes the same dialog, including after focus returns to SCUM. Interactive dialogs gain mouse/keyboard focus consistently; nested editors and shortcut capture retain their input protection.
- The compact minimap remains passive during play. Settings provides a draggable positioning editor; Done saves the new position and Escape cancels.
- Colour swatches refresh immediately after selection. Route guidance, route history and the player marker have separate saved colour controls.
- The compact status display separates the grid sector from the current location. Long route details scroll back and forth with pauses at the ends; changing distance readings preserves ticker progress. Route text refreshes every 500 ms.
- The history line is thicker and remains thinner than the active route.
- Clicking the active destination clears its route while preserving a saved waypoint. The map context menu offers navigation, saving a named waypoint, clearing the route and deleting a nearby saved marker by name.

## POIs, wildlife and custom zones

- The first WPF preferences migration enables all POI categories, including hunting and fishing, and sets the full map's base opacity to 0%. A saved migration revision prevents later launches from resetting the user's choices.
- Every POI group has a switch, a mixed-selection state and independent switches for its individual types.
- Hunting and fishing regions render with subtle coloured fills, thin outlines and preserved polygon holes. Hover details identify enabled POIs and available fish/animals from overlapping regions in a dedicated top-left card and tooltip.
- Custom map zones expands into layer and individual-zone switches. Hidden entries remain listed, and visibility choices are saved. Enabling a zone also enables its parent layer and the custom-zone master switch; layer switches preserve individual choices.
- Saved two-point markers render again. Single-point markers in named custom layers follow custom-zone visibility rather than the ordinary-waypoint switch.
- The WPF Zone Creator supports screenshot/file import, export, layers, filtering, naming, grouping, ordering, duplication, deletion and polygon, rectangle, circle, move and outline-edit tools. The existing import/alignment engine is retained.
- Screenshot work displays source and destination canvases together, with manual two-landmark alignment, calibrated tracing and geometry undo.
- Saved outline colours render correctly. Fill colour and opacity can be set independently, and the optional fill field preserves compatibility with older zone files.

## Death markers

- Death markers use a distinct red tombstone/cross and an age label above other overlays. They remain visible when ordinary waypoints are hidden.
- Right-click deletion removes the named marker from saved data; the floating tombstone button removes death markers through the existing removal action.
- Automatic recovery cleanup observes an initial departure of at least 50 m, a return within 25 m, and then a departure of at least 100 m before removing the marker. Failed saves retain it. Recovery progress is session-local, so restarting safely retains markers.

## Performance, languages and updates

- Cached zone hashes, centroids, visibility/options lists and trail snapshots replace repeated processing on idle refreshes. Redraw comparison no longer formats every saved coordinate.
- Polygon and habitat geometry is cached in world coordinates, transformed during rendering and culled when off-screen. Camera movement preserves sidebar controls; the closed full map stops rebuilding its sidebar in the background.
- UI text and formatting are checked across all 19 supported languages. Toolbar help, move-editor text, route clearing, test-build labels, setup headings and sidebar action tooltips now use authored translations. Setup and floating controls refresh when the language changes.
- Both WPF and legacy startup use the shared post-update result handler. WPF displays the result in a localized, scrollable dialog, then consumes the result file. Safe helper cleanup runs even when no result file remains. A notification failure preserves the result for a later launch; unreadable or oversized results are logged.

## Installation and compatibility

Extract the complete release ZIP, keep its `assets` directory beside `SkynettMiniMap.exe`, and approve the administrator prompt. Use SCUM in Windowed or Borderless Window mode. Match SCUM's Copy Location binding with MiniMap; NumPad / without a modifier remains the default for new profiles. Existing bindings and saved data are retained.

The Release build uses `%LOCALAPPDATA%\ScumMiniMap`; the Test build uses a separate profile. Complete-package updates retain checksum validation and atomic installation. `--legacy-ui` remains available for the original frontend.

## Verification and current limits

Canonical build/package checks and isolated WPF behavior/rendering checks are required for both Test and Release artifacts. The detailed-zone stress test covers 300 polygons with 512 vertices each, cached snapshots, idle refreshes and sidebar reuse during camera movement. These checks do not certify every GPU, DPI, monitor, OBS or long-duration workload.

WPF still uses the bundled terrain rather than arbitrary imported map textures. The full directional vision cone, detailed compass, history timestamps on hover and admin-player map overlay remain original-frontend parity gaps. Some specialist tools retain native dialogs. Death-marker age labels may remain stale while the map is stationary; marker creation, visibility and deletion are separately tested. Very large expanded custom-zone lists are not virtualized. Toolbar layout and death-recovery progress are session-local as described above.

## [1.7.24] - 2026-10-13

### Fixed

- Keep chat protection active after Enter submits a message. SCUM can keep its chat box open for subsequent messages; coordinate copying must remain paused until physical Escape closes that session.
- Reproduce twenty successive message submissions with both default and configured chat keys, verify no Num / coordinate input is sent, and verify Escape releases the pause. Preserve the sampled-key and map-click protections from v1.7.23.

## [1.7.23] - 2026-10-13

### Fixed

- Keep coordinate copying paused while chat owns typing: sampled Enter/Escape state cannot prove that chat closed. Only physical keyboard-hook close events or confirmed admin-chat cleanup may release the pause.
- Preserve chat ownership when completing a full-map click instead of resetting the chat gate and resuming Num / injection.
- Verify sampled/injected close-key activity cannot enable Num / copying, the next physical close edge remains recognized, and map-click cleanup retains an open chat gate. A live SCUM retest is still required.

## [1.7.22] - 2026-10-12

### Fixed

- Recheck queued coordinate-copy key-downs at Windows input delivery. Opening chat, cancelling tracking, losing focus or ending the copy request invalidates pending Num / input before it can reach the game.
- Give every coordinate-copy request its own input identity so a delayed packet cannot reuse a newer copy's permission. Preserve cleanup key-ups and keep admin-command input independent.
- Add a regression that reproduces the old hook accepting a queued copy key after chat opens, plus checks for configured chat keys, stale requests, focus loss, safe key release and unaffected physical/admin input.

## [1.7.21] - 2026-10-12

### Added

- Add Thai, Traditional Chinese, Japanese, Czech, Italian and Ukrainian to Setup and Settings, bringing application text coverage to 19 languages. Include the interface, admin/player/spawn tools, map sections, categories, built-in marker names, all 2,328 item names and spawn-category/modifier labels.
- Recognize the new system cultures and preserve their saved language choices. Traditional Chinese cultures select their own catalogue; existing Simplified Chinese preferences retain their language.

### Improved

- Use one native-language list in both language selectors and validate all 19 UI catalogues, formatting placeholders, map names and bundled item tables. Keep English names and technical item identifiers searchable and preserve custom waypoint names.
- Ship translations locally without runtime translation requests. Catalogue coverage is complete; native-speaker terminology review remains pending.

## [1.7.20] - 2026-10-12

- Defer opening the player directory from the admin palette until the Players button click has finished. Avoid hiding the active palette during its input event, suppress duplicate pending opens and log opening failures.

## [1.7.19] - 2026-10-12

- Keep the live map overlay visible when OBS Studio has focus, so it can be selected in Window Capture after switching away from SCUM. Continue pausing coordinate capture and game input outside SCUM, and restore ordinary overlay hiding when leaving OBS for another application.

## [1.7.18] - 2026-10-12

- Make the live map overlay discoverable by OBS Window Capture by clearing the tool-window flag. Retain layered rendering, click-through gameplay, non-activating behaviour and no separate overlay taskbar button.

## [1.7.17] - 2026-10-11

- Combine rapid mouse-wheel input into one pending batch for map zoom, map sidebar scrolling and player-card paging. Preserve high-resolution wheel movement, suppress handled wheel propagation and dispose pending work with its window.

## [1.7.16] - 2026-10-11

- Bound actual decompressed package-manifest and Steam-profile response sizes. Validate every network redirect before connecting, limiting downloads to HTTPS GitHub release hosts or Steam Community as appropriate.
- Create updater-helper directories with explicit inherited file permissions; elevated helpers are owned by Administrators and accessible only to Administrators and SYSTEM.
- Recheck the official version-specific manifest before downloading; a modified local notification cache cannot authorize replacement executable checksums.

## [1.7.15] - 2026-10-11

- Move the large map tile and road network binaries out of the executable into the packaged assets folder. Validate asset SHA-256 checksums before use; keep the application launched through SkynettMiniMap.exe without separate startup asset downloads.
- Download and verify complete ZIP packages for automatic updates, with bounded extraction, an explicit file allowlist and rollback of both executable and assets on installation/restart failure.
- Require a complete ZIP installation for the first upgrade from EXE-only releases. Older updaters reject the new package manifest safely; use Update-MiniMap.cmd from the extracted ZIP to upgrade while retaining AppData settings, zones and kits.
- These packaging changes address the large embedded resources identified by the antivirus review. They do not establish that antivirus vendors have cleared their detections.

## [1.7.14] - 2026-10-10

- Simplify custom commands with a command-type selector: run once with free-text arguments, a true/false pill toggle, a 1/0 pill toggle, or a numeric value. Show both toggle commands in the preview and retain compatibility with existing saved commands.
- Render toggles as pill buttons and allow numeric values to be edited directly on command cards. Validate and save numeric edits before sending, keep invalid values from submitting, and preserve quoted single-line arguments.

## [1.7.13] - 2026-10-10

- Queue custom admin-command Add and Edit dialogs after the current button event finishes. Keep the editor above the map, avoid ownership by the hidden command palette, and restore command controls after Save, Cancel or Close. Report editor failures without terminating the app.
- Allow optional custom-command numeric values, including zero and decimal values such as 0.5, using SCUM's decimal-point format independently of Windows locale. Preserve saved values and show validation errors within the editor.

## [1.7.12] - 2026-10-10

- Navigate player-directory pages with the mouse wheel over the list or its cards: down for the next page, up for the previous page. Accumulate high-resolution wheel movement, support multiple notches, and stop at the first and last pages without wrapping.
- Match registered vehicles to their reported STEAMID instead of assigning them to another squad member through the trailing owner field or flag-owner database ID. Preserve unowned vehicles, ownership observations and legitimate multiple vehicle registrations; use unambiguous flag-owner matches only when no registration tag is available.

## [1.7.11] - 2026-10-10

- Replace the player directory's scrolling card virtualization with viewport-sized pages, Previous/Next controls and direct page-number selection. Create at most 24 cards per page, retain cards while scrolling, and start search/sort results on page one. Reopening retains the server, search and selected page.
- Keep the player directory and profiles hidden after a player-tool teleport is submitted, including interrupted chat cleanup. Commands stopped before submission retain the normal tool restoration behavior.
- Add a configurable Admin players shortcut, defaulting to NumPad +, to reopen the directory. Include it in Settings, the rebinding wizard, physical-key capture, conflict validation and saved preferences.

## [1.7.10] - 2026-10-10

- Keep manual map controls, explicit map rendering and manually copied position updates available while MusicalScumbag is open. Continue pausing automatic copy injection and animation; player tools retain their separate intensive-work pause.

## [1.7.9] - 2026-10-10

- Cache admin player, asset and profile data across window reopenings, invalidate it when the local databases change, and load databases in the background. Reuse player cards when the visible rows do not change, create only cards around the viewport, and keep the entire list reachable beyond WinForms' native height limit.

## [1.7.8] - 2026-10-10

- Pause automatic tracking, input polling and overlay animation/rendering while MusicalScumbag is open to protect music playback timing. Resume automatically when it closes.
- Pause the same intensive loops while opening and using the admin player directory or player profiles. Resume after all player tools are hidden or closed, provided MusicalScumbag is also closed.

## [1.7.7] - 2026-10-10

- Change a selected imported zone to a rectangle, square or circle and drag the whole zone into position. Shape changes and moves support undo and retain zone names, colours and layers.

## [1.7.6] - 2026-10-09

- Automatically imported outlines are fitted to circles or rectangles (including squares and rotated rectangles), replacing irregular detected polygons. Manual custom outlines remain available.

## [1.7.5] - 2026-10-09

- Scale white faction-circle detection to the reference-map resolution and retain circles touching screenshot edges.

## [1.7.4] - 2026-10-09

- Add circle drawing to the zone wizard: drag from the centre to set the radius, with equal map-pixel radii at every zoom level and automatic fitting within the map boundaries.

## [1.7.3] - 2026-10-09

- The zone import wizard supports independent zoom/pan previews, direct polygon and rectangle drawing on the destination map, and vertex dragging, insertion and deletion without screenshot calibration. Manual corrections retain existing zones and layers.
- Imported town names use outline containment and one-outline ownership instead of assigning the same nearby town to several zones. Source-preview naming and selection remain paired with the correct destination outline after importing, reordering or adding zones.

- Holding Ctrl on the full map temporarily forces 0% opacity and passes clicks to SCUM. Releasing Ctrl or completing a player click restores configured opacity, including after a temporary zoom-opacity override, without changing the setting.

## [1.7.2] - 2026-10-09

- Opening the full-map admin context menu preserves zoom, pan and navigation while retaining the exact clicked teleport target.
- Zooming the full map temporarily forces 100% opacity without changing the saved setting. Teleport cleanup, closing the full map, zooming back out or resetting zoom restores the configured opacity.

## [1.7.1] - 2026-10-09

- Keep the admin player directory responsive by loading server data and clipboard imports off the UI thread, caching asset counts between refreshes, debouncing search, and building player cards in short batches only in tile view.
- Restore the originating admin controls after command dispatch, including when dispatch closed the full map, so another command can be sent without reopening the map.
- Check for updates hourly while the app is running. Periodic checks use the existing cache and rate-limit handling, defer during command/copy/chat activity, and notify once per new version without interrupting gameplay with an install dialog. Click the tray notification or check manually to install.

## [1.7.0] - 2026-10-09

- Enable every map category by default except Hunting and Fishing, including saved zone display; preserve saved filter preferences.
- Replace the first-launch guide's opening page with a localized quick start using the actual settings, full-map and search keys, waypoint clicks and individual death-marker removal.

- Use verified, finalized clipboard publication for individual ASCII admin commands as well as spawn batches, avoiding false clipboard-change failures caused by Windows text-format synthesis.

- Right-click a death marker on the full map to remove that marker only, preserving other markers and unrelated navigation.

- Reduce language-switch UI work by disposing settings controls as complete trees and caching built-in map-name translations separately for each language.

- Fix a native dropdown crash when switching app languages by rebuilding settings after the selection notification completes.

- Add European Portuguese as a separate app language with independent UI text, system-language detection and saved preferences. Preserve Brazilian Portuguese and existing language values.
- Add offline translation drafts for all 2,328 spawn items and 136 catalogue headings in the remaining app languages. Expand French, Simplified Chinese, Turkish, Arabic, Brazilian Portuguese and Korean marker coverage, including generated labels and all 130 map categories. Native-speaker terminology approval remains pending; see `docs/LOCALIZATION-REVIEW.md`.
- Improve Arabic item-selector text direction and mixed ID presentation while preserving raw commands and selections during language changes. Measure modifier-label widths and extend catalogue, search and language-switching regressions across all thirteen languages.

## [1.6.24] - 2026-10-09

- Translate all 130 bundled map categories in German, Dutch, Russian, Argentine Spanish and Polish, including animals, fish, crops, traders and loot containers. Add German, Dutch, Russian and Polish coverage for the 120 existing named map locations and translate generated object labels while retaining settlement names and sector codes. Search accepts translated and English map object names; selected map objects refresh their display names when the language changes. Custom waypoint text remains unchanged.

- Add Polish to first-time setup, Settings, system-language detection and saved preferences. Translate all 604 UI strings, 16 map sections, map categories and named locations. Include Polish display names for all 2,328 bundled spawn items, translated item categories, subtypes, results and cart names. Search accepts Polish with or without accents, English names and canonical IDs. Open item selectors refresh on language changes while preserving selections, cart quantities, modifiers and command IDs. Weapon model codes, brands and player-authored names remain intact.

- Add Korean to first-time setup and Settings, system-language detection and saved preferences. Translate all 604 UI strings, 16 map sections, 48 categories and 120 named map locations with matching format arguments.

- Keep player and squad refreshes responsive by validating reports and saving/loading local snapshots in background tasks. Keep clipboard access and game input on the UI thread, and recheck clipboard ownership after validation.
- Build replacement player cards in short batches while the previous directory stays visible, then swap the completed view. Batch squad-card layout and asset-table redraws, restore layout in failure paths, and double-buffer player/profile windows to reduce incomplete painting.
- Verify UI message processing during refresh alongside the existing report, pagination, profile and map-marker regressions.

## [1.6.23] - 2026-10-08

- Replace per-player squad refresh loops with `#DumpAllSquadsInfoList true` and paginated `#ListFlags <page> true`. Full directory/profile refresh captures players, vehicles, all squads and every reported flag page; two flag pages need five commands regardless of population size.
- Parse bulk squad membership, Unicode names and ranks, paged flags and unowned flags. Derive online status from a fresh population report during full refresh; standalone bulk imports show unreported status instead of inventing it.
- Replace squad membership per server and commit a complete flag snapshot only after every page validates. Wrong, missing, duplicate or inconsistent pages preserve the previous complete flags. Manual flag-page imports merge safely, and older individual SquadInfo reports remain supported.
- Refresh profile identity, statistics and title after population capture; both clipboard import buttons accept the supported report formats. Add copy commands for bulk squads and flag page 1.
- Passed 161 admin-player checks, including supplied reports, a five-command two-page refresh, interrupted capture and complete flag transactions. Added five strings in all ten languages.

## [1.6.22] - 2026-10-08

- Stop timer-driven sidebar visibility and TopMost updates during the pending command focus handoff. The dispatcher explicitly hides the expanded admin palette after requesting SCUM focus, preserving expanded/collapsed state.
- Explicitly close the full-map context menu and release mouse capture before queued admin commands and map teleports.
- Map-originated commands now display the real failure popup even without a tool-window owner, and retain the actual failure reason in map status. Previously this path silently skipped the popup.

## [1.6.21] - 2026-10-08

- Request SCUM focus before hiding the initiating admin windows. Allow a bounded transient empty foreground during handoff and one pre-dispatch focus retry while MiniMap or that transient state remains foreground. Another application, held keys, chat/inventory and target validation still stop dispatch. Submitted commands are never retried.
- Display the actual localized command failure and diagnostic stop reason instead of replacing every failure with a generic held-key instruction.

## [1.6.20] - 2026-10-08

- Restore admin player/profile/cart windows through one foreground-aware path after command dispatch, including normal window state, topmost ordering, capture release and activation. Preserve the active child above its directory and do not steal focus after switching to another application.
- Hide the visible admin tool stack during dispatch instead of leaving a parent above SCUM. Do not restore the map while a command is running. Apply the shared restoration path to refresh, teleport and cart completion, including interrupted commands.

## [1.6.19] - 2026-10-08

- Sort player tiles and table rows by A–Z / Z–A, squad size, flag count or vehicle count, with ascending and descending count order. Search remains available; no numeric range filters are added. Counts use saved reports for the selected server, including shared squad flags.
- Add teleport, Steam profile and copy-information context menus across player cards, squad members, profile identity, vehicle/flag rows and admin map markers. Copy IDs, names, coordinates, details and commands; unavailable data stays disabled.
- Add right-click copy IDs, names and spawn commands to item results and cart entries, with add/edit/remove actions and preserved multi-selection. Clipboard writes are blocked while sending commands.
- Verified 132 player checks, 892 cart checks and all 599 strings in ten languages; inspected the compact player directory.

## [1.6.18] - 2026-10-08

### Changed

- Compact player directory and profile menus with smaller title bars, dark page navigation, styled scrolling and tighter spacing. Squad pages show one squad header and member cards instead of repeating every member in a text box. Profile actions follow the selected page; duplicate footer controls are hidden in tile view.
- Player cards show a clear name, identity, copied fame/bank/gold values and visible Teleport to player / Bring player here actions.
- Add the supplied Steam logo beside player IDs on directory cards, profile headers and squad cards. Clicking opens the validated Steam Community profile in the default browser.
- Retrieve public Steam usernames asynchronously with two concurrent requests, a timeout and per-session caching. Verify returned Steam IDs, reject unsafe XML, and retain SCUM's reported platform name when a lookup is unavailable. Character names and server ownership are unchanged.

### Validation

- Passed 124 player checks, including quick teleport targets, Steam link validation and public-name parsing. Inspected directory and squad previews, including the minimum profile window size. Diagnostic forms do not launch browsers or query Steam.

## [1.6.17] - 2026-10-08

### Fixed

- Automatically capture and import a fresh SCUM report after command submission even if Escape cleanup was interrupted or focus returned to MiniMap. Physical input still cancels further key sending; read-only capture retains clipboard freshness, SCUM ownership and report validation. Interrupted cleanup stops subsequent commands rather than resending.
- Keep player profiles above the player directory through explicit window ownership. Opening a profile no longer immediately rebuilds the directory underneath it.
- Allow up to fifteen seconds for a squad clipboard report to arrive, without resending the command. Population and vehicle refresh retain their existing timeouts; focus, physical-input and clipboard ownership checks remain active.
- Record command dispatch stages locally without command text or clipboard contents, so remaining game-specific failures can be diagnosed.

### Validation

- Passed 118 admin player checks, including owned profile windows, delayed clipboard replies, interrupted Escape and automatic squad import. Live SCUM verification remains pending.

## [1.6.16] - 2026-10-08

### Fixed

- Keep player profiles alive while SCUM command sending temporarily hides them. The previous modal dialog could finish and dispose the profile before its asynchronous squad reply was imported. Reopening a player reuses the profile and focuses the requested page.
- Include profile windows in map/popup protection and admin-disable handling. Hide profiles when changing servers and preserve the active server if a previous refresh finishes later.
- Show flags owned by known squad members in player profiles and tile counts, retaining the reported owner rather than assigning ownership to every member.

### Validation

- Reproduce the real squad-refresh button hiding its profile and receiving a delayed reply without sending live game input. Verify window survival, database import, rendered squad flags, profile reuse and the supplied Saints report's Steam IDs and spacing.

## [1.6.15] - 2026-10-08

### Added

- Refresh the player directory's population, vehicles and squad/flag information together. Squad reports are shared across their members to avoid duplicate queries. Individual profiles include a full refresh and separate vehicle/squad refresh controls.
- Add teleport context menus to player tiles, directory rows, profile identities, squad members, vehicles and flags. Right-click shown map markers for the corresponding teleport actions.
- Add an Admin tools pill toggle in the full-map navigation bar and Settings. Admin tools are disabled by default and the preference is saved.

### Fixed

- Capture and validate fresh game-owned SquadInfo clipboard replies for the requested player before saving profile information. Keep existing information when reports are unavailable and show incomplete refresh status.
- Resolve offline vehicle database-owner IDs only through matching, unambiguous flag-owner observations from the same server; aliases remain separate.
- Align profile page backgrounds, identity cards, summaries and context menus with the map theme. Asset teleports preserve reported XYZ coordinates.

### Validation

- Validate report capture, requested-player matching, offline ownership links, teleport coordinates, map hit testing and disabled-by-default admin controls with regressions. No live SCUM commands were submitted during checks.

## [1.6.14] - 2026-10-08

### Added

- Add Mila (German) and Isabel (Spanish Argentine) as selectable voice navigators, using navigation prompts extracted from the supplied recordings.
- Compose German distance cues as distance followed by action, and Spanish cues with the isolated “En” prefix. North-specific and location-placeholder examples are excluded from reusable guidance.

### Validation

- Check discovery and cue composition for all four bundled voices, rejection of missing turn clips, and decoding of the new audio clips.

## [1.6.13] - 2026-10-08

### Added

- Bundle Mira (Russian) as a selectable navigator, with distance, straight/left/right/keep/U-turn and arrival prompts extracted from the supplied ElevenLabs recording. Russian distance cues speak the distance followed by the action; the English voice retains its existing phrasing.
- Include the tile-based player profile system from the verified, unpublished v1.6.12 build: overview links, squad membership and linked member profiles, vehicle/flag imports, scoped SQLite storage, fresh game-owned vehicle refreshes and selected asset map markers.
- Translate the profile controls, statuses and explanations into all ten app languages.

### Fixed

- Include the bounded map-close settling fix for quick commands before chat opens, without automatically repeating command submissions.

### Validation

- Verify both bundled voice packs are discoverable and complete, Russian/English cue composition, and decoded MP3 durations. Run the complete build checks including profile parser/database/UI regressions without live game input.

## [1.6.12] - 2026-10-08

### Added

- Replace the default player table with a searchable tile directory and quick Overview, Vehicles, Flags and Squad links. Keep a table-view option for administration.
- Add full profile pages with copied player statistics, squad membership/ranks/status, links to other squad members' profiles, owned vehicle and flag locations, and multi-selection of asset snapshot markers.
- Import the current SCUM vehicle and SquadInfo/flag report formats into a separate per-server AppData SQLite profile database. Preserve vehicle aliases separately from ownership and leave offline database-only owners unresolved. Keep imported squad members available as profiles even before a population-list import.
- Refresh vehicle lists through one ListSpawnedVehicles command with a fresh SCUM-owned clipboard response; also support manual command copying and validated clipboard imports. Replace scoped snapshots atomically and retain unrelated server data.

### Fixed

- Give quick commands the same bounded, owned map-close settling check as cart commands before opening chat. Clear the map state only after the map key is accepted; never retry a submitted command automatically.
- Protect profile dialogs through the shared modal-input path and keep dynamic tile/squad buttons consistent with the map's dark theme. Clear asset markers on server changes.

### Validation

- Extend player checks with vehicle/flag/squad parsing, alias-versus-owner handling, SQLite persistence/isolation/atomicity, fresh clipboard capture, tile links, profile navigation, map selections and server changes. Use synthetic fixtures without live SCUM input.

## [1.6.11] - 2026-10-08

### Fixed

- Change the admin sidebar's topmost state only when visibility changes. Repeated timer updates must not raise the panel over its popup menus.
- Suspend the map window while player or cart tools are visible, block automatic map restoration over those tools, and restore the previous map only after the last tool hides or closes. Leave sidebar window positioning untouched while tools are open.
- Verify native window order across sidebar timer synchronization and map suspension/restoration through player-window Close, alongside server-selection checks.

## [1.6.10] - 2026-10-08

### Fixed

- Show the attached admin sidebar only while the full map is open. Hide it on returning to the corner minimap, including collapsed tabs and explicit settings requests; preserve the same controls and choices for reopening the full map.
- Allow full-map sidebar buttons to respond during coordinate-copy cleanup instead of discarding the first click. Cancel pending copying before opening settings, and allow Done and framed Close buttons to bypass unfinished field validation.
- Activate the player directory for normal user opens while keeping diagnostic windows inactive. Commit saved-server choices immediately, accept Enter after typing a server name, and retain explicit per-server separation before importing lists.

## [1.6.9] - 2026-10-08

### Fixed

- Apply shared modal input protection to settings, shortcut capture, colours, search, waypoint prompts, zone editors, admin command editors, update dialogs and error/confirmation messages. Release mouse confinement, pause tracking and shortcuts, hide map overlays and preserve nested dialog state until closing.
- Protect the cart's modifier, kit, replacement, clear-cart and legacy-import dialogs through the same interaction path. Restore the previously active tool above the map after a child dialog closes.
- Release mouse capture when opening the cart, player directory and map context menus. Keep attached admin controls hidden while either tool is visible and keep the player directory above the topmost map. Avoid using minimized settings as the owner of map-menu prompts.


## [1.6.8] - 2026-10-08

### Fixed

- Release mouse capture and cursor confinement while the saved-settings Yes/No prompt, first-time setup guide and copy-key reminder are open. Hide the map and attached admin controls, pause tracking and suppress shortcuts until the prompt closes, restoring those states even if opening fails.
- Open the saved-settings prompt without the minimized settings window as its owner, keeping the startup choice accessible.

## [1.6.7] - 2026-10-08

### Fixed

- Keep Add command, Item spawner / cart and Admin players buttons within matching ten-pixel side margins. Initialize their container at the correct width before anchoring controls, eliminating the negative margin that let buttons extend past the panel edge.
- Fit command cards to their actual available width, align edit/remove actions to the right, and preserve button and preview bounds after command refreshes, panel resizing and horizontal scrolling on narrow displays.
- Reflow command actions and teleport directions on narrow panels, wrap help and coordinate previews, and use horizontal scrolling only when the viewport is too small for the supported compact layout.

## [1.6.6] - 2026-10-08

### Added

- Add an admin player directory using SCUM's `#ListPlayers true` clipboard result, with character/platform names, stable platform IDs, coordinates, capture times and read-only fame/bank/gold information. Import an already copied list or request a fresh list through the configured chat controls; no server bridge is required.
- Save players and their last reported positions in `%LocalAppData%\ScumMiniMap\admin-players.db`. Select a named server before importing, isolate each server's population, update returning players by ID and retain missing players as history. Reject incomplete, malformed or duplicate results before changing saved data.
- Search the directory by either name or ID, teleport to a player or bring them to you, and optionally draw players from the latest snapshot on both map modes. Markers show coordinate age, turn gray after 60 seconds and disappear after five minutes. History entries remain searchable; positions are refreshed snapshots, not a continuous feed.
- Translate the player directory into all ten supported app languages. Require a fresh clipboard result from the original SCUM process for automatic refresh, stop on input/focus changes, and restore the previous clipboard only while the captured command/result still owns it.

### Changed

- Attach admin controls to both the compact minimap and expanded map. Collapse to a 28-pixel Admin tab; use its arrow or label to expand. Close, Escape and native window closing collapse the same controls instead of dismissing them. Preserve command sections and teleport choices between map modes.
- Follow map moves, resizes and monitor edges immediately, use available space on either side and preserve the map's size and position. Hide the attached controls with the map, input suppression or command transport, then restore the same instance without activation.
- Ignore the previous Settings-only persistent dismissal preference so older profiles retain an accessible attached tab. Settings and menu shortcuts expand that same panel.

## [1.6.5] - 2026-10-08

### Added

- Remove the current map's death markers directly from the map sidebar without clearing ordinary waypoints or zones.
- Browse a bundled SCUM Database item catalogue in a visible category tree with six groups and source categories/subcategories. Search by display name, spawn ID or subtype, including individual item variants. Build a quantity-based cart, review its commands and save or load reusable spawn kits.
- Include source-listed magazines, ammunition, attachments and adapters when searching for a weapon. Normalize ID punctuation and spacing, support combined searches such as `AK47 scope`, deduplicate shared parts and identify matching guns and possible adapter requirements. Bundle 3,882 explicit compatibility links from SCUM Database for offline searching.
- Send the spawn cart through the existing configured SCUM chat controls in one action. Pace commands, stop on input/focus/clipboard interference and retain only unsent entries after an interruption. Translate the selector and result messages in all ten languages.
- Select per-item Health, Uses, Dirtiness, Location, KeyCardSector, StackCount, Radiation and Weight overrides using checkboxes and value dropdowns. Offer numeric presets and all sixteen keycard sectors, retain custom numeric values, include validated modifiers in command previews and saved kits, and import legacy kits. Location accepts coordinates, copied SCUM location text or a Steam ID and preserves the required quoting.
- Add an opt-in, two-minute shortcut support capture with configured key events, hook installation errors, input gates, hook/polling dispatch, process integrity information and coordinate-response outcomes. It records no clipboard contents or screenshots.
- Run the support package in a unique test profile seeded with the player's current settings, preserving the installed app and any existing test profile. Collect the session logs into a ZIP for diagnosis.
- Offer installation from a newly downloaded standalone EXE when an older MiniMap is running, with an alternative `Update-MiniMap.cmd` launcher in the ZIP. Verify the release checksum, close only the identified MiniMap, replace its executable and restart it while preserving AppData.

### Changed

- Match the admin panel to the map sidebar and retain an explicitly opened panel in the background across map and focus changes. Restore and focus the existing panel when requested. Keep an explicitly closed panel dismissed until reopened from Settings.
- Store named spawn kits and the working cart together in an AppData SQLite database. Replace kit file pickers with a saved-kit list, retain ordered quantities and modifiers, migrate the previous cart once and support importing legacy TSV kits without removing their source files.
- Organize item search results into collapsible sections using source categories and subtypes, including ammunition calibres, scopes, sights, rails and suppressors. Show section counts, keep collapse state while filtering, offer expand/collapse-all controls and clear hidden selections before adding. Preserve multi-selection across open sections and full compatibility details.
- Refine the spawn cart layout with a wider browser, readable name/compatibility columns, selection counts, search reset and empty-result feedback, Ctrl+F search access, compact cart actions and command preview, and consistent dark styling. Translate the new controls in all ten languages.
- Request administrator rights when launching either the test or release executable. Verify the embedded elevation manifest during packaging and run the packaged self-check through an isolated STA reflection runner without launching the interactive app or requesting elevation during builds.
- Reduce the pause between spawn-cart commands from 250 ms to 60 ms while preserving chat-open, paste and key-release timing and interruption checks.
- Edit modifiers for multiple selected cart items at once. Show mixed values, apply only changed properties, preserve individual untouched modifiers and unselected rows, and validate the complete selection before committing it.
- Apply accepted updates automatically after verification, request elevation when needed, and allow a bounded force-close fallback for the exact verified MiniMap process if it does not exit normally. Cancelled elevation or failed verification leaves the previous app intact; failed replacement or restart restores the previous executable.

### Fixed

- Persist manual death-marker removal immediately and invalidate the map display. Ignore death-screen samples captured before a manual clear so an outstanding probe cannot recreate the removed markers.
- Allow a bounded wait for the original SCUM window to receive focus and for held keys to release before admin input. Display the configured chat key, show the reason when no cart command was sent, and preserve native input rejection details. Log admin gates and submission counts without recording commands or clipboard contents.
- Queue cart submission after the button's click event finishes. Validate active cart editors explicitly so automatic focus validation cannot suppress the Send handler, and log the click and any preparation step that blocks it.
- Stop timer-based inventory detection from cancelling an admin send during its own map/chat transitions. Check inventory once after map closure and before opening chat, retain physical-input cancellation, and preserve the specific reason when a send stops before pasting.
- Publish and verify cart command text eagerly under a clipboard lock, then verify ownership and all text formats after Windows' close-time synthesis to retain the final stable sequence. Allow a short wait for clipboard acquisition. Keep the expanded-map state until its closing key is accepted, and wait for the closing menu to disappear before opening chat. This prevents an early clipboard failure from leaving the game map open while MiniMap believes it has closed. Never repeat a map toggle or submitted command automatically.

### Upgrading to this release

Windows now requests administrator access when MiniMap starts so its input can reach an elevated SCUM process. For the first upgrade from an older unelevated version, download and run the new `SkynettMiniMap.exe` while the old MiniMap is running. Approve Windows' administrator prompt, then accept the offer to update the existing installation. The app verifies the release, closes the old MiniMap, replaces it and restarts it automatically. ZIP users can extract the package and run `Update-MiniMap.cmd`. Future accepted updates use the app's updater. SCUM stays running. Keep the existing AppData folder; settings, zones and waypoints are retained, and legacy spawn carts migrate to the kit database.

## [1.6.4] - 2026-10-05

### Added

- Show a floating Admin tab beside the expanded map's left edge. It starts horizontally collapsed on each map opening and expands to the left within the available space, with a gap between the panel and map. Commands and Directional teleport have separate expandable sections; Commands retains Add, Edit and Remove.
- Teleport up, down, left, right, forward or back by a distance in metres from the latest received coordinates. Horizontal directions follow the recorded facing direction; up/down change elevation. Review the clean `#Teleport X Y Z` preview before sending, and wait for a new coordinate sample after each submission.

### Changed

- Match the admin panel to the full-map sidebar with blue-black surfaces, compact text, rounded buttons, orange selections, flat command rows and a thin blue scrollbar. The panel hides with map closure, focus loss and Ctrl map interaction; Settings and the tray retain explicit access.

### Fixed

- Preserve the expanded map's original full-screen size and position when opening, expanding, collapsing or closing the admin panel. Fit the panel into the available left margin and hide the attached tab when there is insufficient space.

## [1.6.3] - 2026-10-04

### Changed

- Expand Settings, the SCUM/MiniMap rebinding wizard and first-launch setup to configure all twelve app actions: Settings, Add waypoint, Search, Show/hide map, Zoom in, Zoom out, Add death marker, Reset zoom, Clear waypoint, Zone Creator Wizard, Getting Started Guide and Admin commands.
- Use one control catalogue for physical-key capture, collision checks, persistence, default reset and shortcut dispatch. Game bindings must match SCUM; app actions use a single physical key and can be unbound. Preserve existing saved shortcuts and default the five additional tool actions to unbound.
- Keep wizard changes pending until Save or setup completion, validating and applying SCUM and app bindings together. Cancelling leaves the previous controls intact.
- Apply zoom shortcuts to the current compact or expanded map, and route the additional tool shortcuts through the same actions as their buttons and menus. Update shortcut hints to follow configured bindings, including overlay visibility and death markers.
- Translate the complete controls UI and guidance in all ten supported languages, and document every app action, default, unbinding and reset behavior.

### Fixed

- Stop watching old fixed shortcuts after rebinding, prevent hook/polling duplicate presses, and discard queued shortcuts when bindings change. Keep capture feedback visible while scrolling the complete wizard.
- Keep expanded-map zoom responsive while a cancelled coordinate-copy operation finishes releasing its keys. Clearing navigation immediately stops its voice guidance.

## [1.6.2] - 2026-10-03

### Fixed

- Dispatch admin dropdown commands after the native menu closes so it releases focus and mouse capture before sending. Block direct location-copy preparation and shortcut dispatch while an admin command is active.
- Record an admin request when Enter is dispatched, including when input or key-release failure interrupts the following cleanup. This prevents the next toggle from repeating the value SCUM may already have received.
- Show UNKNOWN for admin commands on each app launch and provide explicit ON/OFF actions in the dropdown and panel. Panel toggles use the current last-submitted request across both interfaces; cancelled sends preserve that value. These values do not confirm SCUM's live state.
- Normalize saved boolean commands containing a trailing true/false value before assembling a new request, preventing duplicate values from keeping a command enabled. Preserve optional arguments and non-boolean command text.

## [1.6.1] - 2026-10-03

### Added

- Death markers display relative age, such as Death 12m ago, including markers saved by earlier versions. Returning within 25 metres removes the marker and its active navigation after tracking has first seen the player at least 50 metres away.

- Full-map right-click menu offers Admin commands > Teleport here. It converts the clicked map location into SCUM X/Y coordinates and submits #Teleport through the existing chat sender, using Z=0 because map terrain height is unavailable.

- Automatic death markers recognise the red heading and three stacked respawn buttons without reading text or requiring calibration. A complete layout match immediately saves the last known coordinates. Fourteen consecutive misses (about ten seconds) are required to rearm detection. The detector supports changed text and excludes unrelated right-side map content from the button checks.
- Down arrow saves the last received location as a persistent tombstone waypoint. Place it before respawning; navigate to or delete it through the waypoint list. Chat, inventory, focus and binding conflicts retain priority for the manual shortcut.

### Fixed

- Death detection retains the last known location when death or menus pause coordinate tracking for more than 30 seconds. Missing coordinates remain missing rather than adopting a later respawn location.
- Added bounded death-detection diagnostics for blocked probes, unavailable captures and saved/skipped/failed markers, including location age without coordinates or screenshots.

## [1.6.0] - 2026-10-02

### Fixed
- Reduced admin-command focus and chat delays, with a held-key check in place of the location-copy mouse cooldown. Commands submit with Enter, then send Escape to dismiss chat; interrupted cleanup retains chat protection and distinguishes an already submitted command.
- Chat/map keys immediately after game focus returns now validate the foreground window at the physical event. Chat-session changes invalidate queued map shortcuts, preventing an old M press from firing after chat opens and closes.
- Admin-injected chat keys no longer enter the polling fallback's physical chat state.

### Added
- Command editor fields for Label, Command, Is boolean?, optional Quantity and optional Extra strings, with an assembled-command preview. Boolean entries toggle true/false; other entries run once. Optional arguments and boolean settings persist per command, and earlier saved toggles remain compatible.
- Full-map Admin dropdown in the right-click menu and sidebar Tools section, with single On/Off toggles sending true/false and an Edit commands entry. Existing paired command buttons migrate to single toggles; displayed values are last submitted requests, not confirmed game state.
- Admin command panel accessible from Settings and the tray menu, with boolean presets for God mode, player information and nameplates. Sends the displayed command through SCUM's configured chat key, clipboard paste, Enter and Escape; SCUM permissions and command results remain authoritative.
- Admin panel appears above the game on the overlay's monitor and restores from minimization when reopened.
- Add, edit and remove named command buttons, saved per user in `admin-commands.tsv`. Commands are limited to one line starting with `#`.
- Admin sending pauses location copying and map shortcuts, closes the expanded map before opening chat, cancels further key presses after physical input or focus changes, and restores the clipboard only while it still owns it. Interrupted chat remains protected until explicitly closed.

## [1.5.5] - 2026-10-01

### Added
- For admin players, hold either Ctrl key while the expanded map is open to temporarily hide MiniMap and interact directly with SCUM's map, so admins can select players and use SCUM teleport actions. Release Ctrl to restore the overlay when no map click was completed.
- Complete a Ctrl-left-click on the exposed map to collapse MiniMap to its compact view and clear stale chat, inventory and pending-copy locks. Cleanup follows the click gesture; MiniMap does not receive a confirmed teleport event from SCUM. Newly opened chat remains protected.
- Retain each map image beside its own `zones.tsv` and `customwaypoints.tsv` in `maps/<map-id>/`. Keep successful imports in separate subfolders containing the original image/file, map-coordinate TSV, source-coordinate TSV and detection report where applicable.

### Fixed
- Preserve measured screenshot zone boundaries instead of forcing imperfect circular detections into oversized enclosing rectangles. Smooth confidently circular outlines using fitted boundary pixels, retain other measured outlines and reduce aggressive green-mask merging.
- Offer layer naming on every screenshot import, including the first import into an empty zone editor. Focus and select the proposed name for editing; disable append/replace when no zones exist.
- Keep repeated import filenames and layer names from overwriting earlier source images or TSVs; failed archives leave no partial import folder.
- Ignore injected Ctrl from automatic location copying when entering the admin map interaction mode.
- Cancel overlay dragging and context menus during direct game-map interaction, preserve intentional overlay hiding, and restore visibility correctly after focus changes.
- Isolate history regression fixtures from live coordinates already present on the clipboard.

### Compatibility
- Existing saved key bindings and annotations are retained. Previously imported zones need reimporting to use the corrected outline detection.
- Includes the v1.5.4 community keyboard illustration, setup cleanup and all earlier map-key, focus, dragging and tracking fixes.

## [1.5.4] - 2026-10-01

### Added
- Display the community-supplied keyboard illustration in the key binding setup guide and Copy Location reminder, showing the NumPad divide key highlighted in green and the main keyboard slash crossed out.
- Include the original keyboard illustration in the complete release archive and setup documentation.

### Changed
- Dispose setup slide controls and their image resources when navigating between pages.
- Retain all v1.5.3 map-key, focus, dragging and tracking fixes, alongside existing saved key bindings.

## [1.5.3] - 2026-09-29

### Fixed
- Let the configured map key reach SCUM so its own map opens underneath the overlay. Keep game keyboard focus while the expanded overlay accepts mouse input, and retain map state across Alt-Tab.
- Drag the compact map with explicit mouse capture while Settings is open. Hovering no longer opens a menu over the drag target; use right-click for the desktop context menu.
- Includes the v1.5.2 fix for false inventory detection blocking player tracking and the map key, plus desktop dragging/resizing and gameplay click-through.

### Setup and compatibility
- **NumPad / (number-pad divide), without a modifier, is the default Copy Location key for new installations. SCUM's Copy Location binding MUST match MiniMap.** Existing saved bindings are retained; configure both applications when changing keys.
- Fixed the interaction with MusicalScumbag by moving that application's auto-walk shortcut from NumPad / to F10. MusicalScumbag users need its corrected build as well; MiniMap alone cannot update the other application's hotkeys.
- Includes the earlier localisation, key-capture/reset consistency, and obsolete-code/settings cleanup from v1.5.1.

## [1.5.2] - 2026-09-29

### Fixed
- Restore compact minimap dragging and resizing when SCUM is not focused, while retaining click-through during gameplay.
- Require a visible cursor before detecting inventory navigation highlights, preventing bright gameplay scenery from blocking position tracking and the map shortcut.

## [1.5.1] - 2026-09-28

### Changed
- Removed the nonfunctional Show player elevation setting and its unused persistence/cache state. Localised the full-map history toggles using the same strings as Settings.
- Removed obsolete water-transit rendering and route fields, unused input wrappers, redundant key-wizard state and the unused copy-key screenshot resource.
- Consolidated physical-key names, modifier validation, conflict detection and copy-key invocation across setup, Settings and regression checks.
- Moved reminder, voice and copy-binding translations into the main localisation catalogue. Completed zone-layer, shortcut, history and update-reset translations in all ten languages.
- Updated help and sidebar hints for configured shortcuts and per-map annotation storage. Added translation completeness and placeholder checks to the shared build checks, alongside bridge and water-avoidance regressions.

### Fixed
- Clear stale physical scan codes when reloading older settings or resetting setup bindings; retain the previous binding when a capture attempt fails.
- Reject conflicting setup bindings before saving, while allowing navigation back to correct them.
- Use one mouse-passthrough policy during both overlay handle creation and subsequent updates.

## [1.5.0] - 2026-09-28

This release consolidates the complete 1.4.x development line, from 1.4.0 through 1.4.103. The detailed version-by-version history remains below.

### Added
- Configurable SCUM map, chat and coordinate-copy bindings, plus MiniMap Settings, Add waypoint and Search shortcuts. Captured physical scan codes make bindings work across keyboard layouts; older virtual-key-only settings remain supported.
- A layout-independent NumPad Divide default for coordinate copying, with setup guidance for keyboards without a number pad.
- Optional voice navigation with selectable voice packs, volume and preview; route-based distance and turn cues, wrong-way detection and recalculation guidance.
- Custom waypoint and zone tools, faction/custom zone layers, map import and per-custom-map `zones.tsv` and `customwaypoints.tsv` sidecars.
- Route-history controls to clear the trail and set its visible duration from 1 to 240 minutes.
- Destination-bearing indicators, player marker and heading-cone color controls, and expanded multilingual support for ten application languages.

### Changed
- Rebuilt map rendering around on-demand tiled assets, cached terrain, reusable drawing buffers and visible-area culling to reduce memory use and stutter.
- Expanded routing across bridges and islands, added water-aware routing and improved road graph healing, snapping and route progress tracking.
- Improved location sampling responsiveness, position smoothing, auto-zoom, and voice playback scheduling.
- Refreshed the Settings, onboarding and key-rebinding interfaces, with persistent taskbar access and update/reset guidance.
- Hardened updater version checks, downloaded-file integrity checks, installation rollback and release-package verification.

### Fixed
- Protect chat typing, Tab channel changes, inventory entry fields and other game UI input from MiniMap shortcuts and coordinate-copy injection; keep the NumPad Divide copy binding from being mistaken for slash-to-open-chat.
- Match keyboard shortcuts by physical key position across localized layouts, and recover from missed key-up events or dropped keyboard hooks.
- Keep full-map mouse input usable while returning focus to SCUM when the map closes; keep the compact minimap mouse-transparent.
- Correct map rendering seams and clipping, route progress near crossing/parallel roads, waypoint dialog focus, zone editing and settings persistence.
- Prevent false update prompts, startup reset loops, stale UI state, repeated route announcements and several rendering/audio/resource leaks.

## [1.4.103] - 2026-09-27

### Fixed
- Keep the compact minimap mouse-transparent so moving the cursor over it does not move or aim the player in SCUM; the expanded interactive map still accepts mouse input.
- Apply the inventory UI input lock to the M/full-map shortcut as well as coordinate sampling, preventing accidental map toggles while typing in inventory search fields.

## [1.4.102] - 2026-09-27

### Changed
- Store zone polygons and custom waypoints in separate per-map sidecars, keyed to each custom map image so switching custom textures keeps annotations isolated.

### Fixed
- Migrate existing `zones.tsv` annotations to the active map once while retaining the original file as a backup.

## [1.4.101] - 2026-09-27

### Fixed
- Detect the selected SCUM navigation tab by its visual highlight instead of its translated label, pausing coordinate sampling and MiniMap shortcut handling while game UI input is active.
- Preserve SCUM text-entry input while preventing MiniMap shortcuts from firing over the inventory interface.

## [1.4.100] - 2026-09-27

### Added
- Clear route history from Settings and choose how long the trail remains visible (1–240 minutes, default 30). History preferences are saved per user.
- Configurable Settings, Add waypoint and Search shortcuts with direct key capture for compact and number-pad keyboards. Home, Insert and Delete remain the defaults.

### Fixed
- Prevent typing after Alt-Tab from opening a false chat gate that disables MiniMap shortcuts.
- Preserve chat ownership through typing, Tab channel changes, and Escape/Enter closure. Suppress MiniMap-owned key-down and key-up events so SCUM does not also act on shortcut keys.
- Ignore injected copy keys in chat-state polling, and let UI shortcuts work when the mouse hook is unavailable.

## [1.4.99] - 2026-09-25

### Fixed
- Copy Location now resolves the active SCUM keyboard layout and supports capturing the physical key, including Brazilian ABNT2 layouts.
- Improved guidance when SCUM does not return coordinates after a copy-key attempt.

## [1.4.98] - 2026-09-25

### Changed
- Cached location history paths, scaled map tiles and POI filter state to reduce repeated drawing and allocation.
- Reduced full-map drag rendering work while keeping the settled map sharp.
- Reduced duplicate focus checks and slowed idle UI polling when neither SCUM nor MiniMap is focused.
- Reused route drawing buffers and limited terrain drawing to the visible map area.

### Fixed
- Tile joins remain seamless with the cached map rendering path.

## [1.4.97] - 2026-09-25

### Fixed
- Location history age labels appear at roughly 30-second intervals along the trail and update in 30-second steps, reducing clutter and redraw work.

## [1.4.96] - 2026-09-24

### Added
- Update startup prompt that offers to clear saved settings and run the first-time installer again.
- Red default player marker and focus cone.
- Compressed SCUM controls reference image in the coordinate-copy reminder.

### Fixed
- Settings version tracking prevents the update reset prompt from repeating after a user makes a choice.

## [1.4.95] - 2026-09-24

### Added
- A coordinate-copy key reminder in all ten app languages. It appears at startup until the user selects "Do not show again" and confirms.

### Changed
- The bundled map loads visible tiles on demand, reducing map startup memory use. The package no longer embeds a second, full-resolution copy of the map.
- Tile borders overlap during rendering to prevent visible seams on the minimap and full map.

### Fixed
- Voice guidance keeps route progress stable where roads cross or run close together, and avoids false off-route recalculation near parallel route sections.

## [1.4.93] - 2026-09-23

### Fixed
- Hotfix for gameplay stuttering caused by foreground-process lookup work in the synchronous keyboard hook.
- Existing v1.4.92 installations can now detect and install this corrected build through the normal updater.

## [1.4.92] - 2026-09-23

### Fixed
- Hotfix: automatic coordinate copying stays paused while typing in SCUM chat, preventing repeated backslash characters in the chat box.
- Keyboard-hook and fallback-polling chat detection now share key transitions, preventing an older Enter or Escape press from clearing a newly opened chat session.
- Verified with regression tests for default and custom chat bindings, repeated sampling attempts, and reopening chat; the reporting user confirmed the fix in game.

## [1.4.91] - 2026-09-23

### Added
- Water mask routing checks and a localized road-route-unavailable voice announcement.
- Brazilian Portuguese as the tenth supported application language.

### Changed
- Removed misleading straight-line water-crossing fallback routes.

### Fixed
- Backslash key labels in settings and the startup guide.

## [1.4.9] - 2026-09-21

### Added
- Destination-bearing arrow on the minimap edge, with a glowing arc for circular maps. Uses the selected route colour and follows the final endpoint independently of voice navigation.

### Fixed
- Home restores and foregrounds Settings instead of toggling it closed; it also works when Settings is already open behind the game. Escape, Done and the close button still minimize Settings.
- Allow coordinate sampling while the full map's mouse cursor is visible, retaining chat, focus and physical-input protections. Player position and heading continue updating over cached map terrain.
- Align the circular map mask and destination indicator with the map area when the status bar is above or below; retain circular clipping when edge fading is disabled at full opacity.

## [1.4.8] - 2026-09-21

### New copy-key default
- New installations and the setup guide's key reset use **backslash (`\`) without a modifier**. Bind SCUM's **Copy location** action to the same key manually; the app does not change SCUM settings. Keyboard layouts differ: use the key capture controls to match your binding, or choose another unused single key.
- Existing saved bindings are preserved. To switch from Ctrl+C, change both SCUM and MiniMap and select **Single key without modifier**. Ctrl+C remains supported with a minimum one-second interval; a dedicated single key avoids injecting Ctrl during gameplay.

### Optional voice navigation — work in progress
- Disabled by default. Enable it in Settings, choose a voice, preview it and adjust volume. Includes **Lyan (Female US)** and supports additional voice packs.
- Distance and turn instructions use the supplied 12 clips. Junction-based turn prompts, wrong-way detection and rerouting are included, but accuracy and timing still need gameplay testing; use the map and road signs to check directions.
- Removed ambiguous keep-left/right prompts from current guidance. Route connector lines are included in off-route checks; ordinary route refreshes no longer interrupt a phrase after “In”.
- Recalculation is shown on screen. The bundled voice has no spoken recalculating clip; future packs can optionally provide one.

### Responsiveness and input
- Single-key tracking requests updates every 250 ms by default. Existing one-second preferences upgrade once; slower custom intervals remain. Modifier bindings retain their one-second minimum.
- Vision cone and heading apply the latest received sample immediately; shorter position smoothing and cached terrain reduce rendering work.
- Removed blocking clipboard retries and repeated full clipboard snapshots from the update loop. Single-key response waits and retry pauses are shorter, and audio playback runs on its own thread.
- Improved injected-key cleanup and chat protection for T, Tab, Enter and Esc. Single-key copying continues while scrolling; modifier copying retains extra input guards.
- Recover keyboard hooks and stale held-key state to address the full-map shortcut becoming unresponsive during long sessions.
- Keep an interactive taskbar icon; click it to reopen Settings.
- Actual update speed still depends on SCUM providing coordinates. These changes do not guarantee uninterrupted tracking or eliminate all gameplay conflicts with Ctrl+C.

## [1.4.7] - 2026-09-20

### Changed
- New installations start at 240 × 240, with a move-and-resize prompt in the setup guide.
- Preserve compact minimap size and position when opening, saving, or configuring the full map.
- Removed unused hunting-legend and legacy category settings, including the obsolete fuel toggle. POI categories remain controlled by the POI filters.
- Removed 51 unused UI string keys across all nine languages and corrected custom-zone help, POI filter labels, and deletion wording.
- Refresh settings from current sidebar state when reopened; keep automatic zoom bounds and their controls synchronised.
- Retained legacy coordinate-interval and player-colour migration aliases.
- Repaired reset-map messages and refreshed first-launch guidance in all nine languages.

## [1.4.6] - 2026-09-19

### Fixed
- **Auto-Updater Version Normalization**: Normalized the application's runtime System.Version to four components (X.Y.Z.0), preventing the currently installed release from incorrectly treating the same published version as a newer update.
- **Release Verification Consistency**: Kept application, assembly, manifest, and live GitHub updater version comparisons aligned under one release version source.

## [1.4.5] - 2026-09-19

### Changed
- **Application Architecture Refactor**: Split the large MiniMap implementation into dedicated startup, native input, position, map canvas, settings, and diagnostics source files while preserving existing runtime behaviour.
- **MapWindow Partial-Class Structure**: Converted MapWindow into a partial class so major application subsystems can be maintained independently without changing user-facing behaviour.
- **Build & Release Hardening**: Improved repository-relative build output handling and removed obsolete build switches and redundant startup tooling.
- **Source & Project Cleanup**: Removed obsolete scripts, dead helper methods, unused rendering code, stale development artifacts, and redundant theme values while retaining required compatibility and migration paths.
- **Regression Test Organisation**: Consolidated diagnostic and self-test code into a dedicated subsystem while retaining updater, input, routing, rendering, settings, and audit regression coverage.

### Fixed
- **Habitat Rendering Culling**: Corrected vertical viewport culling so habitat geometry is tested against the proper visible screen bounds.
- **Waypoint Focus Regression Test**: Corrected the test path for the internal native input bridge following the source-code restructuring.

## [1.4.4] - 2026-09-18

### Added
- **Multi-Layer Custom Map Zones & Sidebar Management**: Expanded the full-screen map sidebar "Custom Map Zones" section into an interactive accordion container displaying all loaded custom zone layers. Each layer features an independent state switch pill and zone count badge (e.g., `[ON] FactionMap [51]`), enabling players to toggle individual layers on or off while maintaining global master control.
- **Dynamic Live Layer Synchronization**: Integrated write-timestamp polling (`lastZonesFileWriteTimeUtc`) that automatically detects external edits to `zones.tsv` and reloads the map layers and sidebar in real time upon opening the full map without requiring an application restart.
- **High-Contrast Selected Zone Highlighting**: Upgraded ZoneEditor selection outlines with a high-contrast dual-layer border (4.5px backing + 2.5px theme accent), providing instant visual clarity against complex terrain and overlapping circular zones.
- **Full-Map Faction Label Visibility**: Added Faction and Custom zone categories to major landmark LOD filters in `ZoneStore.Draw`, ensuring zone names and points of interest remain clearly legible at high zoom distances.
- **System Tray Manual Map Toggle**: Added an explicit manual full-map toggle option to the system tray context menu for direct access regardless of hardware hook state.

### Changed
- **Configurable Coordinate Copy Key (With / Without Modifier)**: Expanded the Key Rebinding Wizard in Settings with a dedicated "Single key without modifier" mode. Players can now configure coordinate telemetry copying either as a combination chord (e.g., `Ctrl+C`, `Alt+C`, `Shift+Key`) or as a standalone single key without requiring any modifier key (e.g., dedicated function or keypad keys). Automatic conflict detection ensures standalone coordinate keys cannot conflict with configured Map or Chat keys.
- **In-Game Keybinding & Chat Guard Overhaul**: Resolved full-screen map activation (`M` key) race condition where typing-activity heuristics (`Native.UserTypingOrActive`) falsely suppressed map toggling. Upgraded `ChatState` with hook-level chat lifecycle tracking: Enter and Escape close active chat, `/` or configured chat key opens tracking, and keypresses continuously refresh the active session to prevent chat timeout mid-sentence. Re-enabled fallback key polling in `Tick()` to ensure responsive activation even under heavy game load.
- **Automated Update Engine & Deployment Verification**: Hardened GitHub release update checks against the official `update.txt` manifest with SHA-256 pre-download validation. Enforced strict version increment comparison (`release.Version > CurrentVersion`) preventing false downgrade prompts on development builds. Implemented rate-limiting detection and exponential backoff retry handling (`UpdateRetryException`).
- **Performance & Smoothness Sweep**: Eliminated jitter and micro-stutters during active coordinate sampling chords. Stabilized player Cone of Vision redraws and HUD telemetry ticker scrolling. Added visible clip bounds culling for zones, habitats, and markers to eliminate off-screen render overhead. Replaced scanline copying with bulk buffer memory transfers in overlay fade transitions.

### Fixed
- **Faction War Zone Detection Engine Overhaul**: Calibrated circular template matching and non-maximum suppression (`1.45 * min(rad, orad)`) in `detect_zones.py`, achieving 100% detection accuracy on all 51 white circular zones across 1024x1024 and 2048x2048 map imports with zero mountain-snow or urban false positives.
- **Authoritative Canonical POI Mapping**: Embedded canonical landmark POI names across all 19 sectors, eliminating seasonal event naming collisions (e.g., "Halloween House" corrected to "D1 Farm").
- **Sidebar Custom Layer Enumeration**: Removed restrictive `Category == Custom` filters in `MiniMap.cs` layer collection, ensuring zones classified as `Faction`, `Bunker`, or other categories are properly indexed under their assigned layer and counted in the sidebar badge.
- **ZoneEditor Polygon Render Flag**: Resolved a bug in `ZoneEditor.DrawDetected` where `showPolygons` was passed as `false`, restoring solid fills and perimeter borders for all circular and polygonal zones.
- **Windows Alt-Tab Task Switcher Deadlock**: Implemented low-level emergency modifier key release (`Ctrl`, `Alt`, `Tab`, `Win`) inside key hook handlers and added 500ms focus shielding to prevent full-screen overlay interference with the Windows DWM task switcher.
- **Continuous Player Coordinate Sampling**: Restored continuous location tracking by decoupling modifier key state validation in coordinate copy scheduling, preventing tracking halts during complex key combinations.

## [1.4.3] - 2026-09-17

### Added
- **Full Bridge Traversal & Island Routing**: Overhauled the GPS routing engine to navigate seamlessly across bridges. Embedded high-precision physical bridge curves and abutment connections for the East Suspension Bridge (A0 to Z0), West Highway Bridge (A3 to Z3 Rogoznica), Central Diagonal Railway Bridge (A2 to Z2), Central-East Highway Bridge (A1 to Z1), and C2 Dam Crest Crossing.
- **Strict Land/Bridge Routing & Water Avoidance**: Enhanced pathfinding prioritizing continuous road and bridge traversal across the entire mainland and southern islands. Nautical water transit is strictly reserved as an unavoidable fallback for isolated offshore islands lacking physical crossings.
- **Multi-Modal Island Transit Engine**: Added intelligent multi-modal routing for offshore islands without physical bridges, routing along roads to the optimal coastal departure point, indicating nautical water transit across the channel, and continuing along roads from the landing dock to the destination.

### Changed
- **Diagonal Railway Bridge Geometry Correction**: Realigned the central diagonal railway bridge to exact surveyed mainland and southern island abutments with true straight deck curve geometry.
- **Zero-Allocation Epoch-Indexed A* Algorithm**: Replaced heap-allocated dictionary lookups with flat primitive arrays and an epoch-based O(1) state reset mechanism, eliminating garbage-collection overhead and reducing full-map pathfinding query latency to under 1 millisecond.
- **Two-Pass Topological Micro-Gap Healing**: Implemented dual-pass graph analysis (standard <= 35m, cross-component <= 65m) dynamically unifying 96.2% of all road network nodes into a continuous navigable graph.
- **Multi-Candidate Snapping & Direct Walk Optimization**: Upgraded road snapping to evaluate up to 8 nearest candidates with guaranteed main-component representation. Added smart direct-walk fallback when direct walking distance is significantly shorter than an off-road detour.

## [1.4.2-HOTFIX] - 2026-09-17

### Fixed
- **Zone Importer Base Map Preparation**: Resolved `FileNotFoundError: [Errno 2] No such file or directory: '...reference.png'` in automatic zone detection by generating the base map reference image from embedded assembly resources or local map files prior to launching Python `detect_zones.py`.
- **Settings Menu Layout & Usability**: All configuration sections now default to expanded for instant visibility of all minimap overlay options. Added a permanent bottom-docked action footer for immediate access to telemetry, `Open Data Folder`, and `Done` buttons.
- **WinForms Handle & GDI Exhaustion**: Eliminated GDI font handle leaks and USER object accumulation across repeated settings panel rebuilds and tactical section header rendering.
- **Embedded Zone Detection Script Fallback**: Added candidate path search and embedded assembly manifest extraction for `detect_zones.py` when running unbundled or standalone binaries.

## [1.4.2] - 2026-09-17

### Fixed
- **Add Waypoint Dialog Stability & Focus**: Resolved a `Win32Exception: Error creating window handle` crash and focus unresponsiveness when opening the custom waypoint prompt via the `Insert` shortcut or the full-map right-click context menu. Releasing Win32 mouse capture, resetting cursor clipping, marshalling dialog invocation past `WM_TIMER` dispatch, and setting the title bar close button `TabStop = false` ensures the name input field is immediately activated, selected, and focused with an I-beam cursor.
- **Auto-Update Downgrade Prompt**: Fixed false-positive update notifications on local and development builds by removing the same-version SHA-256 mismatch comparison in `CheckForUpdates`, ensuring update alerts only trigger when a strictly newer release version is available on GitHub (`release.Version > CurrentVersion`).

## [1.4.1] - 2026-09-17

### Added
- **Global Multilingual Localization Expansion**: Added complete native translations for 7 new languages: **French** (`fr`), **German** (`de`), **Dutch** (`nl`), **Russian** (`ru`), **Chinese (Simplified)** (`zh-CN`), **Turkish** (`tr`), and **Arabic** (`ar`), expanding total language support to 9 languages alongside English and Argentine Spanish.
- **Dynamic Welcome & Startup Guide Language Integration**: Integrated all 9 languages into the `StartupGuideDialog` onboarding welcome screen and Settings panel `TacticalComboBox` with instant, zero-restart live translation switching across all slides, tabs, and hardware dialogs.
- **Full UI & POI Coverage**: Comprehensive localization across all 335 interface strings, hotkey guidance, HUD telemetry notes, keybinding wizard, POI categories, and section titles.

### Fixed
- **Zone Editor Launch Stability**: Resolved a Win32 window handle creation exception when opening the Zone Creator Wizard from the full-map sidebar overlay by safely releasing mouse capture, deferring modal invocation past the mouse-down dispatch cycle, and ensuring screen-centered dialog hierarchy.

## [1.4.0] - 2026-09-17

### Added
- **Customizable Player Heading Cone & Position Dot Color**: Users can now customize the color of their heading vision cone and player dot in Settings or the overlay context menu, with real-time saving and configuration persistence.
- **Tactical Section Headers & Dropdown Controls**: Built-in `TacticalSectionHeader` with interactive amber indicator bars and vector chevrons, paired with custom dark-themed `TacticalComboBox` controls.
- **Contextual Settlement & Sector Intelligence Engine**: Intelligently names POIs based on spatial proximity to 61 settlements, bunker sector codes, and natural singularized landmark labels.

### Changed
- **Purged All Blue Palette Elements**: Completely redesigned `OverlayTheme` to authentic military tactical carbon (`#0C0C0C`), matte graphite plates, milled bronze-steel borders (`#32302C`), and high-contrast survival hazard amber (`#FF9F1C`).
- **Tactical Dialog Redesign**: Converted "Save Waypoint" and "Remove Waypoint" prompts from standard OS windows into frameless tactical hardware interfaces with custom buttons, fields, and accent headers.
- **Settings Menu Visual Overhaul**: Eliminated native white scrollbars and cramped layouts with clean collapsible sections and dark explorer scroll containers.
- **Navigation Pill Geometry & Illumination**: Re-aligned the circular minimap navigation pill 3px lower flush against the bottom bezel and added reactive route-color illumination when actively routing.
- **In-Game Chat Channel Cycling & Map Protection**: Fixed an issue where cycling chat channels with Tab unlatched the chat-paused gate and caused typing to inadvertently open the full map. ChatState now treats Tab and regular keystrokes as active session extensions while open, and closing full-map mode when chat opens preserves the active chat pause state rather than resetting it.
- **Stabilized Map & Player Motion**: Resolved map and player wobble, jitter, and desync across all modes. In minimap mode, the player marker and feeder origin are mathematically locked to the exact geometric center, while the background map moves smoothly without 0.25-pixel staircasing. MapMotion duration now smoothly spans the full 1-second sampling interval instead of stopping dead for 500ms, stationary deadbands suppress idle floating-point noise, and auto-zoom is gated to vehicle speeds (> 18 km/h) to eliminate scale pumping on foot.
- **Smooth Ping-Pong Location Ticker**: Overhauled infobar text scrolling for locations that exceed the banner width. Replaced sudden edge wrapping with continuous sinusoidal ease-in-out bouncing (scrolling to the end, pausing, and smoothly gliding back to the start) paired with subpixel anti-aliased text rendering to eliminate integer pixel snapping.
- **Ticker Perpetual Reset & Render Cadence Fix**: Isolated dynamic distance and ETA counter digits using base semantic keys (`GetScrollBaseKey`) so periodic 1-second GPS coordinate polls do not reset the infobar marquee cycle back to start. Refined render timer pacing to 50ms (20 FPS) and relaxed terrain background caching granularity to 0.125px (`Round(left * 8)`) to eliminate UI-thread message pump starvation during movement.

## [1.3.18] - 2026-09-16

### Changed
- Automated build packaging update.
- Performance refinements and maintenance release.

## [1.3.17] - 2026-09-16

### Changed
- Automated build packaging update.
- Performance refinements and maintenance release.

## [1.3.16] - 2026-09-16

### Changed
- Automated build packaging update.
- Performance refinements and maintenance release.

## [1.3.15] - 2026-09-16

### Changed
- Automated build packaging update.
- Performance refinements and maintenance release.

## [1.7.0] - 2026-10-09

### Added
- **Full-Map Waypoint Action**: Full-map right-click options can now save a named custom waypoint at the clicked map location using the existing persistent cyan-marker workflow.
- **SCUM Key Rebinding Wizard**: Settings can capture non-default SCUM Map and Chat bindings and persist them for full-map toggling and chat-safe tracking.
- **Complete SCUM Binding Capture**: The rebinding wizard now captures Map, Chat, and the coordinate-copy modifier/key, removing the hard-coded Ctrl+C conflict for custom free-look and other bindings.
- **Zone Editor Stability**: Full-map and settings launches now share guarded editor startup, with malformed saved zone entries normalized instead of causing an unhandled exception.

### Changed
- **Infobar Layout**: Removed the `AUTO | Xs ago` status tag and added clipped horizontal scrolling for location strings that exceed the infobar width.

## [1.3.14] - 2026-09-15

### Changed
- **Reliable In-Game Hotkeys**: Routed global hotkey callbacks safely through the application UI thread and added one-shot fallback detection for settings, overlay visibility, search, waypoint, and zoom controls when Windows misses a hook event.
- **Safer Full-Map Input**: The `M` map toggle remains exclusively chat-aware, so typing `m` in SCUM chat cannot open or close the full map.
- **Automatic Update Installation**: Launch checks now prompt immediately when a newer verified release is available. After approval, SCUM MiniMap downloads the update to a staging file, verifies its SHA-256 checksum, closes, replaces the prior executable, and restarts itself.

### Fixed
- **Aim Down Sights Input**: Right mouse button input now always passes through the overlay to SCUM, including while the full map is visible, so the overlay cannot swallow an ADS press.
- **Intermittent Chat Map Opening**: Removed the chat-unaware hardware polling route that could toggle the full map while text was being entered.
- **Unresponsive Overlay Controls**: Prevented cross-thread hotkey handling from leaving menu, settings, or overlay UI in an incomplete state.

## [1.3.9] - 2026-09-14

### Added
- **Interactive Habitat Boundaries & Spawning Extents**: Full integration of 187 aquatic volume rectangles and 4 regional hunting biomes (Mountain, Mediterranean, Continental Forest, Continental Meadow) across 24 species categories (15 fish types including radioactive carp, 9 animal species).
- **Multi-Ring Winding Hole Geometry**: Advanced winding fill rendering and geometric point-in-polygon containment that properly excludes inner water bodies, clearings, and internal terrain holes from surrounding biome shapes.
- **Species-Specific Presets & Exclusivity**: Dedicated species presets and filtering (e.g. Tuna, Dentex, Pike, Sardine, Radioactive Carp) with accurate habitat assignment and click-to-identify waypoints.
- **Granular Custom Map Importer Controls**: Upgraded the Map Zones screenshot importer with comprehensive zone management controls:
  - **Delete All Zones**: Added a safety-confirmed action to immediately clear all custom map zones from memory and disk.
  - **Direct Zone Search & Filtering**: Real-time filter box in the zone list for finding specific zones by name or tag.
  - **Reordering & Layer Management**: Added Up/Down controls to adjust drawing and rendering priority among overlapping zones.
  - **Zone Duplication**: Quick one-click duplication of existing zone shapes and coordinates for fast variant creation.
  - **Batch Recolor by Group**: Color selection can now be applied across all zones sharing the selected zone's original color.
  - **Append vs Replace Import Mode**: Checkbox to either append newly detected or imported zones onto existing collections or replace all.
  - **Direct File Import & Export**: Load and save custom zones to `.json` or `.tsv` files for seamless backup and sharing.
  - **Wireframe vs Filled Polygon Mode**: Toggle translucent polygon fills or clean wireframe outlines with vertex points.
  - **Zone Inspector & Details Status Bar**: Live display of vertex counts, center sector (e.g. B2), color hex, and total zone counts.
  - **Quick Clear in Settings**: Added a direct "Clear all custom zones..." shortcut in Settings -> Map and zones for quick maintenance.
- **Dedicated Full-Map Right-Side Sidebar & Clean Map Canvas**: Integrated a high-contrast dark control panel docked immediately to the right of the square map, completely removing all floating cards, buttons, or sliders from the map canvas for an unobstructed view of the island:
  - **Pinned Tactical Header**: Real-time zoom readout with `[-]`, `[+]`, and `[1x]` reset shortcuts, smooth horizontal map opacity slider, and search button with active destination readout and one-click clear button.
  - **General Map Layer Switches**: Instant sleek toggle switches for Custom Zones, Custom Waypoints, Gas Stations, Grid Lines, and Zone Labels.
  - **Full POI Category System with Collapsible Accordions**:
    - Complete accordion hierarchy for all major sections (`Bunkers`, `Vehicles`, `Hunting`, `Crops`, `Outposts`, `Buildings`, `Fishing`, `Radiation`, etc.) with `▼` / `►` foldout toggles.
    - Master toggle switch per section supporting enabled, disabled, and partially active states, plus an active count badge (e.g. `3/7`, `6/6`).
    - Instant **All** / **Off** master controls to toggle all POI categories across the entire map with a single click.
    - Individual category toggle switches with custom color swatch dots (`ColorBackground`), localized titles, and live marker count badges (e.g. `WW2 bunkers (53)`, `Hunting Towers (161)`).
  - **Embedded Wildlife Biomes Reference**: Seamlessly integrated directly into the expanded `Hunting` section, detailing the 4 regional biomes (Mediterranean `#49B7CB`, Meadow `#FFDB2B`, Forest `#41B549`, Mountain `#DDDDDD`), their resident animal fauna, and the mutant beast roaming footnote without obstructing map terrain.
  - **Smooth Scrolling & Draggable Scrollbar**: Full vertical navigation via mouse wheel (48px per notch) and a draggable high-contrast scrollbar thumb on the right edge with clipped hit-testing.
  - **Quick Tool Shortcuts**: Instant modals for Custom Zone Editor and Settings, along with in-game hotkey tips.

### Changed
- **Streamlined Default Map Markers**: Reduced default initial startup markers from 758 down to 154 essential landmark markers (safezone trader outposts, key underground bunkers, gas stations, police stations, vehicle repair, pharmacies, gun shops, hospitals, and lighthouses), eliminating map clutter on fresh launches.
- **Merged Fish & Hunting Habitats**: Unified 15 fish species and 9 wildlife habitat categories directly into the primary "Fishing" and "Hunting" sections in the POI filter dialog, rather than displaying redundant separate habitat sections.
- **Habitats Disabled by Default**: All dense habitat boundary layers now start turned off by default for clean initial exploration, while remaining easily toggled via the quick activity buttons in the POI filter dialog.

### Fixed
- **Coordinate Calibration & Road Alignment**: Calibrated world origin (617718, 618618) with recompiled road network graph and sector grid, aligning player in-game position, vehicle road splines, and coastline features accurately with the high-resolution map.
- **Minimap Jitter & Motion Smoothing**: Removed discrete quantized terrain caching steps, restoring smooth 25 Hz floating-point rendering during movement while preserving idle performance caching.
- **Optimized Map Asset Loading**: Integrated the optimized 10.6 MB map texture into application resources and eliminated outdated local AppData asset shadowing.
- **Settings Reopening & Persistence**: Resolved an early initialization issue where pre-existing settings files could fail to load saved filter configurations on startup.
- **Small Zone Selection Priority**: Ensured smaller specific fishing spots and local waypoints take precedence over large surrounding biome regions during hit testing and map clicks.

## [1.3.8] - 2026-09-13

### Added
- **Instant POI Search & Discovery**: Destination search (`Delete` key) now instantly lists nearby ScumMap POIs and custom zones sorted by distance when opened without typing. Search queries match marker titles, categories (e.g., "police", "bunker", "well", "pharmacy"), and sectors (e.g., "bunker d4").
- **Clear Category Context in Search**: Search results now display the specific POI category and sector alongside the distance (e.g. `B2 / Police station / 450 m`).

### Changed
- **Streamlined 3-Layer Map Architecture**: Reorganized Map Layers in Settings into three clear, distinct layers:
  1. `Custom Map Zones (using the PNG)` (with screenshot importer)
  2. `ScumMap Pois` (with POI filter dialog)
  3. `User Added Pois` (custom waypoints placed by player)
  Removed redundant legacy sub-category checkboxes from the Settings interface.

### Removed
- **Legacy Pin Diamond Marker**: Removed obsolete yellow diamond marker and literal "PIN" label drawn on the map when placing waypoints or clicking destinations. All points and destinations now render through clean category dots and GPS navigation routing.

## [1.3.7] - 2026-09-13

### Added
- **Full ScumMap Location Filter Alignment**: Comprehensive alignment of POI categories matching the official [scum-map.com](https://scum-map.com) Island catalog. Integrated all 106 categories across 12 sections covering 8,056 POI locations.
- **Dedicated POI Filter Dialog**: Added a searchable filter management window accessible via Settings -> Map and zones -> "Configure POI Filters (106 categories)...". Supports real-time text filtering, section-wide batch toggles, individual category selection with location counts, and default state reset.
- **Master & Group Settings Controls**: Added a master switch `Show ScumMap POIs` and granular category persistence across sessions in `settings.ini`.
- **POI Click-to-Waypoint & Search**: Clicking any visible ScumMap POI locks onto that landmark with its exact name and coordinates. Integrated POI matching into the Destination Search dialog (`Delete` key).

### Changed & Performance
- **High-Performance Spatial Indexing & Viewport Culling**: Embedded `scummap.bin` (241 KB) with a 32x32 spatial index grid. Only visible markers in the player's viewport are evaluated (< 0.05 ms query time), maintaining steady 60+ FPS overlay rendering with zero idle redraw overhead.

### Fixed
- **Faction Bunker Classification**: Fixed an issue in `Zones.cs` where faction bases containing "WWII Bunker" in their name were misclassified as generic bunkers due to substring evaluation order.

## [1.3.6] - 2026-09-13

### Fixed
- **Coordinate Telemetry Sampling Chord Fix**: Fixed an issue where coordinate sampling aborted during the key chord due to the synthetic control key triggering a busy keys false positive.
- **Mouse Input Busy Check Refinement**: Removed left mouse button from persistent busy key suppression to prevent desktop or game click conflicts.

## [1.3.5] - 2026-09-13

### Changed
- **Aim Down Sights (ADS) Tracking Suppression**: While holding the right mouse button to aim down sights (ADS) in SCUM, automatic coordinate sampling and background copy macros are paused.
- **Post-ADS Cooldown Guard**: Releasing ADS introduces a 600ms safety buffer before telemetry sampling resumes, preventing synthetic keystrokes from interrupting active gunplay, recoil control, or weapon transitions.

## [1.3.4] - 2026-09-13

### Added
- **Click-to-Place GPS Marker**: Left-clicking anywhere on the full-screen map now instantly sets a GPS waypoint and navigation route directly to that point. Snaps to named POIs when clicked near one, or creates a sector-labeled GPS marker (e.g., `GPS Marker (C3)`). Re-clicking the active marker or right-clicking at 1.0x zoom clears the waypoint.

### Fixed
- **In-Game Chat Guard for M Key**: Gated `M` key handling behind active chat state across both the low-level keyboard hook and physical polling loop. Pressing `T` or `/` pauses hotkey triggers, ensuring typing words containing the letter 'm' in in-game chat will never accidentally trigger or toggle Full Map mode until `Enter` or `Escape` closes the chat box.

## [1.3.3] - 2026-09-13

### Added
- **Full-Map Mouse Wheel Zoom & Drag Pan**: Full Map Mode (`M` key) now supports interactive mouse wheel zooming (1.0x to 16.0x) and left-click drag panning across the island without stealing keyboard focus from SCUM. Right-click resets to default 1.0x view.
- **Floating Opacity Slider**: Added a sleek glass pill control in the upper right of the full-screen map with real-time opacity adjustment (20% to 100%), allowing players to see through the map overlay directly into the game world.
- **Independent Bunker POI Filter**: Separated military bunkers and abandoned bunkers from the general military category, providing an independent toggle in Map & Zone settings.

### Fixed
- **Full-Map Display Height**: Removed WinForms form maximum size constraints (`MaximumSize = Size.Empty`), allowing the full map mode overlay to expand to the full display height (up to 1152p / 1440p / 4K) directly covering SCUM's native in-game map.

## [1.3.2] - 2026-09-13

### Fixed
- **Full Map Centering**: Calibrated Full Map Mode (M key) to detect the SCUM game monitor and center the 1:1 square overlay horizontally (`(ScreenWidth - ScreenHeight) / 2`), matching the in-game map position and covering it at 100% opacity without obscuring peripheral HUD elements.

## [1.3.1] - 2026-09-13

### Added
- **Right-Click Deletion of Custom Waypoints**: Added context menu and Delete key shortcut in the waypoint search list to delete custom markers directly without walking back to them.
- **Smart POI Label LOD**: Automatically suppresses cluttered local town, farm, military, and faction text labels when zoomed out (< 2.5x), displaying only major Cities, Traders, and Custom Waypoints to keep roads and terrain crystal clear.
- **Independent Zone Label Toggle**: Added `ShowZoneLabels` setting to toggle POI text labels on/off independently from zone borders.
- **Smart Label LOD Toggle**: Added `SmartLabelLod` setting in Map and zones to toggle automatic zoom-based label decluttering.

### Fixed
- **Full Map Mode (M Key)**: Added 0x4D to the low-level keyboard hook filter and resolved timing conflict with user activity detection, enabling the M key to transition the minimap into a full-screen rectangle at 100% opacity covering SCUM's in-game map. Added auto-restore on Esc, cursor disappearance, or game focus loss.
- **Waypoint Name Input Focus**: Configured custom marker prompt dialog with tab index 0, active control assignment, and foreground window activation so the text input box immediately draws keyboard focus and ready cursor.
- **Live Settings Update & Invalidation**: Wired up `SettingsChanged()` and expanded `terrainKey` caching so toggling any POI category or label filter immediately refreshes the map and persists to `settings.ini`.

## [1.3.0] - 2026-09-13

### Added
- **POI Category Filtering**: Added customizable filter options in Settings to selectively show or hide POI categories on the minimap:
  - Cities (Samobor, Klenovnik Hospital, Novigrad)
  - Towns, villages, and local settlements
  - Farms, vineyards, and agricultural locations
  - Trader outposts (C2, B4, A0, Z3, CC)
  - Faction War POIs
  - Military installations, bunkers, airfields, barracks, and radar sites
  - Fuel / Gas stations
  - Custom user waypoints
- **Category Tagging Engine**: Tagged all 144 map POIs with explicit category designations in zones.tsv, with backward-compatible 4th-column format and dynamic runtime heuristic fallback.
- **Custom Waypoint Saving**: Pressing Insert now prompts for a custom waypoint name and permanently saves the location to zones.tsv. Pressing Insert while near an existing custom waypoint prompts for confirmation to delete it. Custom waypoints are rendered with a distinct cyan badge and label.
- **Full-Size In-Game Map Mode**: Pressing M while in SCUM expands the minimap into a full-size rectangle covering the screen at 100% opacity, matching the in-game map view. Pressing M again or losing focus smoothly restores standard minimap dimensions and opacity.
- **Custom Map Polish**: Added image dimension validation (minimum 1024x1024) and confirmation preview dialog prior to importing custom maps, along with a 'Reset to default map' button to restore the embedded map image.

### Fixed
- **Settings Panel Auto-Scrolling**: Fixed issue where the settings viewport snapped upwards every second during live coordinate updates by overriding ScrollToControl with AutoScrollPosition and suspending container layout during status text refreshes.
- **Import Zones Unhandled Exception**: Fixed unhandled UriFormatException during TSV loading by safely unescaping names, guarded against null points in zone serialization, and ensured reliable recursive cleanup of temporary screenshot analysis directories.
- **Map Alignment Calibration**: Calibrated ToMap() coordinate projection offsets (+200 cm X/Y) so that road navigation GPS lines up directly on roads rather than adjacent to them.

## [1.2.5] - 2026-09-13

### Changed
- GitHub now hosts first downloads, updates and the MiniMap source project.
- Added a complete download ZIP with the optional screenshot-import files and corrected Windows launcher.
- Removed the obsolete itch.io address from the application source and current installation instructions.

## [1.2.4] - 2026-09-13

### Changed
- Application updates now use Mike-Rafone-SCUM/MiniMap on GitHub. itch.io remains the initial download location.
- Checks compare stable release versions from a strict manifest instead of scraping page text.
- Updates download on request and are verified against the release SHA-256 checksum. Users close the app and replace the executable manually; settings and zones are preserved.
- Cached checks reduce requests, and retry delays survive app restarts. Missing releases, invalid metadata and connection failures never report that the app is up to date.

### Added
- Isolated GitHub release build, manifest generation, publishing script and updater regression tests.

## [1.2.3] - 2026-09-13

### Added
- **Itch.io Live Executable Name Matching**: Update checker now queries and parses uploaded binary filenames directly from the itch.io store page (`v<version> - SkynettMiniMap.exe`), displaying the exact live itch.io release file and validating up-to-date status.
- **Version-Named Release Binaries**: Automated builder now generates version-stamped standalone executables in `release/` (e.g. `v1.2.3 - SkynettMiniMap.exe`) formatted for direct drag-and-drop upload to itch.io.

### Changed
- **Single Root Binary Packaging**: Cleaned up all legacy and intermediate executables. Root directory now hosts a single dedicated standalone binary (`SkynettMiniMap.exe`).
- **Streamlined Builder Pipeline**: `Build.ps1 -Install` refreshes the single root executable without generating duplicate alias binaries (`ScumMiniMap.exe`, `*.previous.exe`).

## [1.2.2] - 2026-09-13

### Added
- **Road-Aware GPS Navigation System**: Embedded full topological road network (`roads.bin`) with fast native A* pathfinding in `RoadRouter.cs`. Calculates true driving distance and renders a curved cyan route polyline along the road network.
- **Fuzzy Search for Outposts & Traders**: Expanded search engine (`Search.cs`) with trader synonyms (`trader`, `comerciante`, `outpost`, `vendor`, `safezone`, `puesto`) and edit-distance tolerance (\le 2), enabling instant matching for queries like `trader`, `comerciante`, `traider B4`, or `outpost`.
- **Full Zone Name Localization (`es-AR`)**: Added 121 comprehensive Argentine Spanish translations for all non-proper POIs, settlements, military installations, bunkers, and gas stations across radar labels, HUD status lines, and search items.

### Changed
- **Thicker Off-Road Dashed Line Guidance**: Increased the line weight and opacity of off-road feeder segments (from player/target to the road network) and straight fallback navigation lines to 3.0px for clear visibility against all terrain backgrounds.
- **Real-Time Language Cache Invalidation**: Map labels, HUD text, and route suffixes now rebuild dynamically upon changing language in Settings without requiring an application restart.

## [1.2.1] - 2026-09-13

### Added
- **All 25 In-Game Gas Stations Added**: Integrated exact fuel pump locations across all sectors (A1 to Z3) extracted directly from the authoritative server database (`SCUM.db`).
- **Dedicated Fuel Icon Badges**: Replaced heavy zone polygons with compact, anti-aliased orange fuel badges (`#FF8800`) featuring a crisp white fuel pump silhouette on the radar.
- **Waypointable Fuel Stations**: Full navigation support for gas stations via the Search dialog (Delete key). Search `gas`, `fuel`, `petrol`, `nearest gas`, or by sector/town (e.g. `gas samobor`, `fuel D3`), press Enter to lock waypoint, and auto-clear upon arrival within 30 metres.
- **Independent Gas Station Visibility Toggle**: Added "Show gas stations (fuel icons)" in Settings under Map & Zones so fuel markers can be toggled on/off independently from territory zones.

## [1.2.0] - 2026-09-13

### Added
- **Full English & Argentine Spanish Localization (`es-AR`)**: Complete bilingual support across all interface panels, system tray menus, HUD radar overlays, notifications, and dialogs.
- **Dynamic In-Game Language Selector**: Added an interactive Language dropdown in the Settings panel under "Language / Idioma" that switches between English and Español (Argentina) instantly in real time without restarting.
- **Authentic Argentine Survival Conventions**: Applied authentic Argentine Spanish phrasing with *voseo* (*Probá*, *Elegí*, *Guardá*, *Hacé clic*, *Ingresá*, *Abrí*, *Alineá*, *Revisá*, *Presioná*) and survival terminology (*nafta*, *punto de ruta*, *marcador*, *cuadrícula*).
- **Localized POI & Sector Search**: Accent-insensitive fuzzy search aliases (`aeropuerto`, `aerodromo`, `nafta`, `combustible`, `estacion`, `puerto`, `facción`, `faccion`, `cuadrícula`, `cuadricula`, `cerca`).
- **Automatic System Culture Detection**: Unconfigured installations automatically detect Argentine / Uruguayan / Spanish OS cultures and default to Español (Argentina).

### Changed
- **UI Layout & Typography Fitting**: Expanded button and label bounds across the Search dialog, Zone Editor, and Settings sliders to ensure clean presentation of localized text without truncation.

## [1.1.7] - 2026-09-13

### Fixed
- **Hotkey & Menu Opening Reliability**: Resolved critical issues where hotkeys (`Home`, `Delete`, `End`, `Insert`, `PgUp`, `PgDn`) intermittently failed to open the menus or respond:
  - Re-enabled physical polling via `Native.GetAsyncKeyState()` in `CheckHotkeysAsync()`, coordinating down-state flags with the low-level keyboard hook (`GameKeys`) to eliminate race conditions without silencing the polling loop.
  - Ensured hotkeys are checked unconditionally every 40 ms at the start of `Tick()`, eliminating polling stalls caused by `tickBusy` during automatic coordinate copying.
  - Self-healing `held` key state tracking in `GameKeys` using real-time physical key state to recover automatically from lost or dropped `WM_KEYUP` messages.
  - Allowed injected keystrokes outside of internal copy chords so software-remapped gaming keyboard and mouse buttons trigger hotkeys reliably.
  - Improved `ToggleSettings()` to bring an already-open background Settings window to the foreground and focus it rather than hiding it when pressing `Home` from within the game.
  - Added `Native.ForceForeground()` using `SetWindowPos` (`HWND_TOPMOST`) to guarantee menu activation over borderless fullscreen game windows.

## [1.1.6] - 2026-09-13

### Fixed
- **Update Check Reliability**: Added 10-second connection and read timeouts to update checks, and prevented completed checks from opening dialogs after the minimap closes.
- **Shutdown Stability**: Prevented new tracking ticks once shutdown begins, and disabled online update checks in diagnostic mode.

### Changed
- **Stability Validation**: Expanded regression checks for failed key presses, failed key releases and interrupted copy sequences. Verified settings, search, waypoint arrival, persistent pins and rendering cache behaviour.

## [1.1.5] - 2026-09-13

### Fixed
- **Intermittent Tracking Pauses**: Distinguished coordinate requests cancelled by focus or user input from Windows input failures. Cancelled requests now resume at the normal sampling interval instead of triggering a five-second retry delay, while input safety checks and failure backoff remain in place.

## [1.1.4] - 2026-09-13

### Changed
- **Player-Placed Pins**: Renamed player-placed markers to "Pins" throughout hotkey help, status messages and map labels. Pins placed with `Insert` remain until manually cleared.
- **Position Sampling Frequency**: Limited automatic coordinate requests to once per second. Faster saved intervals now migrate to 1000 ms, while slower custom intervals are retained.

### Fixed
- **Waypoint Arrival Clearing**: Navigation waypoints now clear automatically when a fresh coordinate update places the player within 30 metres of the destination centre.
- **Unintended Crouch Input**: Improved `Ctrl+C` timing by holding Control before and after the C press. Added cancellation before C is sent when focus or physical input changes, plus retries for failed key releases, to address unintended crouching during automatic tracking.
- **Physical Key Monitoring**: Prevented injected shortcut events from updating physical held-key and chat monitoring state.

## [1.1.3] - 2026-09-12

### Added
- **Discord Community Integration**: Added direct "Join Discord community..." actions to both the system tray context menu and the in-game Settings panel (`Home`) linking directly to the official community server (`https://discord.gg/MYzcGaFDMn`).

### Changed
- Performance refinements and maintenance release.

## [1.1.2] - 2026-09-12

### Added
- **Automated Version Incrementing**: Build script (`Build.ps1`) automatically increments semantic patch version with each build/package run.
- **Enhanced Process Management**: Robust process closure and reliable working-directory launch on build install.

## [1.1.1] - 2026-09-12

### Fixed
- **Settings Menu Flickering**: Resolved race condition between `GameKeys` keyboard hook and 40 ms timer polling loop in `CheckHotkeysAsync()`.
- **Settings Viewport Snapping**: Removed `MouseEnter` accordion header triggers and implemented `SettingsPanel` with `ScrollToControl` override to prevent scroll position resetting to top.

## [1.1.0] - 2026-09-12

### Added
- **Live Update Checker**: Automated version check querying the official itch.io store page in the background. Notifies players on the HUD when updates are available and provides a manual Check for updates... action in Settings and the system tray context menu.
- **Custom High-Def Map Import**: Added an in-app Import custom high-def map... file picker in Settings to import custom map.png textures into %LocalAppData%\ScumMiniMap without manual file copying.
- **Taskbar Registration**: Enabled ShowInTaskbar for Settings and Search windows so they remain directly accessible and interactable when alt-tabbing or running alongside borderless fullscreen games.
- **Escape Key Dismissal**: Added Escape key handling to Settings and dialogs to quickly return focus to SCUM.

### Changed
- **Settings Panel Navigation**:
  - Removed hover-based (MouseEnter) accordion switching that previously collapsed sections and violently snapped the scroll position back to the top during mouse wheel scrolling.
  - All settings categories (Navigation, Map and zones, Appearance, Tracking and zoom, Layout, Tools and shortcuts) are now expanded and visible by default.
  - Clicking any section header folds or unfolds only that section (▼ / ►) without resetting the viewport or collapsing other sections.
  - Implemented SettingsPanel overriding internal Windows Forms ScrollToControl focus handling, preventing viewport snapping whenever sliders, number inputs, or buttons gain focus.
- **README Documentation**: Updated shortcut documentation and control references to reflect v1.1.0 layout and behavior.

### Fixed
- **Dynamic Player Centering**: Resolved critical bug where the map remained anchored at fixed coordinates during zoom (zoom > 1), causing the player blip to walk out of the circular radar mask and disappear. The map now continuously centers on the player's live position, smoothly translating terrain, grid lines, and safe zones underneath.
- **Settings and Search Window Flickering**: Resolved race condition between the low-level keyboard hook (GameKeys) and the 40 ms timer polling loop in CheckHotkeysAsync() where pressing Home or Delete caused the window to open and immediately close within 10–40 ms.
- **Hotkey Debouncing**: Implemented global 450 ms debounce tracking across all hotkey actions (Home, Delete, End, Insert, Page Up, Page Down) to eliminate duplicate key-down dispatches.
- **Modal Parent Association**: Fixed ShowZoneSearch modal parent handling to avoid activation loss when opening over hidden parent windows.

---

## [1.0.0] - 2026-09-12

### Added
- External, non-invasive real-time tactical radar HUD overlay for SCUM.
- Automated position tracking via clipboard coordinate sampling when SCUM is focused.
- Intelligent POI and sector fuzzy search (e.g. airfield, bunker C3, grid D4).
- Circular and square overlay shapes with configurable edge fade and opacity.
- Dynamic speed-based auto-zoom and manual zoom controls.
- Distance-based safe zone and POI proximity detection with directional heading arrows and zone entry chimes.
- In-game chat and modifier key detection to automatically pause coordinate polling during typing.
- Custom map and zone support (%LocalAppData%\ScumMiniMap\map.png, zones.tsv).
- Optional Python-based computer vision script (detect_zones.py) for automated zone boundary extraction from map screenshots.

