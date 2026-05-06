# BriefingRoom — Reactive Scripting Catalogue

**Reactive scripting** = events triggered by **player state** (position, altitude, speed, heading, weapons, fuel) rather than by objective completion or random probability.

Reactive scripting is the difference between a static target sitting on a rail siding and a train that begins to flee toward a tunnel as your shadow appears on the ridge. It's the difference between an airfield with parked Bf 109s and a Staffel scrambling to intercept as your wingtip crosses the early-warning Freya radar's range arc.

This catalogue covers:
- The trigger primitives reactive scripting needs from DCS / MOOSE
- WW2-specific reactive scenarios (train, airfield, bridge, naval, recon)
- Modern reactive scenarios
- Reactive AI behaviours
- Multi-stage reactive chains
- Implementation notes for the BriefingRoom generator

---

## Section 1 — Trigger Primitives

These are the runtime hooks reactive scripting needs. All are available in DCS native scripting,
MOOSE, or both.

### Player-state triggers

| Trigger | DCS native | MOOSE | Use case |
|---|---|---|---|
| Player enters zone | `triggers.evnt.S_EVENT_BIRTH` + zone check | `ZONE:IsVec3InZone()` | Approach detection |
| Player exits zone | Polled | `:OnEnter/:OnLeave` | Egress detection |
| Distance to target < X | Polled via `getByName():getPosition()` | `UNIT:GetCoordinate():Get2DDistance()` | Proximity reveal |
| Altitude < X | Polled | `UNIT:GetAltitude()` | Low-flight cue |
| Speed > X | Polled | `UNIT:GetVelocityKMH()` | Sonic boom etc. |
| Heading toward target | Computed from position + velocity | `UNIT:GetHeading()` | Approach commit |
| Weapons released | `S_EVENT_SHOT` | `:HandleEvent(EVENTS.Shot)` | Gun-strafe trigger |
| Hit detection | `S_EVENT_HIT` | `EVENTS.Hit` | Reaction to damage |
| Player ejected | `S_EVENT_EJECTION` | `EVENTS.Ejection` | CSAR trigger |
| Time of day | `timer.getAbsTime()` | `:GetMissionTime()` | Dawn / dusk reactions |
| Group dead | `S_EVENT_DEAD` | `EVENTS.Dead` | Successor activation |

### State-derived triggers

| Trigger | Derivation |
|---|---|
| Player crossed line | Line A-B intersection of position vector |
| Player visible to unit | DCS line-of-sight check (`land.isVisible`) |
| Aircraft heard | Within X km AND under cloud base AND not behind terrain |
| Radar lock obtained | Units within radar arc AND emission active |
| EMCON broken | Player's radar/datalink emitting AND in coverage |
| Fuel state crossed | Player fuel < threshold (DCS `getFuel()`) |

These primitives compose into the rich reactive behaviours below.

---

## Section 2 — WW2 Reactive Scenarios

### 2a — Train strafe with reactive evasion

**Setup:** A locomotive + 6 cars on a rail line through the French countryside.
**Player approach:** P-47D / Spitfire / Typhoon ingressing toward the line.

**Reactive sequence:**
1. **Trigger:** Player altitude < 3000 ft AND distance to track < 8 km.
2. Train **whistle blows** (audio cue) — locomotive begins to accelerate.
3. **Trigger:** Player altitude < 1500 ft.
4. AAA flatcars (if present) elevate guns and begin spool-up.
5. **Trigger:** Player distance to train < 3 km.
6. Train begins **sprinting toward nearest tunnel** at top speed (~90 km/h).
7. **Trigger:** Player weapons released (`S_EVENT_SHOT`).
8. Train cars decouple — engineer attempts to abandon flak cars.
9. **Trigger:** Locomotive hit.
10. Steam vents from boiler (visual) — train slows to 20 km/h, smoke trail.
11. **Trigger:** Train enters tunnel.
12. Mission failure flag set unless damaged before tunnel mouth.
13. **Bonus reactive:** Civilian vehicles on the parallel road clear (panic dispersal).

