# BriefingRoom — Execution Plan

## Context

Session identified three concrete bugs and five feature areas across the BriefingRoom for DCS codebase.
No code was modified — all findings are documented here for implementation.

---

## Phase 1: Bug Fixes (concrete, well-understood, independent)

### Bug 1 — SEAD group kills mission-target aircraft

**Symptom:** Tasking a SEAD group in a CAP mission causes it to shoot down the enemy MiGs that are the player's targets.

**Root cause:** `AircraftSEAD.yml` sets no ROE option (`name=0`). Without explicit ROE, DCS defaults to Weapon Free — the SEAD aircraft engages any enemy, including mission targets.

**Files to fix:**
- `Include/Yaml/Group/AircraftSEAD.yml` — add `name: 0, value: 2` (OpenFire) option block
- `Include/Lua/MissionFeatures/FriendlyTaskableSEAD.lua` — add the same ROE option on the INGRESS waypoint task block (currently only sets `name=13` alarm state and `name=1` reaction, `name=4` formation)

**Fix:**
```yaml
- id: Option
  parameters:
    wrapped: true
    value: 2      # OpenFire (engage only if fired upon by specific weapons)
    name: 0
```

---

### Bug 2 — Enemy fighter circles endlessly (BYPASS_AND_ESCAPE)

**Symptom:** After killing one MiG, the other circles over a city and never engages. Appears bugged.

**Root cause:** `AircraftPatrol.yml` (and `AircraftOrbitingCAP.yml`) has a **duplicate `name: 1`** (Reaction on Threat) option block:
- First entry: `value: 5` (EvadeFireAndAttack+ReturnToBase)
- Second entry: `value: 3` (BypassAndEscape) — **this wins because it appears last**

DCS processes options in order; the last `name: 1` entry wins → BYPASS_AND_ESCAPE → fighter flees instead of engaging.

**Files to fix:**
- `Include/Yaml/Group/AircraftPatrol.yml`
- `Include/Yaml/Group/AircraftOrbitingCAP.yml`

