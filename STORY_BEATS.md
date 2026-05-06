# BriefingRoom — Story Beat Catalogue

A deep catalogue of **reactive events** — story beats triggered by player action, mission state,
or temporal milestones. Distinct from random setbacks (Phase 3, probability-based) — beats here
are *deterministic responses to identifiable triggers*.

Use as the seed library for the Phase 2 story-beat infrastructure, organized by trigger.
Each beat is intentionally short — a one-line description that the generator can compile to
a Lua handler, a radio call, a unit activation, or a text overlay.

---

## Section 1 — Mission Phase Triggers

### On takeoff / airborne

- Tower: "Cleared for takeoff. Good hunting."
- Wingman calls airborne: "Two's up."
- AWACS check-in vector: "Picture clear, vector 270, angels twenty."
- Distant engine smoke from a previous sortie's loss visible on departure (visual only).
- Friendly tanker reports on station before player reaches first waypoint.
- An enemy reconnaissance UAV is spotted overhead — text overlay only.
- Civilian airliner on departure freq — flavor chatter.
- Ground crew salutes (visual prop) on the taxi out.
- Mechanical caution: one wingman reports a system warning, scrubs to RTB.
- Departure airfield experiences mortar attack 60 seconds after wheels-up.

### On crossing FEBA / border

- AWACS: "You are feet wet" / "You are now in hostile airspace."
- RWR begins receiving intermittent pulses (search radar at distance).
- Wingman: "Master arm hot."
- AWACS reports general bandit picture for the first time.
- Friendly EW aircraft begins jamming corridor.
- Forward observer report broadcasts — sets the tone.
- Civilian AWACS chatter drops away — radio silence.

### On approaching primary target (e.g., 30 nm out)

- AWACS: "Tally cor— wait, target may be repositioning."
- ELINT confirms or denies SAM emissions in target area.
- Wingman: "Padlocked SA-2 site, your two o'clock."
- Friendly UAV provides updated coordinates if target has moved.
- Forward observer: "Target is hot — rounds going downrange."
- Enemy aircraft launching from rear airbase (BDA report).
- Brief flicker of enemy radar lock — gone before commit.

### On weapons release (first ordnance)

- Wingman: "Magnum / Rifle / Pickle / Fox-3."
- AWACS: "BDA when you can, please."
- Civilian comms: panic broadcast intercepted.
- Wingman makes attack call with target ID.
- Tanker: "We've got the bingo timer running."
- Music swell or stinger (configurable for cinematic missions).
- Mission timestamp logged for post-mission scoring.

### On bingo fuel state

- Wingman: "Bingo. RTB."
- AWACS: "Tanker is at posit ANGEL, refueling now."
- Tanker: "Cleared to pre-contact."
- Home airfield: "Standby for visual approach."
- Threat warning: "Be advised — bandits 80 nm and closing during your egress."
- A wingman's fuel state is more critical than yours — they may have to RTB alone.

### On RTB

- Wingman: "Forming up. Egress 270."
- Tower: "Cleared to land 27. Wind 280 at 8."
- AWACS: "You are leaving sector. Good work."
- Friendly forces send congratulatory message on common freq.
- Civilians on Guard frequency: distress call from coastal area (potential follow-on).
- Sunrise/sunset transition begins (cosmetic).

### On landing

- Tower: "Welcome home. Taxi to parking."
- Maintenance officer broadcast: "Aircraft secured. Debrief in 30 minutes."
- Mission completion music or stinger.
- BDA confirmed by intelligence — final scoring text overlay.

---

## Section 2 — Combat Triggers

### On first enemy aircraft detected

- AWACS: "Bandit, bullseye 020 for 30, medium altitude, hot."
- Wingman: "Contact, BRAA 020/30/22, hot."
- Enemy GCI (intercepted): "Engage."
- Friendly tanker repositions away from threat axis.

### On first enemy aircraft engaged (first BVR shot)

- Wingman: "Fox-3, follow-through!"
- AWACS: "Sustaining MAR for shot."
- Enemy aircraft notch hard left (visible if tracking).
- Music: combat stinger plays once.

### On first enemy aircraft destroyed