**Variants:**
- Armoured train with anti-aircraft cars — spool-up begins at 6 km, guns engage at 4 km.
- Multi-engine consist — destroying lead loco doesn't stop following loco.
- Hospital train — large red cross painted on roof; attack = mission penalty.
- Munitions train — secondary explosions on hit chain through cars.
- POW transport — must overfly to confirm before strafing (passes show striped uniforms).
- Decoy train — empty cars; real munitions train is on parallel siding 2 km away.

### 2b — Airfield with reactive scramble

**Setup:** Luftwaffe field with 12 Bf 109s on dispersal.
**Player approach:** B-25 / Spitfire / P-47 ingress profile.

**Reactive sequence:**
1. **Trigger:** Player crosses 60 km (Freya radar detection range).
2. Airfield **siren plays** (audio cue, ATC freq) — ground crews mobilise.
3. **Trigger:** Player crosses 40 km AND altitude > 10,000 ft (high-altitude formation).
4. First 4 Bf 109s **start engines** (visible animation, audio).
5. **Trigger:** Player crosses 25 km.
6. First Schwarm rolls for takeoff (15-second taxi animation).
7. **Trigger:** Player crosses 15 km.
8. Second Schwarm starts engines; first Schwarm becomes airborne.
9. **Trigger:** Player crosses 10 km.
10. Flak batteries (88mm + Quad 20mm) begin tracking and firing.
11. **Trigger:** Player drops bombs / strafes.
12. Remaining parked aircraft are damaged (visual fires).
13. **Bonus reactive:** If player attacks at low altitude (<500 ft), takeoff is interrupted and aircraft caught on runway are sitting ducks.
14. **Bonus reactive:** If player attacks during scramble (~30s after detection), scrambling fighters can be caught at takeoff.

**Variants:**
- Decoy airfield — flak fires but no aircraft scramble; real airfield 8 km north.
- QRA scramble — only 2 fighters launch initially; reinforcement Staffel arrives 5 min later.
- Bombed-out runway — only damaged aircraft can scramble; reduced response.
- Forward staging field — additional aircraft ferry in mid-mission.
- Night scramble — searchlights activate, no fighter scramble (no night fighters).

### 2c — Bridge attack with reactive convoy

**Setup:** Stone bridge over the Vire River. Friendly armour positions east, German positions west.
**Player approach:** Typhoon / P-47 with rockets / 500-lb bombs.

**Reactive sequence:**
1. **Trigger:** Player crosses 20 km from bridge.
2. German reinforcement column begins crossing east-to-west (12 vehicles).
3. **Trigger:** Player crosses 8 km from bridge.
4. AAA on both bridge ends comes online (88mm Flak).
5. **Trigger:** Player altitude < 5000 ft AND distance < 5 km.
6. Convoy halts on bridge or attempts to clear quickly.
7. **Trigger:** Bridge span destroyed.
8. Vehicles already across continue west; vehicles east of bridge stranded.
9. **Trigger:** All convoy on the bridge at moment of destruction.
10. All vehicles count as kills; secondary explosions.
11. **Bonus reactive:** Civilian fishermen on the bridge (visible) — engagement = penalty.
12. **Bonus reactive:** Refugee column waiting on east side flees north when bombs drop.

**Variants:**
- Floating pontoon bridge — reactivation: engineer truck arrives 10 min later to repair.
- Multi-span railway bridge — destroying one span doesn't deny the line.
- Hidden parallel bridge — destroying primary reveals secondary in nearby treeline.
- Demolished by retreating Germans — bridge already down; civilians trapped on wrong side.

### 2d — V-1 buzzbomb chase

**Setup:** V-1 launches from Pas-de-Calais coast.
**Player approach:** Spitfire / Tempest at high altitude over Channel.

**Reactive sequence:**
1. **Trigger:** Mission start + 3 minutes.
2. V-1 launches with characteristic pulse-jet exhaust trail (visual + audio).
3. **Trigger:** Player visual contact (within 3 km AND clear line-of-sight).
4. AWACS / GCI confirms: "Diver, diver! V-1 your nine o'clock low."
5. **Trigger:** Player closes within 500 m of V-1.
6. V-1 begins course adjustment (slight S-turn — represents inertial guidance).
7. **Trigger:** V-1 crosses English coast.
8. London-area AAA opens up; player must break off OR risk friendly-fire.
9. **Trigger:** Player wing-tips V-1 (within 10 m).
10. V-1 destabilizes and falls (historic Tempest tactic) — counts as kill without ammo expenditure.
11. **Trigger:** V-1 reaches London target zone.
12. Mission failure; civilian casualty counter increments.
13. **Bonus reactive:** Multiple V-1s in stream — cap on wing-tip kills before next launch.

