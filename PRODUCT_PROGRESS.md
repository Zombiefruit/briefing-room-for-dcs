# BriefingRoom Execution Plan Progress

## Done

- Phase 1: Fixed SEAD ROE so taskable/friendly SEAD does not freely engage mission-target aircraft.
- Phase 1: Fixed CAP reaction-on-threat options so patrol/orbiting CAP uses one EvadeFireAndAttack option instead of BypassAndEscape.
- Phase 1: Fixed livery fallback so named countries can inherit coalition liveries when the exact country only has the default livery.
- Phase 1: Added focused regression coverage for the three concrete bugs.
- Test infrastructure: Made existing smoke/state tests use platform-neutral paths on macOS.
- Phase 2: Added Lua support for delayed objective follow-up events after objective completion.
- Phase 2: Added `VictoryAny` progression option so a successful objective can complete the mission without requiring every objective.
- Phase 2: Added runtime radio-message token interpolation for `{token}` values.
- Phase 3: Added a selectable `RandomSetbacks` mission feature with first-pass radio-only setback events.
- Phase 3: Wired the reinforcements random setback to push aircraft from the existing reserve activation queue.
- Phase 3: Added generated random setback effects for target relocation, revised target counts, hidden SAM activation, and stalled friendly push state.
- Phase 3: Added a near-target fallback so at least one random setback fires if players reach an active objective before the probability timer succeeds.
- Phase 3: Added a persisted generator UI setting for Random Setbacks chance percentage.
- Phase 3: Expanded random setbacks into a task-aware catalogue with multiple setback types for strike, air-control, escort, transport, recon, and ground-support tasks.
- Phase 3: Added secondary-objective tagging and mission-end scoring that separates primary and secondary objective contribution.
- Unit selection: Replaced invalid hardcoded theater-template units with coalition-valid equivalents and removed BTR-60 from Israeli operators.
- Phase 5: Added an initial `HistoricalProfile` database entry type and a Desert Storm-era starter profile.
- Phase 5: Applied matching historical profiles as weighted objective-preset pools during campaign mission generation.
- Phase 5: Added Middle East historical profiles and target-behavior recommendations so historical context can influence ground/objective behavior.
- Phase 4: Replaced placeholder inline target-site SVG with generated briefing imagery that renders existing DCS projection/Leaflet/Esri map data to an embedded PNG and falls back to a deterministic tactical image if map tiles fail.
- Reactive scripting: Added a selectable MOOSE-backed `ReactiveScripting` mission feature, persisted intensity control, Lua trigger runtime, and generated scenario catalogue for QRA scrambles, convoy dispersal, shoot-and-scoot SAMs, SCUD/TEL hunts, WW2 reactions, naval defense, adaptive fighters/SAMs/ground forces, and friendly AI support.
- Story beats: Added a selectable `StoryBeats` mission feature, persisted density control, Lua event dispatcher, objective-completion hooks, score adjustment support, and generated mission-phase/combat/logistics/surprise/failure/chain beat catalogue.
- Phase 5: Expanded historical profiles so matching contexts can recommend advanced mission features, reactive script families, story beat families, and unit behavior themes.
- Phase 5: Added a 1970s Yom Kippur War Sinai profile and broader WW2, Falklands, Cold War Germany, Kola, and Afghanistan profiles.
- Advanced scripting: Added mission-distance pacing for random setbacks, reactive scripts, and time-based story beats so reveals scale with route length.
- Advanced scripting: Added supporting ground-force retreat/cover behavior hooks for capture/support scenarios where friendly units under damage can fall back and ask for cover.
- Phase 5: Added an explicit `EXECUTION_IDEA_COVERAGE.md` implementation checklist summarizing how ideas from `REACTIVE_SCRIPTING.md`, `STORY_BEATS.md`, and `MISSION_IDEAS.md` map to product features without parsing those docs at runtime.
- Phase 5: Expanded scenario coverage for Yom Kippur, Praying Mantis, Strait campaigns, Syria civil war/Cyprus, Caucasus, Marianas, Channel, Nevada, and Iraq profiles.
- Advanced scripting: Expanded reactive/story ideas with EMCON breach, VIP escape, tanker/AEW defense, civilian shipping/bridge ID, carrier missile salvo, buddy lase, FAC-A, photo recon, JTAC, AWACS, tanker, RTB, wingman/support damage, carrier attack, and frequency-change hooks.
- Phase 5: Added runtime player-state hooks for altitude, speed, and fuel so reactive scripting can represent low-level AAA spool-up, fast-ingress detection, bingo/tanker pressure, ROE holds, comms jamming, SAR race, forward-base/divert pressure, EW corridors, and recovery-weather changes.
- Phase 5: Added more story beat families for bingo fuel, home-field closure, communications jamming, ROE hold, SAR launch, forward-base loss, carrier recovery windows, enemy AWACS detection, departure-field attack, and weather divert.
- Phase 5: Added more historical profiles for Soviet Afghanistan, Afghanistan evacuation, Cold War Kola, Winter War Kola, Caucasus security operations, Berlin corridor incidents, Iranian Gulf instability, and Chile/Argentina South Atlantic scenarios.
- Phase 4: Wired generated target-site imagery into the actual DCS mission briefing image carousel, not just the generated HTML briefing.
- Advanced scripting: Added mission-start command radio state calls that restate visible primary/secondary objectives and can foreshadow or falsely reassure about possible random setbacks.
- Payloads: Mapped structure strikes to pinpoint-strike payload tasking and filtered pinpoint fallback payloads away from cluster/rocket area-effect loads.
- Briefing: Sectioned the DCS in-mission briefing text so it reads as structured plain text instead of one continuous block.
- Radio state: Added distance-to-objective progression calls, target-stability/movement reminders, and support-movement chatter during ingress.
- Dialogue planning: Added a Phase 5b plan for acknowledgement-gated radio chains with reliable F10/user-flag support and optional spacebar trigger investigation.
- Phase 5: Hardened reactive/story player detection to use the existing `getAllPlayers()` runtime helper, so proximity, fuel, speed, and altitude hooks no longer depend on a missing single-player helper.
- Phase 5: Expanded reactive ground/naval/SAM effects from flag-only hooks into concrete DCS route/posture commands for dispersal, withdrawal, counterattack, fortification, support retreat, friendly capture push, SAM relocation, and naval defense when movable groups exist.
- Phase 5: Added more generated reactive families for staged airfield scrambles, runway denial, marshalling-yard dispersal, support capture pushes, border violations, carrier recovery pressure, and weather-window closure.
- Phase 5: Cross-checked MOOSE docs and bundled `Moose_.lua`, then added MOOSE-backed `SUPPRESSION`, `SEAD`, `RelocateGroundRandomInRadius`, and `RouteToVec2` usage around reactive ground/SAM behavior with native DCS fallbacks.
- Phase 5: Expanded MOOSE usage beyond SAMs with guarded `ARMYGROUP`, `NAVYGROUP`, `FLIGHTGROUP`, `AUFTRAG`, and `OPSZONE` hooks for ground attacks, patrols, capture pushes, naval engagements, and GCI/intercept reactions.
- Phase 5: Added generated reactive families for GCI intercept vectors, convoy escort retasks, armored reserve counterattacks, naval intercept screens, and contested capture zones.
- Phase 5b: Added acknowledgement-gated radio chains with F10 acknowledgement commands, optional user-flag acknowledgement, and generated JTAC/ROE/support-retreat examples.
- Phase 5: Expanded the generated reactive scenario catalogue with V-weapon streams/decoys, hospital ship and POW transport ROE, SAM trap/decoy reveals, tanker convoy escort, refugee columns, press-helicopter scrutiny, GPS jamming, artillery overhead, bugout columns, GCI pincers, show-of-force surrender, bomber straggler cover, launch-site countdowns, ASW torpedo warnings, and naval landing support.
- Phase 5: Expanded story beats into a larger catalogue covering tower/wingman/tanker/EW phase calls, BVR/GCI/air-picture combat calls, RWR/HARM/SAM relocation SEAD calls, strike/CAS/JTAC/BDA outcomes, escort/VIP/intercept/naval/comms/logistics/zone/weather beats, surprise reveals, atmospheric moments, and failure-mode calls.
- Phase 5: Turned the captured pilot, diplomatic incident, enemy ace, cascading SAM, defection, civilian airliner, carrier defense, SCUD hunt, POW transit, and ground assault story beats into multi-step radio chains.
- Phase 5: Added altitude-based story beat polling so low-level AAA/zone-style story events can fire from the story runtime, not only from reactive scripting.
- Phase 5: Added shared AI-wingman mission reaction support so generated reactive scripts and story beats can cue AI wingman posture changes and translated wingman radio responses for threats, ROE holds, ground-cover requests, fuel/comms pressure, visual ID, and objective progress.
- Phase 5: Backed ROE-sensitive reactive scenarios with gameplay state: hospital ship, POW transport, refugee column, civilian shipping/bridge traffic, decoy weapon, and visual-ID events now create objective-area visual cues, register protected/sensitive contacts, and apply score penalties plus radio calls if player-coalition fire hits them.
- Phase 5: Backed multi-step story chains with mission flags and score adjustments so SAR, diplomatic, ace, cascading SAM, defection, airliner, carrier, SCUD, POW, and ground-assault chains can be consumed by scoring/triggers instead of being pure radio flavor.
- Phase 5: Added reusable story-chain templates with weighted variants, starting with SAR rescue, POW transit, SCUD hunt, and ground assault branches so a common beat can resolve into alive/dead/ambush/cold-trail, real/decoy/moved, launch/relocate/fired, or breakthrough/retreat/ambush outcomes.
- Phase 5: Closed historical-profile coverage gaps so all loaded profiles, including Six Day War phase variants, recommend reactive scripting, story beats, random setbacks, script families, beat families, and unit behavior themes.
- Phase 5c: Added a desktop/CommonGUI Mission Dynamics surface that groups random setbacks, MOOSE-backed reactive AI, story beats, historical-profile biasing, and DCS briefing imagery status in the shared mission-feature UI.
- Phase 5: Updated idea coverage documentation so every referenced scenario family is mapped to product systems or a DCS-compatible proxy without runtime markdown parsing.

## In Progress

- Phase 6: Natural-language mission generation agent is intentionally deferred.

## Left To Do

- Phase 6: Natural-language mission generation agent.