**Fix:** Remove the duplicate. Keep a single `name: 1` entry with `value: 2` (EvadeFireAndAttack — engage threats, don't flee).

```yaml
# Remove the value: 5 entry entirely.
# Change or keep value: 2 (EvadeFireAndAttack) as the single entry.
- id: Option
  parameters:
    wrapped: true
    value: 2      # EvadeFireAndAttack
    name: 1
```

---

### Bug 3 — American liveries appear for Israel 1980s scenarios

**Symptom:** Generating an Israel vs. Syria scenario with a 1980s decade results in American-looking aircraft liveries.

**Root cause:** `GetLivery()` in `UnitGenerator.cs` (~line 729–759) aggregates coalition country liveries only when the country is `CombinedJointTaskForcesBlue` or `CombinedJointTaskForcesRed`. Israel (enum value 15) is a named country, not CJTF. `UnitPlanes.json` has no Israel entry in `paintSchemes` for the F-16A — so the fallback is `"default"` (American livery).

**File to fix:**
- `src/BriefingRoom/Generator/UnitMaker/UnitGenerator.cs` — `GetLivery()` method

**Fix:** When the exact country lookup returns only the default entry (i.e., no real match), aggregate liveries from all countries in that coalition — the same logic currently reserved for CJTF — so Israel inherits available entries from coalition partners with matching aircraft.

```csharp
// Current logic (abbreviated):
var options = unitDB.Liveries.GetValueOrDefault(country, defaultList);
if ((country == Country.CombinedJointTaskForcesBlue || country == Country.CombinedJointTaskForcesRed) && options.Count == 1)
    // aggregate coalition countries

// Proposed change: remove the CJTF guard, apply aggregation whenever options.Count == 1
if (options.Count == 1)
{
    foreach (var coalitionCountry in mission.CoalitionsCountries[(int)coalition])
        options.AddRange(unitDB.Liveries.GetValueOrDefault(coalitionCountry, new()));
}
```

---

## Phase 2: Story Beat Infrastructure

Before building any specific story beats, three low-level primitives are needed in the Lua scripting layer:

### 2a — Reactive timer in `completeObjective()`

**File:** `Include/Lua/Mission/Script/MissionInit.lua`

**What:** When an objective completes, schedule a timed follow-up event (e.g., 60–180 seconds later) that triggers a radio call, spawns a reserve group, or reveals a hidden objective. Adds temporal story pacing so events don't happen instantaneously.

**Implementation note:** `SCHEDULER:New(nil, callback, {}, delay)` via MOOSE, or `mist.scheduleFunction` if MOOSE not available. The delay windows and callbacks are baked at generation time as Lua literals.

### 2b — VictoryAny progression option

**File:** `src/BriefingRoom/Template/Enums/ObjectiveProgressionOptions.cs`  
**Also:** generator and Lua evaluation in `MissionInit.lua`

**What:** Currently all objectives must complete for mission success. Add `VictoryAny` option so a mission can declare victory when *any one of* a set of objectives is complete — enabling branching outcomes (e.g., escort success OR destroy all threats).

### 2c — Runtime radio message interpolation

**File:** `Include/Lua/Mission/Script/RadioManager.lua`

**What:** Allow radio text messages to embed tokens (e.g., `{target_name}`, `{threat_count}`) that are resolved at runtime from mission state. Currently messages are fully baked at generation. This is prerequisite for reactive dialogue.

---

## Phase 3: Random Mid-Mission Setbacks

**User ask:** On the way to a target, you hear the target moved, or that you're facing double the aircraft, or that reinforcements are inbound — not triggered by objective completion, purely time/probability-based.

### Design

**Trigger mechanism:** A repeating Lua timer that runs probability rolls at regular intervals (e.g., every 3–5 minutes). Fires at most once per event type.

**Event catalogue (first pass):**
| Event | Effect | Radio message |
|---|---|---|
| Target relocated | Move objective marker 5–15km | "Intel update — target has changed position" |
| Reinforcements inbound | Activate reserve group from `reserveQueue` | "Radar contact — additional bandits bearing XXX" |
| Intel was wrong | Increase target count | "Revised assessment — more targets than expected" |
| SAM active | Activate a pre-placed SAM group | "RHWR — SAM site active, not previously detected" |
| Friendly push stalled | Text overlay context | "Forward elements report heavy resistance" |

**Generation side:** Event definitions authored in the template/generator as Lua literals baked into the mission. Reserve groups pre-placed during generation (inactive until activated).

**Files:**
- New: `Include/Lua/MissionFeatures/RandomSetbacks.lua`
- `src/BriefingRoom/Generator/MissionGeneratorObjectives.cs` or equivalent — generate Lua event table and bake into `MissionInit.lua`

---

## Phase 4: Target Site Imagery in HTML Briefing

**User ask:** Satellite-style imagery of the target site in the briefing so players know what to look for.

### Design

**Option A (simplest):** Render a 2D overhead view of the target zone using DCS map tile data. The generator already knows target coordinates — extract a bounding box and composite unit icons over a map tile.

**Option B:** Use a DCS coordinate → image projection (similar to how the existing map overlay works). Output as a PNG embedded in the HTML briefing.

**Files:**
- `src/BriefingRoom/Generator/` — add target imagery rendering step
- `Include/Html/` — add an imagery panel to the briefing template

**Dependency:** Requires map tile source per theater (Caucasus, Syria, PersianGulf, etc.). Verify licensing before implementing.

---

## Phase 5: Historical Scenario Profile Layer

**User ask:** Different objectives/units based on time frame — e.g., SCUD suppression missions for 1990s Syria/Iraq, different threat sets per decade.

### Design

The current systems (Decade, Coalition Operational ranges, Situations) are **independent** — they don't cross-influence mission type recommendations. The gap: nothing currently says "in the 1990s in the Gulf, SCUD suppression and SEAD are historically appropriate objectives."

**Proposed addition:**

A new `HistoricalProfile` database entry type (INI file per situation+decade combination):
```ini
[Profile]
Situation=PersianGulfDesertStorm
Decade=Decade1990

[RecommendedObjectives]
Primary=BalisticMissile,SEAD,StrikePackage
Secondary=CAP,Escort

[ContextualNotes]
Description=Coalition air campaign against Iraqi air defenses and SCUD missile sites
```

**Generator integration:** When building mission suggestions/defaults, consult the matching `HistoricalProfile` to bias objective presets and unit selections.

**Files:**
- New: `Database/HistoricalProfiles/` directory with INI files per situation+decade
- New: `src/BriefingRoom/Data/DBEntryHistoricalProfile.cs`
- `src/BriefingRoom/Generator/` — load and apply profile during generation

---

## Phase 5b: Interactive Radio / Dialogue Acknowledgements

**User ask:** More mission-state radio chatter, with certain dialogue beats waiting for player acknowledgement. Spacebar would be ideal for these acknowledgements.

### Design

The mission scripting layer can reliably create F10 radio acknowledgement commands. A bare keyboard-spacebar capture is not exposed through ordinary mission Lua, so the implementation should use an abstraction:

| Input path | Use |
|---|---|
| F10 acknowledgement command | Default, reliable in generated missions |
| User flag acknowledgement | Allows handcrafted/training-style missions to bind a trigger to the same dialogue step |
| Optional spacebar trigger | Only if DCS Mission Editor trigger support can be generated safely for the target mission type |

### Runtime behavior

- Dialogue chains can pause at authored acknowledgement points.
- While paused, a translated prompt is shown and a mission command is added.
- When acknowledged, the command is removed, a flag/state value is set, and the next message/effect in the chain fires.
- Random setbacks and story beats can use the same gate for command confirmations, ROE changes, target ID uncertainty, rescue choices, and friendly-force cover requests.

### Files

- `Include/Lua/Mission/Script/RadioManager.lua` — queue/gated-message support
- `Include/Lua/Mission/Script/F10Menu.lua` — acknowledgement commands
- `Include/Lua/MissionFeatures/StoryBeats.lua` — dialogue chain gate hooks
- `Database/Language/` — acknowledgement prompt and response text
- `src/BriefingRoom/Generator/MissionGenerator/FeaturesMission.cs` — generated dialogue-chain config

---

## Phase 5c: Generator/Desktop UI Cleanup Pass

**User ask:** After all pressing issues are finished, and before Phase 6, do a quick pass on the desktop generator UI because the current experience is not good enough.

### Scope

- Focus on the desktop/CommonGUI experience the user is actually running.
- Improve discoverability and layout for the new advanced mission systems: random setback chance, reactive scripting intensity, story beat density, advanced scenario mechanics, historical profile context, and target imagery status.
- Reduce visual clutter in the generator tabs without hiding important controls.
- Make advanced controls feel grouped and intentional instead of tacked on.
- Add clearer translated labels/descriptions for controls that currently rely on implementation-y wording.
- Preserve existing workflows and template compatibility.

### Design priorities

| Area | Goal |
|---|---|
| Advanced mission features | Group Phase 3-5 controls into a coherent "Mission Dynamics" style section. |
| Historical/scenario context | Surface selected/auto-matched profile context so users understand why units/objectives/scripts changed. |
| Briefing/map outputs | Make target imagery and DCS-briefing behavior visible without requiring web-app assumptions. |
| Error prevention | Clarify high-risk/advanced settings and improve defaults. |
| Desktop polish | Tighten spacing, labels, descriptions, and visual hierarchy in `CommonGUI`/desktop shared components. |

### Files

- `src/CommonGUI/` — shared desktop UI components and styling
- `src/CommonGUI/Shared/` — layout/badge/navigation polish
- `Database/Language/` — all visible text
- `src/BriefingRoom/Template/` — only if additional UI state needs persistence
- `src/Tests/` — template/UI-state regression coverage where practical

---

## Phase 6: LangGraph Agent for Natural Language Mission Generation

**User ask:** An LLM agent that takes natural language prompts ("Give me a 1980s Israeli air campaign against Syrian SAM sites") and constructs a valid BriefingRoom mission using tools, incorporating historical context and non-determinism.

### Architecture

```
User prompt
    └─► understand_intent node (LLM)
            ├─ extracts: theater, decade, coalition, mission type, constraints
            └─► discover_options node (tool calls)
                    ├─ get_situations()       → wraps GetDatabaseEntriesInfo(Situation)
                    ├─ get_coalitions()       → wraps GetDatabaseEntriesInfo(Coalition)
                    ├─ get_objective_presets() → wraps GetDatabaseEntriesInfo(ObjectivePreset)
                    └─► compose_template node (LLM + tools)
                            ├─ load_template(preset_name)     ← optional seed
                            ├─ set_situation(id)
                            ├─ set_decade(year)
                            ├─ add_objective(preset, count)
                            ├─ add_package(aircraft, role)
                            └─► validate node (tool call)
                                    ├─ validate_template()  ← checks constraints
                                    ├─ [reflection loop if invalid]
                                    └─► write_narrative node (LLM)
                                            ├─ generates briefing text using historical knowledge
                                            └─► generate node (tool call)
                                                    └─ generate_mission() → .miz file
```

**Bridge layer:** REST endpoints on `src/Web/` wrapping `BriefingRoom.cs` public API:
- `GET /api/db/{type}` → `GetDatabaseEntriesInfo()`
- `POST /api/validate` → template validation
- `POST /api/generate` → `GenerateMission()` → returns .miz bytes

**Key design choice:** The LLM contributes historical knowledge and non-determinism (picks from valid options, writes narrative flavor); the tools enforce validity (only valid IDs accepted, constraints enforced by generator).

**Tech stack:**
- LangGraph (Python) — agent framework
- `langchain-anthropic` — model binding
- `httpx` — HTTP calls to BriefingRoom REST bridge
- Tool schemas auto-derived from `GetDatabaseEntriesInfo()` response shapes

**Files to create:**
- `src/Web/Controllers/AgentBridgeController.cs` — REST bridge
- `agent/` (new top-level directory) — Python LangGraph implementation
  - `agent/tools.py` — tool definitions wrapping REST endpoints
  - `agent/graph.py` — LangGraph state machine
  - `agent/prompts.py` — system prompts with historical guidance

---

## Priority Order

| # | Item | Effort | Value |
|---|---|---|---|
| 1 | Bug 2: AircraftPatrol BYPASS_AND_ESCAPE | 15 min | High — breaks core gameplay |
| 2 | Bug 1: SEAD ROE | 20 min | High — breaks SEAD tasking |
| 3 | Bug 3: Livery fallback | 45 min | Medium — cosmetic but immersion-breaking |
| 4 | Story beat infrastructure (2a/2b/2c) | 3–4 hrs | High — unlocks all story work |
| 5 | Random setbacks | 4–6 hrs | High — user's most requested feature |
| 6 | Historical profile layer | 3–4 hrs | Medium — mostly data authoring |
| 7 | Target site imagery | 4–8 hrs | Medium — depends on tile source |
| 8 | Desktop/CommonGUI cleanup pass | 4–8 hrs | High — makes all new Phase 3-5 systems understandable |
| 9 | LangGraph agent | 2–3 days | High ceiling — separate project |

---

## Notes

- Bugs 1–3 are independent and can be fixed in any order or in parallel.
- Story beat infrastructure (Phase 2) is a prerequisite for random setbacks (Phase 3) — do 2 before 3.
- The UI cleanup pass happens after Phase 5/5b pressing gameplay issues, before Phase 6.
- The LangGraph agent (Phase 6) is a standalone Python project and can be developed in parallel with any of the above.
- All commits must follow `Added:` / `Updated:` / `Fixed:` prefix convention and include `(AI Written)` in the subject line per CONTRIBUTING.md.