- AWACS: "Splash one!"
- Wingman: "Good kill, lead."
- Enemy radio chatter intercept: "Five, you're alone, abort!"
- Camera flash: BDA UAV captured the shot (cosmetic only).
- An enemy fighter from rear field begins QRA scramble (90s ETA).

### On all enemy aircraft destroyed in zone

- AWACS: "Picture clear. Threat de-conflicted."
- Friendly bomber package authorized to ingress — new escort task offered.
- Wingman: "Glory hour, lead."
- Enemy intercept comms go quiet — text overlay reflects this.
- Surviving enemy ejected pilots become CSAR opportunities.

### On taking damage

- Wingman: "You're hit, lead — check fuel and engine."
- Master caution audio plays (already DCS native; this beat just adds context).
- AWACS: "Confirm able. Vector to safe airspace if needed."
- SAR helicopter pre-positions to a forward staging point.
- Tanker re-routes 20 nm closer.
- A second wingman (if available) takes lead temporarily.

### On wingman damaged

- Damaged wingman: "I'm hit! Trying to make it home."
- Lead instructs: "Two, head for [bullseye]. Three has you."
- AWACS: "We have your wingman. Continue mission."

### On wingman ejected

- Damaged pilot: "Ejecting, ejecting!"
- AWACS: "We have a chute. Mark position [coordinates]."
- CSAR helicopter dispatched from nearest base.
- New optional task offered: "Provide cover for SAR."
- Enemy ground forces begin movement toward ejection site (timer-based).
- Player squadron loses one pilot for next mission (campaign).

### On wingman killed (no eject)

- Wingman: "Two is— [cut off]"
- Lead: "Two is gone. Push it up."
- Squadron loss flagged for campaign continuity.
- Memorial flavor text on debrief screen.
- Surviving wingman becomes more conservative (degraded aggression).

### On player ejected

- Pilot biography enters POW or CSAR state (campaign branch).
- Mission ends with appropriate ending sequence.
- Optional: new mission generated from CSAR perspective.

### On gun engagement (cannon-only kill)

- Wingman: "Holy hell, lead — that was textbook."
- Squadron radio shoutout post-mission.
- Visual confetti or kill marking on aircraft (cosmetic only).

---

## Section 3 — SAM / SEAD Triggers

### On first RWR threat (non-launch)

- Wingman: "Spike! Two o'clock, search."
- AWACS: "Confirm SA-XX site, bullseye [pos]."

### On first SAM launch detected

- Wingman: "Defending! Notch right!"
- Master warning audio.
- AWACS: "Magnum from your nine — flying through."

### On HARM or anti-radiation weapon release

- Wingman: "Magnum!"
- AWACS: "Track, track."

### On SAM site destroyed

- AWACS: "Site is silent — good kill."
- Friendly bomber package permitted to advance (new task).
- Adjacent SAM site goes silent in fear (defensive emission discipline).
- Local insurgent/civilian comms intercept: "The big radar is down."

### On all SAMs in corridor neutralized

- Strike package commander: "Cleared to ingress."
- New high-value target revealed — was hidden behind SAM threat.
- Friendly UAV begins ISR sweep over target area.

### On SAM relocation detected

- AWACS: "SA-XX site has moved. Updating coordinates."
- Updated waypoint pushed to player's nav system.
- Wingman: "Crap, they're shoot-and-scoot."

### On SAM engagement under jamming

- ECM operator: "Burnthrough at 12 nm, careful."
- Friendly Growler takes a hit — degraded jamming for 60s.

### On HARM miss / failure

- Wingman: "HARM lost the track."
- AWACS: "Threat is still emitting."
- Player must reattack or reposition.

---

## Section 4 — Strike / CAS Triggers

### On JTAC contact (CAS missions)

- JTAC: "Hammer One-One, this is Warhog Six, ready for nine-line."
- Friendly position marker activated on map.
- ROE updated to permit weapons release in CAS area.

### On nine-line received

- Player must read back per ROE — text-based check-in.
- JTAC confirms or corrects: "Good copy, cleared hot."

### On laser code matched

- JTAC: "Sparkle on target."
- LGB seeker box appears on HUD (DCS native, this beat sets context).

