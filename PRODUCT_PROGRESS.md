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

## In Progress

- Phase 5: Continue expanding historical profile data and scenario-specific unit/task recommendations.

## Left To Do

- Phase 4: Target-site imagery in the HTML briefing.
- Phase 5: Add more historical profiles and scenario-specific advanced scripting hooks.
- Phase 6: Natural-language mission generation agent.