**Variants:**
- V-1 stream — 3 launches over 10 minutes; player must intercept all.
- Decoy V-1 — drone aircraft mimicking V-1; engagement = wasted ammo.
- Night V-1 — exhaust glow visible; searchlights from London ground.
- Anti-V-1 cable balloon — air defence cables in player's path.

### 2e — Bomber escort with reactive German fighters

**Setup:** B-17 stream of 12 bombers ingressing toward German target.
**Player approach:** P-51D / Spitfire escort at angels 25.

**Reactive sequence:**
1. **Trigger:** Bomber stream crosses Dutch coast.
2. German Y-Service intercepts radio chatter (text overlay).
3. **Trigger:** Bomber stream over Holland.
4. First Staffel scrambles from Twente (4 Bf 109s).
5. **Trigger:** Bomber stream within 80 km of Ruhr.
6. Second Staffel scrambles (4 Fw 190s).
7. **Trigger:** First German Staffel within 30 km of bombers.
8. Bombers drop chaff (Window) — radar degraded for fighter contact.
9. **Trigger:** Bomber stream takes first hits.
10. Damaged B-17 falls out of formation; player may need to escort straggler home.
11. **Trigger:** German fighters bingo fuel (~25 minutes).
12. Surviving Germans RTB; new Schwarm relieves them.
13. **Bonus reactive:** Bf 110 night fighters launch if mission extends past sunset.
14. **Bonus reactive:** Me 262 pair launches (alt-history) if player presence detected by radar for >15 min.

**Variants:**
- Tail-end Charlie scenario — player is rear-most fighter; Germans target trailing bombers first.
- Big Week — multi-day campaign branch where attrition affects available bomber count.
- Mosquito spoof — fast Mosquitos draw fighters away from heavy stream.
- Lone wolf interceptor — single experten ace pilot runs slashing attacks.

### 2f — Anti-shipping attack with reactive escort

**Setup:** German coastal convoy: 1 destroyer + 3 cargo ships + 2 E-boats.
**Player approach:** Beaufighter / Mosquito / Spitfire with bombs/rockets.

**Reactive sequence:**
1. **Trigger:** Player altitude < 2000 ft AND distance to convoy < 25 km.
2. Convoy lookout spots player (delayed 20s for "horizon line clearance").
3. **Trigger:** Convoy spots player.
4. Destroyer turns broadside to player — maximizes flak guns.
5. E-boats accelerate to flanking positions (15 km/h to 35 knots).
6. **Trigger:** Player distance < 10 km.
7. Heavy 88mm flak opens up at long range.
8. Cargo ships zigzag.
9. **Trigger:** Player altitude < 200 ft (mast-top attack profile).
10. Light flak (Quad 20mm) begins tracking.
11. **Trigger:** Player weapons released.
12. Smoke generators on cargo ships activate.
13. **Trigger:** First ship hit.
14. Other ships scatter on different headings.
15. **Bonus reactive:** Submarine surfaces 3 km away as cover (German Type VII ascent).
16. **Bonus reactive:** Luftwaffe coastal Bf 109s scramble to defend.

**Variants:**
- Lone freighter — easier; no destroyer escort.
- KMS Tirpitz analog — single capital ship with massive flak; attack like Op Source.
- Blockade runner — fast cargo ship attempting to break out at night.
- Hospital ship in convoy — must visually ID before attack.

### 2g — Marshalling yard / rail interdiction

**Setup:** Train yard with 3 locomotives, 30 cars, water tower, switching house.
**Player approach:** Medium altitude bomb run.