### On bomb-on-target (laser)

- JTAC: "Direct hit. Continue with secondary target."
- Friendly ground forces begin advance (animated movement).

### On near-miss / friendly fire

- JTAC: "Cease fire! Cease fire! That was friendly!"
- Mission penalty applied; campaign reputation hit.
- ROE downgraded — visual ID required for next pass.

### On CAS target destroyed

- Friendly armor pushes forward 500 m.
- JTAC: "Targets neutralized. Stand by for next."
- Enemy reinforcement timer starts (ground push from rear).

### On JTAC down / out of comms

- AWACS: "JTAC has gone silent. Hold weapons release."
- Player must reacquire visual ID for any further drops.

### On strike target destroyed (deep strike)

- Friendly recon: "BDA confirmed."
- Enemy panic transmission intercepted.
- Friendly drone arrives for damage assessment photos.
- Local enemy radar scan increases in intensity (response).

### On strike package egress

- Surviving package: "Strike Two, off target, RTB."
- Tanker on station for cell refueling.
- Enemy rear-field aircraft begin scramble for revenge sortie.

### On bridge / structural target down

- AWACS: "Span is dropped. Crossing denied."
- Enemy ground forces begin alternative route (if generator pre-placed).
- Civilian convoy stranded on enemy side — optional moral choice.

### On runway crater hit

- Tower (intercept): "Field is closed. Diverting all traffic."
- Enemy air ops paralyzed — no further QRA scrambles for X minutes.
- Adjacent satellite airfield activates (reserve group).

### On hangar destroyed

- Visual: explosion of stored aircraft inside hangar.
- Enemy aircraft count for "stored on field" reduced.

---

## Section 5 — CAP / Escort Triggers

### On escort package ingress

- Bomber lead: "Strike One checking in."
- Player formation joins escort station above package.
- AWACS provides bogey dope filtered by relevance.

### On bandit group detected closer than escort

- AWACS: "Threats inbound to your escort, vector to commit."
- Bomber lead: "Maintain escort, please!"
- Player must decide: commit forward or stay close?

### On escort package taking fire

- Bomber lead: "Taking fire! SAMs!"
- Escort player can attempt SEAD if equipped.

### On escort package lost

- Bomber lead: "Strike One is hit! Going down!"
- AWACS: "We've lost Strike One. Disengage and RTB."
- Mission failed flag for that objective; secondary objectives continue.

### On escort completion

- Bomber lead: "Strike One, off target, going home. Thanks for the ride."
- Player formation reverts to independent ops or RTB.

### On VIP escort start

- VIP transport: "Air Force One, on your wing."
- Escort aircraft maintain position relative to VIP.
- ROE: any threat within X nm is engageable.

### On VIP threat detected

- Secret Service comms: "Threat to package, engage at will."
- Wingman: "Tally bandit. Lead, take the shot."

### On VIP delivered

- VIP: "Thanks for the ride. We owe you one."
- New optional secondary task may unlock.

### On CAP zone violation by enemy

- Wingman: "Trespasser, 270 for 50."
- AWACS: "Vector to intercept, ROE permits."

### On forced engagement (zone violator commits)

- AWACS: "He's hot — engage."
- Standard combat sequence triggers.

---

## Section 6 — Naval Triggers

### On surface contact detected

- Friendly P-8: "Surface contact, [coordinates], slow speed."
- AWACS: "Confirm surface vessel, hold fire pending visual ID."

### On visual ID required

- Player must overfly ship at low altitude.
- Wingman: "Civilian markings, lead."
- Wingman: "Frigate, hostile colors."

### On anti-ship weapon release

- Wingman: "Magnum-A, weapon free!"
- Carrier strike controller: "Track, track, breaking off."

### On ship hit / damaged

- Visual: secondary fires on deck.
- Enemy ship begins evasion maneuvers (course change).

### On ship destroyed

- Carrier: "Splash one. Continue with second target."
- Surviving small craft scatter from convoy.

### On submarine contact

- P-8: "Sub-surface contact, possible Kilo-class."
- ASW helicopter dispatched to confirm.

