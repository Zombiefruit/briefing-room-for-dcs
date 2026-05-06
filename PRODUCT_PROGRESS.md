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
- Phase 5: Added an initial `HistoricalProfile` database entry type and a Desert Storm-era starter profile.

## In Progress

- Phase 3: Add generated event effects beyond radio messages.
- Phase 5: Apply historical profiles during mission suggestion/default generation.

## Left To Do

- Phase 3: Generate concrete setback effects such as target moved, reserve group activation, increased target count, hidden SAM activation, and friendly push stalled.
- Phase 4: Target-site imagery in the HTML briefing.
- Phase 5: Add more historical profiles and wire profile recommendations into objective/unit selection.
- Phase 6: Natural-language mission generation agent.