**Reactive sequence:**
1. **Trigger:** Player crosses 50 km from yard.
2. Air-raid sirens activate — civilians clear (visible animation).
3. **Trigger:** Player crosses 25 km.
4. Yard switching crews attempt to disperse rolling stock onto siding tracks.
5. AAA gunners man their stations.
6. **Trigger:** Player altitude < 8000 ft AND distance < 15 km.
7. AAA opens fire at maximum range.
8. **Trigger:** Player drops first bombs.
9. Switching crews abandon stations; remaining trains stationary.
10. **Trigger:** Roundhouse / engine shed hit.
11. Secondary explosions; chain reaction destroys parked locomotives.
12. **Bonus reactive:** Repair crews arrive 30 minutes after attack — re-strike opportunity.
13. **Bonus reactive:** Decoy yard nearby — same flak pattern but no real assets.

### 2h — Ground attack on retreating column

**Setup:** German Wehrmacht column on a road through the Falaise Pocket.
**Player approach:** Typhoon / P-47 with rockets.

**Reactive sequence:**
1. **Trigger:** Player altitude < 3000 ft AND distance to column < 15 km.
2. Column slows; vehicles begin dispersing toward treelines.
3. **Trigger:** Player distance < 8 km.
4. Vehicles attempt to reach forest cover.
5. Mounted MG34/42 teams dismount and set up flak positions.
6. **Trigger:** Player weapons released.
7. Vehicles still on road begin abandonment (crews bail out).
8. **Trigger:** Lead vehicle destroyed.
9. Column traffic jam — easier to strafe rear vehicles.
10. **Trigger:** Player overflies column at low altitude.
11. Civilian wagons (refugees) dispersed visible — engagement penalty.
12. **Bonus reactive:** Tank crews abandon vehicles after near-miss (60% chance).
13. **Bonus reactive:** Anti-tank gun towed by truck unhitches and sets up firing line.

### 2i — Recon mission with reactive flak

**Setup:** RF-51 / RAF photo Spitfire over German territory.
**Player approach:** High altitude photo run.

**Reactive sequence:**
1. **Trigger:** Player crosses border at altitude > 25,000 ft.
2. Würzburg radars track; predictive flak elevates.
3. **Trigger:** Player on photo run (specific track).
4. Heavy flak engagement — burst altitude prediction within 1500 ft of player.
5. **Trigger:** Player photo target reached.
6. Camera shutter sound (audio cue) — photo logged.
7. Decoy flak smoke (no kinetic effect) appears below player's altitude as anti-recon ploy.
8. **Trigger:** Player turns to egress.
9. Bf 109 high-altitude variant scrambles to intercept.
10. **Bonus reactive:** Camera failure (5% chance) — must re-attack from different bearing.

### 2j — Glider escort over Normandy

**Setup:** Convoy of WACO gliders + tow C-47s descending toward Sainte-Mère-Église.
**Player approach:** P-51 escort at low-medium altitude.

**Reactive sequence:**
1. **Trigger:** Mission start + 5 min (D-Day morning timing).
2. Glider stream visible; tow aircraft in formation.
3. **Trigger:** Stream over Channel midpoint.
4. Bf 109 / Fw 190 patrol scramble from Évreux (light response — most Luftwaffe is north).
5. **Trigger:** Stream within 30 km of LZ.
6. Heavy 88mm flak from Cherbourg peninsula.
7. **Trigger:** Glider release point.
8. Gliders detach from tow aircraft (visible separation).
9. **Trigger:** Glider on final approach to LZ.
10. German MG positions on hedgerows open fire.
11. **Bonus reactive:** Damaged glider crash-lands in wrong field — friendly forces scattered.
12. **Bonus reactive:** Glider lands cleanly — paratroopers visible deploying.

### 2k — V-2 launch site strike

**Setup:** V-2 launch pad in Holland; rocket erected on Meillerwagen launcher.
**Player approach:** Mosquito / Typhoon strike.

**Reactive sequence:**
1. **Trigger:** Mission start + 8 min (Russian intel report timing).
2. V-2 erection crew begins fueling sequence (visible animation).
3. **Trigger:** Player crosses 30 km.
4. Site sirens; crew evacuates rocket area; flak comes online.
5. **Trigger:** Player crosses 12 km.
6. Final fueling check; rocket ready for launch.
7. **Trigger:** Player attack imminent (8 km) AND launch sequence not aborted.
8. V-2 launches with massive flame trail (visual cue).
9. **Trigger:** V-2 launches.
10. Mission objective fails (target reaches London).
11. **Trigger:** Rocket destroyed before launch.
12. Site explosion radius increases massively (LOX + alcohol fuel).
13. **Bonus reactive:** Launching V-2 can be intercepted in low boost (high-alt fighter shot opportunity).