### On torpedo launch

- Sonar contact: "Torpedo in the water!"
- Carrier: "Defending! Defending!"
- Player must vector to ASW asset for support.

### On carrier under attack

- AWACS: "Goalkeeper, Goalkeeper — vector to carrier."
- All available CAP redirected.

### On carrier struck

- Damage state: "Carrier is hit but operational."
- Recovery cycle delayed — fuel pressure increases.

### On carrier sunk

- Mission ends with appropriate failure sequence.
- Campaign branch: all subsequent missions land-based.

---

## Section 7 — Comms / Intelligence Triggers

### On encrypted enemy transmission intercepted

- ELINT: "Captured a burst — decoding now."
- 60 seconds later: partial decode reveals enemy intent.

### On enemy AWACS detected

- ELINT: "Mainstay airborne, bullseye [pos]."
- New optional task: shoot down enemy AWACS.

### On enemy fighter bingo fuel detected

- ELINT: "Bandits running low — they may bug out."
- Enemy fighters change behavior to RTB attempt.

### On enemy commander intercepted

- ELINT: "We have the field commander on freq — engagement priority."
- New high-value target task offered.

### On HUMINT update

- Operator: "Local source confirms target moved 8 km north."
- Updated waypoint pushed to nav.

### On signal lost to friendly UAV

- AWACS: "We've lost link to Predator-One. ISR is offline."
- Player loses real-time updates for X minutes.

### On comm jammed

- Master caution: "Comms degraded — visual signals only."
- Wingman uses wing-rock or hand signals (visual cue).

### On freq change

- AWACS: "Switch to channel Bravo, comm channel Bravo."
- Player must change radio preset.

---

## Section 8 — Logistics Triggers

### On tanker on station

- Tanker: "Texaco, on station, angels twenty-five."
- Approach permitted.

### On tanker offline

- Tanker: "Sorry boys, mech issue. Offline for now."
- Alternate tanker dispatched (slower).

### On home airfield closed

- Tower: "Field closed due to attack. Divert to alternate."
- Updated nav coordinates pushed.

### On forward base captured

- Friendly forces: "Forward base secured."
- New refueling/rearming option unlocked.

### On forward base lost

- Friendly forces: "We've lost forward base — falling back."
- Refueling option removed.

### On out-of-ammo for primary weapon

- Wingman: "Bingo missiles."
- AWACS: "Cleared to break off, RTB."

### On bingo on multiple aircraft

- Wingman: "Three is joker fuel."
- Lead must decide: split fuel state RTB or together.

---

## Section 9 — Time-based Triggers

### On 5 minutes elapsed

- AWACS atmospheric check-in: "Picture nominal."
- Subtle weather transition begins.

### On 15 minutes elapsed

- Enemy CAP rotation begins (if mission long enough).
- Tanker rotates orbit.

### On 30 minutes elapsed

- Mission entering "stale" zone — enemy adjusts to player presence.
- Friendly relief flight launches from home base.

### On sunrise / sunset

- Visual: lighting transition.
- Enemy AAA effectiveness drops at dawn (if daylight transition).
- Civilian air traffic increases at sunrise.

### On weather window opens

- AWACS: "Cloud deck breaking — clear to ingress."

### On weather window closes

- AWACS: "Weather closing in — time on target now."

### On scheduled enemy activity

- 12:00 — civilian shift change (vehicles on roads).
- 18:00 — military convoy on schedule.
- 21:00 — enemy patrol changeover (predictable opening).

---

## Section 10 — Zone-based Triggers

### On entering missile engagement zone (MEZ)

- RWR: SAM lock warning.
- Wingman: "MEZ! MEZ!"
- ECM activation if equipped.

### On exiting MEZ

- Wingman: "Clear of the MEZ."
- RWR clears.

### On entering AAA threat box

- Master warning: "AAA active in this zone."
- Visual: tracer rounds in air around player.

### On entering specific named zone (geographic)

- Flavor: "You are over the Sinai Peninsula."
- Coalition radio call appropriate to region.
- Cultural/historical voice line for atmospheric flavor.

### On approaching no-fly line (border)

- AWACS: "Be advised — international border 5 nm ahead."
- ROE warning text.

### On crossing no-fly line

- AWACS: "You are in violation — return immediately."
- Diplomatic incident timer starts (campaign penalty).

### On entering kill box

- AWACS: "You are in cleared kill box. Weapons free."

### On exiting kill box

- AWACS: "Clearing kill box. Weapons hold."

---

## Section 11 — Mission-Type Specific Beats

### CAP-specific beats

- Bandit drag tactic detected: AWACS warns of pincer setup.
- Enemy GCI rotation visible — fresh fighters arriving.
- Enemy radar net "going cold" briefly — opportunity for offensive sweep.
- High-altitude bandits attempting to bracket player.
- Enemy disengagement window — chance to score multiple kills before they bug out.

### CAS-specific beats

- Friendly armor advance after target neutralized.
- Friendly infantry retreat after losing position.
- Civilian ambulance enters AO — must hold fire.
- Friendly artillery now firing over your AO — climb above 12,000 ft.
- Smoke from friendly mortar marks new target.

### SEAD-specific beats

- Enemy SAM operators spoofing emissions to bait HARMs.
- Decoy site activates — wastes player ordnance.
- Real site appears after decoy is killed — surprise reveal.
- Enemy radar going low-power on detection of HARM.

### Strike-specific beats

- Target hardening detected — secondary attack required.
- Surface explosion ignites secondary fires (visual only).
- Cookoff period after strike — danger zone for follow-on.
- Hit confirmation by recon UAV — BDA arrives 60s after strike.

### Anti-ship-specific beats

- Civilian shipping in lane — visual ID mandatory.
- Naval AAA engagement begins (visual tracer arcs).
- Sister ship begins close-in defense for escort target.
- Submarine contact mid-mission as additional threat.

### Recon-specific beats

- Photo capture confirmed text overlay.
- Enemy radar lock — defending without being able to engage (no weapons).
- Camera failure mid-mission — must complete on backup.
- Real-time intel feedback: "We see what you see."

### Escort-specific beats

- Package on station: bomber check-in.
- Package taking fire: SEAD opportunity for player.
- Package off target: returning to escort.
- Escort completed: package detaches, players free for follow-on.

---

## Section 12 — Multi-stage Beat Chains

These are sequences of beats where one triggers the next. Authored as small scripted chains.

### Chain A — Captured pilot rescue

1. Wingman ejects over enemy territory.
2. CSAR mission inserted; player must provide cover.
3. SAR helicopter en route, 8 minutes.
4. Enemy ground forces begin movement toward eject site (timer).
5. Player must engage ground forces before SAR arrives.
6. SAR helicopter on station, 60 seconds for hookup.
7. Egress under threat — possible interception by enemy CAP.
8. RTB with rescued pilot — successful chain unlocks campaign reward.

### Chain B — Diplomatic incident

1. Player accidentally crosses neutral border.
2. AWACS warns; 30-second tolerance.
3. Neutral country fighter scramble (visible on radar but does not engage).
4. If player remains in airspace, mission failed.
5. If player exits, diplomatic note in debrief.
6. Campaign-level penalty: ROE tightened next mission.

### Chain C — Enemy ace encounter

1. ELINT identifies named enemy ace airborne.
2. AWACS: "Be advised — ace pilot Ivan Petrov is up."
3. Enemy ace exhibits superior tactics (degraded by skill modifier).
4. If ace shot down, squadron mate flees in panic.
5. Campaign reward: portrait/medal added to debrief.
6. If ace shoots player down, campaign penalty.

### Chain D — Cascading SAM network

1. Player approaches outermost SAM ring.
2. Outer SAM site engages.
3. Inner SAM activates only after outer dies.
4. Innermost (high-value) SAM activates only after both outer rings down.
5. Each ring kill triggers radio call from friendly forces.
6. Final ring kill unlocks bomber package ingress.

### Chain E — Defection sequence

1. Enemy fighter signals defection on Guard.
2. AWACS confirms: "Possible defector, vector to escort."
3. Player must escort defector toward friendly territory.
4. Enemy CAP launches to intercept defector.
5. Defender duel — player must protect defector aircraft.
6. Defector lands at friendly base — campaign reward.