### 2l — Bocage CAS in Normandy

**Setup:** US 29th Division pinned by German MG positions in hedgerows.
**Player approach:** P-47 with napalm / rockets.

**Reactive sequence:**
1. **Trigger:** JTAC contact (US ground forward observer).
2. JTAC: "Smoke marking — German MG nest your two o'clock."
3. **Trigger:** Player visual on smoke marker.
4. Hedge MG team continues firing on US infantry.
5. **Trigger:** Player on attack run.
6. German team takes cover (becomes invisible from above).
7. **Trigger:** Player weapons released within 100 m of marker.
8. JTAC: "Direct hit — US infantry advancing."
9. **Trigger:** US ground forces advance to next hedge.
10. New JTAC contact: next target marked.
11. **Bonus reactive:** Friendly Sherman tank visible advancing through hedge gap created by your strike.

---

## Section 3 — Modern Reactive Scenarios

### 3a — Modern airfield with QRA scramble

**Setup:** Modern airfield (e.g., Khmeimim, Syria); Su-30s on dispersal.
**Player approach:** F/A-18C / F-15E ingress.

**Reactive sequence:**
1. **Trigger:** Player crosses 200 km (modern long-range radar detection).
2. Iskander or Bastion battery placed on Alarm State.
3. **Trigger:** Player crosses 100 km.
4. Su-30s begin engine start (animated).
5. **Trigger:** Player crosses 60 km AND speed > Mach 0.8.
6. First two Su-30s rotate; second pair starts engines.
7. **Trigger:** Player crosses 30 km.
8. S-300 / S-400 system goes from search to track-while-scan.
9. **Trigger:** Player altitude < 8000 ft.
10. Pantsir / Tor short-range systems engage.
11. **Trigger:** Player launches first weapon.
12. ECM jamming activates from rear support.
13. **Bonus reactive:** Helicopters scramble for close defense once main fighters airborne.

### 3b — Mobile SAM "shoot and scoot" with reactive concealment

**Setup:** SA-11 Buk launcher in open terrain; player has HARM.
**Player approach:** SEAD profile.

**Reactive sequence:**
1. **Trigger:** Player crosses 40 km.
2. Buk goes from "off" to "search" emission.
3. **Trigger:** Player altitude variation detected by radar (commit pattern).
4. Buk locks on; missile launch within 10s.
5. **Trigger:** Player launches HARM.
6. Buk ceases emission (radar mast lowers).
7. **Trigger:** HARM time-to-target < 10s.
8. Buk begins moving (3 km in 60s).
9. **Trigger:** Buk has moved > 2 km AND HARM lost track.
10. Buk re-emits from new position; cycle continues.
11. **Bonus reactive:** Decoy Buk emits at fake position; real Buk silent; player wastes HARM.

### 3c — Convoy with reactive dispersal

**Setup:** ISIS / insurgent convoy of 8 Toyota technicals.
**Player approach:** A-10C / F/A-18C with Mavericks / JDAMs.

**Reactive sequence:**
1. **Trigger:** Player crosses 15 km.
2. Lead vehicle radio chatter (text overlay): "Aircraft sighted!"
3. **Trigger:** Player altitude < 8000 ft.
4. Convoy scatters off road into 4 different directions.
5. **Trigger:** Player engages first vehicle.
6. Other vehicles increase speed; some ditch into culverts.
7. **Trigger:** Half the convoy destroyed.
8. Survivors abandon vehicles, attempt to flee on foot.
9. **Bonus reactive:** Civilian vehicle joins convoy mid-flight (was hostage); engagement penalty.
10. **Bonus reactive:** AA technical positioned at front; engages player at 5 km.

### 3d — Modern naval task force with layered defense

**Setup:** PLA-N flotilla; player has Harpoon / SLAM-ER.
**Player approach:** F/A-18C low-level anti-ship strike.

**Reactive sequence:**
1. **Trigger:** Player crosses 200 km (over-the-horizon radar).
2. Type 052D destroyer goes to Alarm State.
3. **Trigger:** Player crosses 100 km.
4. J-15 carrier-based fighters launch (3 minutes to orbit).
5. **Trigger:** Player crosses 50 km.
6. HQ-9 long-range SAM tracks.
7. **Trigger:** Player altitude < 200 ft.
8. Player drops below most surface radar; only short-range systems engage.
9. **Trigger:** Player launches first AShM.
10. Destroyer launches HQ-16 to engage incoming missile.
11. CIWS spools up.
12. **Bonus reactive:** Submarine torpedo launch when player closes within visual range.
13. **Bonus reactive:** ECM jamming from on-board EW system.

### 3e — Scud TEL hunt

**Setup:** Iraqi SCUD TEL erected for launch in western desert.
**Player approach:** F-15E with LANTIRN, Mavericks.

**Reactive sequence:**
1. **Trigger:** Mission start + 4 min (ELINT detected radio activity).
2. SCUD erection sequence begins (animated).
3. **Trigger:** Player visual contact.
4. TEL crew accelerates fueling sequence.
5. **Trigger:** Player altitude < 8000 ft AND distance < 15 km.
6. Mobile flak (ZSU-23-4) activates.
7. **Trigger:** Player on attack run.
8. Decision branch: launch sequence vs. abort sequence.
9. **Trigger:** Player engages within 60s.
10. SCUD destroyed before launch — primary objective achieved.
11. **Trigger:** Player attacks too late.
12. SCUD launches; visible flame trail. Mission penalty.
13. **Bonus reactive:** Multiple TELs in same area — destroying one reveals others nearby.

### 3f — Submarine prosecution

**Setup:** Diesel submarine snorkeling in coastal waters.
**Player approach:** Helicopter / S-3 Viking equivalent.

**Reactive sequence:**
1. **Trigger:** Player drops sonobuoy.
2. Sub goes from snorkel to silent dive.
3. **Trigger:** Sub detected on sonar.
4. Sub begins evasion turn at maximum speed (15 knots).
5. **Trigger:** Player drops torpedo.
6. Sub fires countermeasures (acoustic decoys).
7. **Trigger:** Torpedo close to sub.
8. Sub releases noisemaker; possible miss.
9. **Bonus reactive:** Sub launches anti-helicopter missile if surface-suite capable.
10. **Bonus reactive:** Friendly destroyer arrives to assist after 8 minutes.

---

## Section 4 — Reactive AI Behaviours

These are persistent reactive patterns, not single events.

### Adaptive enemy fighter

- **Skill ramp on player kill rate** — if player kills 2+, surviving fighters become "ace" skill tier.
- **Refusal to commit** — fighters notice player dragged a wingman into a SAM; they refuse to follow.
- **Cooperative engagement** — if 3+ fighters engaged, they coordinate beam-and-bracket maneuvers.
- **GCI cutoff** — if player is closing on bingo state, GCI calls fighters off to RTB.

### Adaptive SAM operator

- **HARM-wary** — operator turns off radar if player carrying HARM is detected by ELINT.
- **Bait-and-switch** — operator emits, lets player launch HARM, then disables and lets it overshoot.
- **Coordinated defense** — multiple sites time-share emissions to prevent persistent lock.
- **Decoy operator** — emits from fake site to draw HARMs.

### Adaptive ground forces

- **Dispersal under air threat** — vehicles spread out when aircraft heard.
- **Re-form after threat passes** — column re-forms 5 min after last attack.
- **Hedge cover** — vehicles seek treelines, become harder to spot.
- **Anti-air technical** — convoy routes around mounted AA threats.

### Reactive friendly AI

- **Wingman judgment** — wingman calls "lead, you're tasking-saturated" if player ignores 3 calls.
- **AWACS pressure-aware vectoring** — fewer simultaneous bandits called when player workload high.
- **Tanker urgency** — tanker accelerates to player when fuel state critical.
- **JTAC redundancy** — secondary JTAC takes over if primary goes silent.

---

## Section 5 — Multi-stage Reactive Chains

Reactive sequences that play out over time, creating a "live" mission feel.

### Chain R1 — The morning raid (WW2 / D-Day)