### Chain F — Civilian airliner emergency

1. Distress call on Guard frequency.
2. AWACS: "Civilian airliner with reported emergency. Please assist."
3. Player vectors to escort.
4. Airliner has incapacitated crew — player must talk down via radio (text choice).
5. Gradual descent and approach to friendly field.
6. Successful escort = morale boost; failure = civilian casualties.

### Chain G — Carrier defense

1. Long-range Soviet bomber detected at 200 nm.
2. CAP launches to intercept.
3. Bomber launches anti-ship missiles before kill.
4. Player must shoot down missiles in flight.
5. Carrier active defense activates if leakers get through.
6. Outcome of chain determines carrier operational status for remainder of campaign.

### Chain H — SCUD hunt

1. ELINT detects SCUD prep transmission.
2. Mission window opens: launch within 8 minutes.
3. Player must locate and destroy TEL before launch.
4. If launch occurs, follow-up task: intercept SCUD in boost phase.
5. If SCUD reaches target, campaign-level political consequence.

### Chain I — POW transit

1. Enemy convoy detected; HUMINT reveals POW transport.
2. ROE: must not engage main vehicle (POWs aboard).
3. Player must destroy escort vehicles only.
4. Friendly SOF team will recover POWs after escort eliminated.
5. POWs recovered = campaign reward (named pilots return).
6. POWs lost = campaign penalty (loss of named characters).

### Chain J — Ground assault support

1. Friendly armor begins advance.
2. Enemy ATGM positions revealed.
3. CAS strikes ATGMs.
4. Enemy reserve forces commit; new wave inbound.
5. CAS continues against second wave.
6. Friendly armor reaches objective; mission complete.

---

## Section 13 — "Surprise Reveal" Beats

Beats that flip mission state in unexpected ways.

- The "decoy" target site is the real one — emissions begin after primary is hit.
- The "real" target was already destroyed by friendly cruise missiles before player arrived.
- The shot-down enemy "fighter" is actually a manned UAV — pilot status unknown.
- A "civilian" airliner is carrying enemy commando team for airfield assault.
- The "friendly" frigate was captured 24 hours ago and is now hostile.
- The "destroyed" SAM site has a buried backup unit that emerges after first attack.
- The "fleeing" enemy convoy is a fixed-wing column waiting for player commit.
- A wingman reveals they are CIA, not military, mid-mission.
- The "AWACS" frequency is being spoofed by an enemy aircraft (fake vectors).
- The "tanker" is an enemy bomber masquerading as a refueler (intelligence failure).

---

## Section 14 — Atmospheric / Cinematic Beats

Beats with no mechanical effect — pure flavor.

- Wingman: "Hey lead, you remember Maverick?" (random Top Gun reference)
- Engine smoke from previous battles drifts across the AO.
- Distant fires from a cruise missile strike visible on horizon.
- Sun glints off canopy — wingman comments on the view.
- Civilian airliner crosses overhead at FL370 (real-world callsign possible).
- Local AM radio frequency bleeds through (real-world music if licensing permits).
- Friendly carrier deck visible at low pass on RTB — flight ops in progress.
- Burning oil wells visible in distance (Desert Storm flavor).
- Sandstorm haze over distant ridge.
- ATC approach controller chatter in native language (cosmetic only).
- Lead sings "Highway to the Danger Zone" on intercom (joke).
- Wingman: "My anniversary was last week. My wife is going to kill me."
- Squadron cat (mascot) appears on briefing screen between missions.
- ATC freq: birthday call to controller from family member (atmospheric).
- "Channel Charlie's playing the World Series back home — game six tonight."

---

## Section 15 — Failure-Mode Beats

Beats that trigger when something goes wrong.

### On primary objective failed

- Mission Commander: "Primary failed. Secondary tasking proceeds."
- Team Lead voice: "We're not done yet — let's clean this up."
- Cleanup task added: re-strike opportunity with reduced ordnance.

### On all wingmen lost

- Player solo: "I'm alone."
- AWACS: "Be advised — you are the only friendly in zone. Assist coming."
- Aggressive reinforcement scramble from rear field.