- 0:00 — Mission start. Convoy of 30 LCT crossing Channel.
- 0:03 — German radar (Mammut) detects fleet. Sirens at coastal batteries.
- 0:08 — German fighters scramble (alarm state response).
- 0:10 — Fleet within 25 km of beach. Coastal flak opens up.
- 0:12 — First wave of LCTs hit beach. Player CAS begins on hedgerows.
- 0:15 — German Bf 109s arrive overhead.
- 0:20 — German artillery (in inland positions) fires on beach.
- 0:25 — Allied counter-battery (offshore destroyer) hits artillery.
- 0:30 — German command post issues retreat order; column begins withdrawal.
- 0:35 — Player redirected to interdict retreating column.

Each step uses different trigger primitives — time-based, position-based, state-based.

### Chain R2 — The trap (Modern)

- Player ingresses toward "softer" SAM site as briefed.
- 30 km out — radar emits exactly as expected.
- 25 km out — radar suddenly stops emitting (this is unusual; player should be cautious).
- 20 km out — different radar (the "real" SAM, 30 km north of expected) lights up.
- 15 km out — player is in WEZ of unexpected SA-15.
- Reaction: HARM employment vs. expected target wastes ordnance; real threat hits player.
- Lesson: scripted "double-fake" reactive scenario.

### Chain R3 — The chase (WW2)

- Player's flight tasked with V-1 intercept.
- V-1 launches from coast on schedule.
- Player closes; V-1 reacts with course adjustment.
- Player's 20mm impact ineffective; V-1 continues.
- Player attempts wing-tip nudge.
- Successful nudge: V-1 destabilizes, falls.
- Failed nudge: V-1 continues; second V-1 launches behind it.
- Mission graded on V-1s downed before reaching London.

### Chain R4 — The ambush

- Player tasked with CAS for friendly armor advance.
- Friendly armor enters narrow valley.
- Hidden German Stug positions reveal at 1 km contact.
- Friendly tanks take losses; player must respond.
- Player engages StuG; reveals 88mm flak position.
- 88 destroyed; reveals MG nests on hedgerow.
- Each kill reveals next layer; player works through ambush.

---

## Section 6 — DCS-Native Implementation Notes

Most of these reactive scripts are achievable with DCS native triggers. A few require MOOSE.

### What DCS native handles well

- Zone-based triggers (`ZONE_RADIUS`, polygons).
- Distance checks on a polled basis.
- Group activation / deactivation.
- Time-based triggers (mission start + N).
- Event handlers (`S_EVENT_*`).
- Group AI options (ROE, Reaction on Threat, Alarm State).

### What MOOSE adds

- `SCHEDULER` for clean periodic checks.
- `SPAWN` for runtime group creation (the "reinforcement" pattern).
- `DETECTION` for AI-perspective detection (line-of-sight, range, etc.).
- `AI_A2A_DISPATCHER` for GCI-like behavior (the airfield scramble).
- `SUPPRESSION` for the "infantry takes cover" effect.
- `CARGO` for the glider/landing sequences.
- `AI_PATROL_ZONE` for reactive patrols that respond to detection.

### What BriefingRoom needs to add

- **Reactive script library** — Lua snippets in `Include/Lua/MissionFeatures/Reactive/` that can be
  conditionally included in generated missions (e.g., `TrainEvasion.lua`, `AirfieldScramble.lua`).
- **Reactive script schema** — INI database entries describing reactive scripts:
  - Trigger primitives needed (zone, distance, event)
  - Group IDs they apply to
  - Mutually-exclusive other scripts
  - Compatible mission types
- **Reserve groups marked for reactive use** — generator pre-places groups with `reactive = true`
  flag, so the random setbacks system knows these are scripted, not random.
- **Per-objective reactive option** — `MissionTemplateObjective` gets a `ReactiveScripts: List<string>`
  property; generator includes the relevant Lua at generation time.

---

## Section 7 — Reactive Script Authoring Examples

### Example: Train evasion (Lua sketch)

```lua
local TrainEvasion = {}

function TrainEvasion.setup(trainGroup, tunnelZone)
  local triggerZone = ZONE:New("TrainEvasionTrigger" .. trainGroup:GetName())
  triggerZone:SetRadius(8000)  -- 8 km
  triggerZone:SetVec3(trainGroup:GetCoordinate():GetVec3())

  SCHEDULER:New(nil, function()
    local player = UNIT:FindByName("Player")
    if not player or not player:IsAlive() then return end
    if player:IsInZone(triggerZone) and player:GetAltitude() < 1000 then
      trainGroup:SetSpeed(90)  -- accelerate
      trainGroup:RouteToZone(tunnelZone, "Off Road", 90, "Diamond")
      MESSAGE:New("Train whistle: aircraft spotted!", 5):ToAll()
      return  -- one-shot
    end
  end, {}, 0, 5)
end
```