### On weapons malfunction

- Wingman: "Lead, your gun isn't firing."
- Master caution: "Gun malfunction."
- Player must work around constraint.

### On radar failure

- HUD radar drops out.
- AWACS becomes sole source of bogey dope.
- Wingman becomes lead-shooter of formation (skill-based).

### On engine flame-out

- Master caution: engine fire warning, then flame-out.
- Glide approach required.
- SAR helicopter dispatched proactively.

### On runway captured by enemy

- Tower: "Field overrun. Divert immediately."
- Updated divert coords pushed.
- Possible surprise SAM at home field on RTB.

### On loss of communications

- AWACS broadcast goes silent.
- Wingman uses visual signals only.
- Mission must complete by visual cues only.

---

## Section 16 — "Quiet Moment" Beats

Used to pace tension; gives player breathing room.

- Long stretch of clear sky during ingress; wingman makes small talk.
- Tanker top-off completes; pilot confirms full state.
- Sunrise transition during long egress; visual flavor only.
- AWACS wishes a wingman happy birthday.
- Music transition (cinematic missions only).
- Quiet 30 seconds — radio silence — before major event.

---

## Section 17 — Beat Authoring Templates

Use these as starting templates when authoring new beats:

### Template: Radio call beat

```lua
{
  trigger = "objective_complete:001",
  delay = 60,
  type = "radio",
  channel = "AWACS",
  text = "Picture clear. Cleared to next phase.",
  audio = "awacs_clear_001.ogg",
}
```

### Template: Group activation beat

```lua
{
  trigger = "objective_complete:001",
  delay = 90,
  type = "activate_group",
  group = "EnemyReinforcement_Alpha",
  text_overlay = "Bandits inbound, bullseye 270 for 50",
}
```

### Template: Task injection beat

```lua
{
  trigger = "objective_complete:001",
  delay = 30,
  type = "inject_task",
  task = {
    id = "secondary_007",
    description = "Provide CSAR cover",
    objectives = {...},
  },
}
```

### Template: Conditional beat

```lua
{
  trigger = "fuel_state:bingo",
  condition = "tanker_available",
  type = "radio",
  channel = "AWACS",
  text = "Tanker is at posit ANGEL.",
}
```

### Template: Beat chain step

```lua
{
  trigger = "previous_beat_complete:chain_A_step_3",
  delay = 60,
  type = "compound",
  steps = { ... },
  next_chain = "chain_A_step_5",
}
```

---

## Section 18 — Beat Tagging System

Each beat should be tagged for the agent / authoring system to filter:

- **Mission types**: CAP, CAS, SEAD, Strike, Escort, Recon, Anti-ship, ASW
- **Trigger type**: Phase, Combat, SAM, Comms, Logistics, Time, Zone
- **Tone**: Tactical, Cinematic, Atmospheric, Failure
- **Frequency**: Once-per-mission, Repeatable, Once-per-campaign
- **Skill level**: Easy (always present), Medium, Hard (immersion-only)
- **Theater**: Caucasus, Syria, PersianGulf, NTTR, etc., or "Any"
- **Decade**: 1970s, 1980s, 1990s, 2000s, 2010s, or "Any"
- **Coalition**: Specific (Israel/Syria), or "Any"

Example tagging:
```yaml
beat_id: csar_chain_A_step_1
tags:
  mission_types: [CAP, Escort, Strike]
  trigger_type: Combat
  tone: Tactical
  frequency: once-per-mission
  skill: medium
  theater: any
  decade: any
  coalition: any
```

---

## Use as input for:

- **Phase 2 story-beat infrastructure** — beat templates from Section 17 define the runtime schema.
- **Beat authoring** — Sections 1–11 are the seed library; pick beats appropriate per mission type.
- **Beat chains** — Section 12 demonstrates compound multi-step sequences.
- **Phase 6 LangGraph agent** — beats become the narrative atoms the agent composes from.
- **Tagging system** — Section 18 lets the agent filter beats by mission context.

This catalogue is intentionally over-supplied. Most missions should use 3–8 beats, not 80.
The point is to have a deep library so each mission feels different.