### Example: Airfield scramble (Lua sketch)

```lua
local AirfieldScramble = {}

function AirfieldScramble.setup(parkedFlights, scrambleGroups)
  local airfieldZone = ZONE:New("AirfieldDetect")
  airfieldZone:SetRadius(60000)  -- 60 km

  local triggered = false
  SCHEDULER:New(nil, function()
    if triggered then return end
    local player = UNIT:FindByName("Player")
    if not player or not player:IsAlive() then return end
    if player:IsInZone(airfieldZone) then
      triggered = true
      MESSAGE:New("Airfield siren! Scramble!", 5):ToAll()
      for i, flight in ipairs(scrambleGroups) do
        SCHEDULER:New(nil, function()
          flight:Activate()
        end, {}, i * 30)  -- staggered scramble
      end
    end
  end, {}, 0, 10)
end
```

### Example: Convoy dispersal (Lua sketch)

```lua
local ConvoyDispersal = {}

function ConvoyDispersal.setup(convoyGroup, dispersalPoints)
  local detectZone = ZONE:New("ConvoyDetect")
  detectZone:SetRadius(15000)

  SCHEDULER:New(nil, function()
    local player = UNIT:FindByName("Player")
    if player and player:IsInZone(detectZone) then
      for i, unit in ipairs(convoyGroup:GetUnits()) do
        unit:RouteToVec2(dispersalPoints[i], 60)
      end
      return  -- one-shot
    end
  end, {}, 0, 5)
end
```

These templates show the shape — actual scripts would be authored per-mission by the generator.

---

## Section 8 — Reactive Script Categories (Index)

For quick lookup when authoring a mission:

### Air-to-ground

- Train evasion → tunnel
- Convoy dispersal
- Airfield scramble
- Bridge convoy synchronisation
- Hedgerow ambush reveals
- Marshalling yard sequencing

### Air-to-air

- QRA scramble on detection
- Bomber stream defense
- Glider escort timing
- V-1 chase reactive evasion
- Bug-out under threat

### SEAD/DEAD

- HARM-wary radar shutdown
- Decoy emitter trap
- Shoot-and-scoot relocation
- Networked silence

### Naval

- Convoy zigzag on detection
- Submarine dive on sonobuoy
- Carrier defense layered response
- AAA spool-up at horizon

### Special

- V-2 launch vs strike race
- POW transit ROE switch
- Civilian dispersal at attack
- Flak prediction at altitude

---

## Section 9 — Anti-patterns

- **Don't trigger reactions before plausible detection** — a tank shouldn't disperse before the aircraft is in radar/visual range.
- **Don't stack too many reactive triggers in one mission** — 2-4 is ideal; more than 6 feels scripted.
- **Don't forget the "no reaction" baseline** — sometimes the best reactive script is silence (lulls between events).
- **Don't make reactive scripts overpower the player** — reaction should add tension, not guarantee failure.
- **Don't use reactive scripts that require player to be told what to do** — let the world react silently; let player figure it out.
- **Don't trigger on hard distance thresholds without hysteresis** — flicker between states ruins the effect.
- **Don't apply same reactive script to multiple objects in same mission** — repeated patterns destroy immersion.

---

## Use as input for:

- **Phase 2 story-beat infrastructure** — extends to include reactive zone/distance triggers, not just objective events.
- **Phase 5 historical profiles** — historical scenarios should specify which reactive scripts apply (e.g., "1944 train interdiction → TrainEvasion + ConvoyDispersal").
- **Phase 6 LangGraph agent** — tools include "add reactive script to objective"; agent picks scripts that fit narrative.

This catalogue is intentionally broad. A typical mission will use 2-4 reactive scripts, not all of them.
The point is to make the world feel alive — to give the player the experience that the enemy is
*responding to them*, not just sitting on a marker waiting to be destroyed.
