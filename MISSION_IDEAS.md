# BriefingRoom — Creative Idea Bank

A wide-ranging catalogue of story beats, setbacks, behaviours, tasks, twists, and scenarios.
Use as inspiration for the story-beat infrastructure (Phase 2), random setbacks (Phase 3),
historical profiles (Phase 5), and the LangGraph agent's narrative library (Phase 6).

Entries are deliberately concise — short enough to fit in a Lua event table, evocative
enough to spark a generator preset.

---

## 1. Story Beats — Reactive (triggered by objective completion or player action)

### After destroying primary target

- Wingman radio: "Good hits. Forming up — fence out."
- Enemy CAP scrambles from rear airbase in response — 90-second delay.
- Friendly recon drone confirms BDA in radio call.
- Civilian comms intercepted: panic on enemy frequencies (text overlay).
- Surviving enemy vehicles flee toward nearest village; new "intercept retreating column" task offered.
- Secondary explosions (cookoffs) continue for 60 seconds — visual + audio.
- AWACS announces follow-on tasking only after target confirmed destroyed.
- Enemy ground forces switch to alarm state Red across the entire map.
- Local SAM operators activate previously-dark search radars in panic.

### After taking damage

- Wingman: "You're trailing fuel — RTB?"
- AWACS offers alternate divert field if home base too far.
- SAR helicopter pre-positions to a forward staging area "just in case."
- Enemy fighter pilots get cocky — increased aggression on remaining bandits.
- Difficulty drop: enemy SAMs change to Alarm State Green for 90 seconds (regrouping).

### After shooting down enemy aircraft

- Surviving wingman of the kill flees instead of engaging — already authored as `EvadeFireAndAttack` once Bug 2 fixed.
- Enemy GCI vectors a fresh interceptor pair to investigate.
- Friendly forces send congratulations on common freq.
- ELINT operator confirms callsign of the downed pilot — hint at named "ace" enemy mid-campaign.
- Search & rescue craft from enemy side launches to recover their pilot.

### After completing escort objective

- Escorted package transmits a coded "package safe" message.
- Tanker drops out of orbit and heads home — gives players a hard fuel deadline.
- Weather worsens at home base (forces alternate landing decision).

### After failing an objective (unit lost / target survived)

- AWACS: "Negative on target — tasking is being reassigned."
- New cleanup task added: a re-strike opportunity with reduced ordnance assumption.
- Enemy propaganda broadcast intercepted (text overlay) — morale flavor.

### After clearing all SAM threats in zone

- Bomber package now permitted to ingress (reveals new escort/cover task).
- Friendly UAV crosses border to start ISR sweeps.
- Enemy radar net silent for 5 minutes (confirmed by AWACS) — quiet window.

---

## 2. Random Setbacks — Mid-mission, probability-based

### Intelligence revisions

- "Revised intel — target count is doubled."
- "Disregard previous brief — target is at the secondary site, 14 km north."
- "Imagery now shows target is a decoy. Real target identification in progress."
- "Target identified as a hospital convoy — abort weapons release."
- "Target had departed before strike package arrived. Re-tasking."
- "Suspected weapons depot is actually a fuel storage site — increased explosion radius."
- "Target's escort is heavier than expected — additional Manpads reported."
- "ELINT detected an enemy AWACS that was not in original brief."

### Threat additions

- "Bandits — bullseye 270 for 60, medium altitude, hot."
- "Manpads team reported in your egress corridor."
- "Bear-J ELINT aircraft in your area — assume your comms are jammed."
- "Enemy fighters launched on QRA, ETA your AO 4 minutes."
- "Naval surface contact reports SA-N-7 launches at altitude — check threat warning."
- "Mobile SAM relocated overnight — last known position is stale."
- "Civilian airliner has strayed into the AO — visual ID mandatory before BVR shots."

### Threat reductions / friendly help

- "Strike Eagles 30 minutes ahead of you cleared most of the SAM belt."
- "Friendly SOF team marked the target with a laser — your bombs are looking for sparkle."
- "Naval Tomahawk strike preceded you — secondary fires already in target area."
- "EA-18G Growlers up — enemy radar systems experiencing severe degradation."
- "Tanker is loitering 50 nm closer than briefed — extra range available."

### Logistics setbacks

- "Tanker has gone offline due to mechanical — divert to alternate or RTB."
- "Home airfield runway closed — divert to forward strip."
- "Wingman ejected over enemy territory — CSAR mission inserted."
- "ROE update: weapons hold until further notice. Hold."
- "ROE update: weapons free. Engage at your discretion."
- "Datalink lost — visual identification required for engagement."
- "RWR malfunction — assume you have no SAM warning."
- "Friendly artillery is firing over your egress route — climb above 12,000 ft."

### Weather/environment

- "Sandstorm rolling in over target area — laser may not be reliable."
- "Cloud deck dropped to 5,000 ft over target."
- "Lightning storm developing in egress corridor."
- "Wind shift at home base — runway change to 27."
- "Heavy fog at primary landing site — divert to alternate."

### Surprise reveals

- "An enemy AEW aircraft was hiding in the radar shadow of the mountain range."
- "Truck convoy revealed to be SCUD TELs as they arrive on station."
- "What looked like a decoy SAM site is actually a real one — radar just lit up."
- "The 'destroyed' battery has come back online — likely a second launcher."
- "Civilian fishing boats are armed — small craft swarm reported."
- "POWs in target compound — abort weapons release on the main building."

### Player resource pressure

- "You have 10 minutes before package egress window closes."
- "Enemy fighters reaching extended range — they will turn cold in 90 seconds (use it or lose it)."
- "Tanker fuel state critical — last opportunity for top-off."
- "Radar lock on you — defending now."
- "You are bingo fuel by 2,000 lbs — RTB immediately."

---

## 3. Twists & Complications — Narrative

- The friendly artillery you were told to support has been **captured** — those vehicles are now hostile.
- The downed pilot you're escorting CSAR for is **a defector**, not a friendly.
- The convoy you're tracking is **carrying a high-value POW** — destroying it kills a friendly.
- Your "intel source" turns out to be a double agent — the real target was always somewhere else.
- The target factory was never producing weapons — it's a propaganda staging facility.
- One of your wingmen has been **flagged for desertion** — they will RTB early without warning.
- The enemy aircraft is flying with civilian transponders — visual ID mandatory.
- A friendly Aegis cruiser has misidentified you as hostile — break lock immediately or be engaged.
- You are spotted by a satellite pass in 6 minutes — finish ingress before then or be tracked.
- A SCUD launches from the AO mid-mission — you have 90 seconds to intercept its boost phase.
- Enemy paratroopers drop on a friendly airbase — divert from primary task to defend.
- A civilian airliner declares emergency in your AO — you must escort it to safety.
- Friendly armor unit is encircled — your CAS is the only support they have.
- The enemy's "second wave" is actually a feint — the real attack is on your home base.

---

## 4. New Mission Tasks / Objective Types

### Air-to-air

- **Defensive CAP under EMCON** — no radar emissions, vector by AWACS only.
- **Sweep & Sanitize** — clear an area before bomber package transits, no engagement after the window.
- **Intercept VIP transport** — escort or shoot down depending on coalition.
- **Tanker defense** — orbit a friendly KC-135 and engage incoming threats.
- **AEW protection** — defend a single high-value E-3 from MiG-31 long-range shots.
- **Bait & Drag** — lure enemy CAP into a SAM trap.
- **CAP under jamming** — friendly jamming aircraft creates a corridor; players must operate within it.
- **Dogfight tournament** — mission won by highest k/d in a fixed-time furball.

### Air-to-ground

- **Time-on-target strike** — hit target in a 30-second window or fail.
- **Cluster denial** — drop munitions to deny terrain, not destroy specific units.
- **Convoy ambush** — attack only after the convoy enters a marked kill zone.
- **Bridge destruction with civilian traffic** — wait for civilian vehicles to clear.
- **Sequential strike** — hit targets in a specific order to maximize secondary damage.
- **Tank plinking** — destroy specific vehicles in a column, ignore others.
- **Hangar deconstruction** — destroy aircraft in shelters before they launch.
- **Airfield denial** — crater the runway without destroying the control tower.
- **POW rescue support** — destroy guard towers without hitting central building.

### Specialized

- **Forward Air Controller (FAC-A)** — mark targets for following packages, no weapons release.
- **Buddy Lase** — designate for another flight's LGBs.
- **Radio relay** — orbit a position to relay comms for ground forces.
- **ECM corridor** — fly an EW aircraft pattern that protects strike package.
- **Photo recon** — fly a precise track over targets at fixed altitude/speed.
- **Show of force** — supersonic low-pass over enemy positions to trigger surrender.
- **Defensive scrambles** — react to alerts launched mid-orbit.

### Naval

- **Anti-ship strike with civilian shipping in lane** — visual ID required.
- **Carrier defense from missile salvo** — intercept incoming AShMs in flight.
- **Submarine prosecution** — drop torpedoes on a sonar contact provided by friendly P-8.
- **Tanker convoy escort** — 1980s Iran-Iraq style.

### Multi-stage

- **CAP → CAS handoff** — finish CAP, then drop on hand-marked targets afterward.
- **Strike → BDA recon** — hit target, then return to photograph results.
- **Escort → independent ops** — escort bomber out, then conduct a fighter sweep on RTB.
- **CAS → MEDEVAC escort** — clear LZ, then escort medical helicopter out.

---

## 5. New AI Behaviours

### Enemy fighter behaviours

- **Bug-out at 30%** — RTB to nearest airbase when wingman is downed.
- **Drag tactic** — feign flee to draw player into SAM trap.
- **Pincer** — split into two groups attempting to bracket player.
- **Defensive crank** — keep nose 30° off-axis to player to maximize lookdown radar shots.
- **Cold drag, hot turn** — extend cold then turn hot at 25 nm for surprise BVR.
- **Wall formation** — engage as a four-ship line abreast for max lock probability.
- **Out-of-fuel cruise** — flee at high alt slow speed when bingo, not full burner.
- **Coordinate with GCI** — only engage with explicit GCI vector, otherwise loiter.

### Enemy SAM behaviours

- **Shoot and scoot** — fire one missile, then move 5 km before re-emitting.
- **Salvo on reaction** — wait for player to commit hot, then full battery launch.
- **Bait emission** — radiate then go dark when locked, force player into HARM commit.
- **Networked silence** — entire battery dark until adjacent battery is hit.
- **Decoy operation** — fake site (no actual launcher) emits to draw HARMs from real site.

### Enemy ground behaviours

- **Dispersion on contact** — vehicles scatter from convoy to nearby treelines.
- **Fortify** — vehicles dig in (set immobile but harder to detect) after first strike.
- **Surrender** — units with morale < threshold abandon vehicles after explosions nearby.
- **Counter-attack** — reserves push toward friendly position when CAS detected overhead.
- **Withdraw** — units retreat toward home edge of map when commander vehicle destroyed.

### Friendly AI behaviours

- **Wingman refuses risky shot** — calls out lock but won't fire when over civilian area.
- **Wingman initiative kill** — calls "Fox-2" without prompting on bandit of opportunity.
- **AWACS pacing** — vectors more aggressively when player is task-saturated.
- **Tanker reposition** — KC-135 moves orbit closer when player is fuel-critical.
- **Friendly SAR initiative** — launches without explicit player request when ejection detected.

### Civilian/Neutral

- **Airliners on flight plan** — civilian traffic on real airways crosses AO.
- **Fishing boats** — neutral surface contacts in maritime missions.
- **Refugee columns** — civilian vehicles on roads (engagement = mission failure).
- **Press helicopters** — circle dramatic events; engagement triggers diplomatic incident text.

---

## 6. New Mission Features / Conditions

### Brief-time conditions

- **EMCON Yellow** — no active emissions until weapons release.
- **No Drop / Show of Force only** — ROE forbids weapons; mission graded on intimidation effects.
- **Dual key release** — weapons release requires AWACS confirmation each shot.
- **Civilian casualty cap** — mission fails if civilian losses exceed threshold.
- **Fuel state requirement** — must land with > X % fuel.
- **No external stores at landing** — must expend or jettison ordnance before RTB.
- **Radio discipline** — text overlay penalty for excessive comms.
- **Dawn-light only** — must complete strike before sunrise (specific time window).

### Mid-mission injects

- **POTUS recall** — order to abort all offensive actions, RTB.
- **Frequency hop** — comms switched to backup channel mid-mission.
- **IFF challenge** — IFF code change pushed mid-flight, must update or be engaged.
- **Mission upgrade** — additional ordnance authorized; second target added.

### Environmental

- **Solar interference** — radar degraded for 60-second window.
- **GPS jamming zone** — INS only inside marked area.
- **Volcanic ash plume** — hard altitude ceiling around active volcano.
- **Sandstorm window** — visual targeting unavailable for X minutes.
- **Northern lights** — IR sensor degradation at night, high latitude scenarios.

---

## 7. Comms & Intelligence Events

- **Intercepted enemy comms** — text overlay reveals enemy intentions.
- **Encrypted burst transmission** — partial decode reveals next target.
- **HUMINT update** — local agent reports a high-value target moved.
- **SIGINT alert** — ELINT detects new emitter type in AO.
- **Press leak** — civilian news broadcast reveals enemy reaction to your strike.
- **Diplomatic cable** — enemy nation considers peace; further strikes may end campaign early.
- **Enemy propaganda** — false claim of shooting you down (text flavor only).
- **Coalition partner concern** — message that an ally is reconsidering support.

---

## 8. Logistics & Operational Events

- **Munition shortage** — next sortie has reduced loadout options.
- **Squadron loss** — a wingman from previous mission is permanently lost (campaign).
- **Replacement pilot** — wingman is "fresh" — degraded AI skill for one mission.
- **Maintenance issue** — random aircraft system failure (gun, radar, IFF) at start.
- **Weather divert** — alternate field becomes primary mid-flight.
- **Carrier ops** — mission tied to recovery cycle (must land in window).
- **Forward arming and refueling** — option to land at FARP for fast turn.

---

## 9. Historical Scenario Hooks

### 1973 Yom Kippur (Israel/Syria/Egypt)

- SCUD launches from Egypt — boost-phase intercept missions.
- SAM-6 surprise debut — no RWR warning for first encounter.
- Israeli air superiority over Sinai — large CAP missions vs MiG-21s.
- Mount Hermon reconnaissance — photo recon under SAM threat.

### 1982 Bekaa Valley (Israel/Syria)

- E-2C Hawkeye GCI for Israeli F-16/F-15s vs Syrian MiG-23/21s.
- Wild Weasel SAM suppression with HARM precursor weapons.
- Airfield strike on Syrian forward bases.
- BQM-74 decoy missions to bait Syrian radars.

### 1986 El Dorado Canyon (USAF/USN vs Libya)

- Long-range F-111 strike with KC-10 tanking from UK.
- A-6 strike on Tripoli at night.
- F-14 CAP over Gulf of Sidra.
- SA-5 evasion mission profile.

### 1988 Operation Praying Mantis (US Navy vs Iran)

- Anti-ship strikes against Iranian frigates.
- A-6 SLAM strike on oil platforms.
- F-14 CAP over carrier group with Phantom F-4 threats.

### 1991 Desert Storm

- SCUD-hunting in western Iraq (low light, infrared search).
- F-117 Baghdad strike at night, navigation by INS.
- A-10 tank-plinking on retreating armor.
- Highway of Death AI/AGM-65 strikes.
- Wild Weasel against KARI air defense network.

### 1995 Deny Flight / Deliberate Force (Bosnia)

- No-fly zone enforcement against helicopter incursions.
- Strike on Bosnian Serb ammunition depots with strict ROE.
- Pilot rescue (O'Grady-style) deep-penetration CSAR.

### 1999 Allied Force (Kosovo)

- F-117 Serbian air defense penetration (and one shootdown scenario).
- Apache reposition under heavy SAM threat.
- B-2 strike via long-range tanking.
- Anti-MUP convoy interdiction in Kosovo.

### 2003 Iraqi Freedom

- TLAM and air-launched cruise missile strikes on command bunkers.
- F-16 SEAD escort for B-1 strike packages.
- A-10 CAS for Marine push to Baghdad.
- F-14 final operational missions before retirement.

### Cold War / hypothetical

- Soviet Backfire raid on NATO carrier group — F-14 outer air battle.
- Fulda Gap CAS as Soviet armor crosses border.
- Norwegian Sea ASW with Bear-F overflight.
- SR-71 escort over Baltic.

### Korean War era

- F-86 vs MiG-15 over MiG Alley with high-G turn-rate fights.
- B-29 escort against MiG-15 interceptors.
- Yalu river ROE (no crossing).

### Vietnam War

- Linebacker II B-52 escort against SA-2.
- F-105 Wild Weasel against early SAMs.
- Walleye/AGM-12 Bullpup precision strike on bridges.
- Steel Tiger night interdiction on Ho Chi Minh trail.

### Falklands

- Sea Harrier vs Mirage III/Skyhawk over San Carlos.
- Black Buck Vulcan strike with extensive tanking.
- Anti-ship strike on Royal Navy frigate (Argentine perspective).

---

## 10. Player Choice Points

- **Engage or evade?** — bandit beyond brief's ROE — engagement opens follow-on tasks but consumes fuel.
- **Strike primary or secondary?** — both are available, but only one gets full BDA confirmation.
- **Stay or RTB?** — wingman ejected; staying for SAR support means less fuel for own egress.
- **Stick to brief or deviate?** — moral choice (e.g., civilian vehicle near target — drop or hold?).
- **Take the shot or wait?** — ROE permits, but waiting yields better geometry.
- **Tanker or land?** — bingo fuel — top off and re-engage, or RTB for next mission?
- **Lead or wing?** — campaign branch where a flight composition swap changes mission profile.
- **Rescue or pursue?** — divide resources between CSAR and continued attack.

---

## 11. Consequence Chains (Campaign-level)

- Strikes on infrastructure → less enemy CAP availability in subsequent missions.
- Civilian casualties → ROE tightened in next mission.
- Wingman lost → degraded AI in next mission (fresh pilot).
- Successful early SEAD → high-value strike unlocked.
- Failed escort → the bomber package unavailable for future missions.
- Diplomatic consequence → coalition partner withdraws support (loss of certain unit types).
- Captured pilot → CSAR mission inserted later in campaign.
- Successful SOF support → new HUMINT-driven targets unlocked.
- Naval engagement won → carrier moves closer, reduced fuel pressure.
- Naval engagement lost → carrier withdraws, all subsequent missions land-based.

---

## 12. Atmospheric / Flavor Beats (no mechanical effect)

- Wingman calls Maverick/Goose-style banter on intercom.
- Pilots from a downed helicopter visible parachuting near AO.
- Civilian airliner crosses overhead at FL370 — visual chaff.
- Airfield ground crew waves on takeoff (visual prop).
- Burning tank wreckage from previous battles dots the AO.
- Rain-streaked HUD on weather missions.
- ATC chatter from nearby civilian field bleeds through on Guard.
- Friendly radio: "see you at the bar" before going off freq.
- Mission start with national anthem playing on intercom (cosmetic).

---

## 13. "Wild" Ideas — Speculative / Non-traditional

- **Defection** — an enemy pilot offers to defect mid-mission; choose to escort or shoot down.
- **Mid-air refueling under fire** — tanker is in threat zone, must defend it while topping off.
- **Capture the airfield** — an airbase is contested; outcome flips between friendly/enemy mid-mission.
- **Dogfight on rails** — scripted ace fight where named enemy is unusually skilled.
- **VIP escort with public eye** — diplomatic flight escorted while press helicopters film.
- **Operation Babylon** — strike on a single hardened structure deep in enemy territory.
- **Submarine launched threat** — TLAM equivalents from enemy submarine surprise launch mid-mission.
- **Cyber attack** — friendly comms suddenly drop, datalink disabled, must complete by visual only.
- **Joint coalition mission** — flight is multinational with specific national ROE per pilot.
- **Time-pressure DEAD** — eliminate SAM site before friendly bomber package reaches it (timer).
- **Ace farming** — track a named enemy ace across multiple missions; killing him unlocks specific reward content.
- **Pilot biography flavor** — wingman has a "background" — wife, hometown, voice changes when pressured.
- **Fuel diplomacy** — neutral country denies overflight; route is forced to stretch fuel.
- **Sandstorm over target** — laser unreliable; switch to visual delivery or abort.
- **Rescue civilian aircraft** — escort an airliner whose pilot has been incapacitated (talk-down landing).
- **Anti-pirate strike** — small craft with hostages — requires precision and visual ID.
- **POW transit** — track and photograph a known POW transport without engaging.
- **Naval landing support** — protect a marine landing from air and SAM threats simultaneously.
- **Decoy strike** — your strike is the diversion for the real package elsewhere.
- **Red on red** — two enemy factions are engaging each other; intervention rules ambiguous.
- **Diplomatic incident risk** — accidentally crossing into a third country's airspace ends the campaign.

---

## 14. Failure-mode beats (when things go wrong)

- **Bad weather divert** — divert field is also fogged — must hold and pray.
- **Fuel emergency** — engine flameout requires glide approach.
- **Battle damage degradation** — gradual hydraulic loss over time post-hit.
- **Wingman death** — voice disappears from intercom, callsign list reduced.
- **Captured friend** — radio intercept of POW interrogation in next mission.
- **Mission abort** — campaign branch where the entire mission is recalled mid-flight.

---

## 15. Generator Hooks / Plumbing-aware Ideas

These are ideas that require small generator changes, not just authoring.

- **Reserve groups by role** — generator pre-places "ambush", "reinforcement", "decoy" groups that the random setbacks system can activate.
- **Conditional radio bank** — mission file includes a bank of unkeyed radio messages tagged by event type, played at runtime.
- **Pilot persona table** — each generated wingman has a name, voice, and one quirk (refuses gun shots, always calls bandits early, etc.).
- **Branching brief text** — briefing includes "if X happens, do Y" sections that runtime can collapse based on triggers.
- **Per-mission flavor JSON** — historical profile contributes a small JSON of flavor strings (callsigns, place names, slang) to the radio system.
- **Map of "reaction posts"** — pre-computed positions where reinforcement spawns make sense (so reserve activation looks intentional).
- **Conditional unit pools** — historical profile narrows unit selection (1980s Syria → MiG-21/23 only, no MiG-29).

---

## 16. Anti-pattern / Things to Avoid

- Don't add events that fire on a fixed timer regardless of context (player notices instantly).
- Don't reveal "twists" in the briefing — let them happen at runtime.
- Don't stack random setbacks back-to-back; cap at one per N minutes.
- Don't let setbacks make missions impossible — always have an "out."
- Don't deliver narrative through wall-of-text overlays during combat — keep mid-mission text terse.
- Don't reuse the same setback twice in one mission.
- Don't have story beats that require player to know obscure DCS knowledge to react to.

---

## 17. DCS Map-Specific Scenarios

Scenarios authored to specific DCS World theaters. These leverage actual map geography,
named airfields, and terrain features.

### Caucasus

- **Russo-Georgian skirmish (2008)** — Su-25/Su-27 strikes on Georgian armor near Tskhinvali; F-15C aggressor counterstrike from Vaziani.
- **Sochi air defense** — CAP over the Black Sea coast against bomber raid, S-300 belt support.
- **Krymsk to Mineralnye Vody corridor** — low-level interdiction along the Caucasian foothills.
- **Tbilisi airfield strike** — deep strike package from Krasnodar with multi-stage SEAD.
- **Black Sea fleet protection** — F-14B CAP for Soviet bomber regiment defense.
- **Kobuleti SAM belt** — Wild Weasel sweep against pre-Cold War SA-2/SA-3 sites.
- **Sukhumi airfield seizure** — A-10C CAS for paratrooper drop on contested field.

### Syria

- **Bekaa Valley 1982 turkey shoot** — F-4E strike package on Syrian SAM belt, recreating the 80-kill day.
- **Damascus international night strike** — F-117/F-15E equivalent strike on hardened command bunkers.
- **Golan Heights CAS** — A-10C / Su-25 supporting Israeli/Syrian armor along the line of separation.
- **Mount Hermon recon** — photo recon mission over the elevated SIGINT post (RF-4E or Su-25 with recon pod).
- **Latakia naval strike** — anti-ship strike on Russian/Syrian frigates in the eastern Mediterranean.
- **Palmyra strike (modern)** — F/A-18C strike on ISIS positions near the Roman ruins, no-strike list mandatory.
- **Aleppo evac escort** — Mi-8/UH-1H civilian rescue under SA-7 threat.
- **Cyprus to Syria long leg** — Mirage 2000C / Eurofighter scrambled from Akrotiri RAF for QRA.
- **Tabqa dam protection** — escort an A-10 strike package against ISIS technicals attacking the dam.

### Persian Gulf

- **Operation Praying Mantis (1988)** — F-14A CAP for A-6 strike on Iranian oil platforms (Sirri, Sassan).
- **Iran-Iraq tanker war** — F-14A defending a tanker convoy in the Strait of Hormuz from F-4E/Mirage F1.
- **Bandar Abbas CAP** — Iranian F-14 (with Iran's actual operating base) defending against US strike.
- **Khasab to Larak gauntlet** — anti-ship strike through the strait with patrol boat swarm.
- **Khark Island oil terminal** — strike against the largest Iranian oil export facility.
- **Bushehr nuclear facility (hypothetical)** — F-15E deep strike on hardened bunkers.
- **Qeshm Island recon** — JF-17 / Mirage F1 photo recon under SA-6 threat.
- **UAE coastal CAP** — modern F-16 / F-15 defensive patrol from Al Dhafra.

### Nevada (NTTR)

- **Red Flag aggressor sortie** — F-5E / MiG-21bis aggressor squadron flying out of Nellis vs. F-15C Blue Force.
- **Groom Lake intercept** — UFO scenario / classified asset intercept from Tonopah.
- **Caliente low-level route** — F-15E low-level strike along the actual Sally Corridor.
- **Creech UAV op** — MQ-9 equivalent ISR sweep over training ranges.
- **Lake Mead diversion** — emergency landing at Henderson with battle damage.

### Normandy

- **D-Day morning beach strike** — Spitfire / P-51 ground attack on Pointe du Hoc gun positions.
- **V-1 buzzbomb intercept** — Spitfire / Mosquito intercept along the Channel.
- **Bridge denial at Caen** — Spitfire / Typhoon strike on Tiger panzers crossing.
- **Falaise Pocket close** — fighter-bomber on retreating German column.
- **Glider drop escort** — Spitfire CAP over WACO glider landings near Sainte-Mère-Église.
- **Bf 109 vs Spitfire furball over Channel** — pure dogfight scenario.

### The Channel

- **Battle of Britain bomber intercept** — Spitfire scramble from Manston against Heinkel He-111 raid.
- **Cap de la Hague radar strike** — RAF strike on early German Freya radar site.
- **U-boat pen attack** — Mosquito / Beaufighter strike on Lorient (geographic placement).
- **Escort to Berlin equivalent** — long-range P-51 escort for B-17 raid (use map edge for staging).

### Mariana Islands

- **Modern China-Taiwan flashpoint** — F-14B/F/A-18C carrier ops defending Guam from PLA-AF strike package.
- **Guam strategic strike** — long-range bomber raid on Andersen AFB from off-map.
- **Tinian recovery** — modern carrier recovery cycle, weather-affected approach.
- **Saipan air superiority** — F-15C CAP against modern J-11 / J-20 (mod) over disputed islands.
- **Pacific WW2** — Hellcat/Corsair ground attack on Saipan / Tinian (using mod aircraft if available).
- **B-29 Tinian strike escort (1944)** — escort role from Saipan to Tinian-staged bombers.

### South Atlantic (Falklands)

- **Black Buck Vulcan run** — escort/SEAD support for a long-range strike from Ascension equivalent (off-map).
- **San Carlos amphibious defense** — Sea Harrier / F-14A defending the landing fleet from Mirage III / Skyhawk.
- **Stanley airfield strike** — A-4 / Mirage F1 raid on the contested airfield.
- **HMS Sheffield analog** — anti-ship Exocet equivalent strike on a Royal Navy frigate.
- **Pebble Island commando raid** — escort for SAS airborne assault on Pucará positions.
- **Argentine carrier intercept** — SHAR / F-14 intercepting an A-4 strike package from the 25 de Mayo.
- **Antarctic emergency** — modern long-range SAR scenario for downed scientific aircraft.

### Sinai

- **Yom Kippur 1973 day-one** — F-4E / MiG-21bis dogfights over the canal as the Egyptian crossing begins.
- **Bar-Lev Line CAS** — Mirage IIIC / F-4E ground attack on Egyptian armor crossing the canal.
- **SA-6 Kvadrat ambush** — Israeli A-4 / F-4 caught by the SAM-6 surprise (historical).
- **Suez crisis 1956 (alt history)** — Mystère / Mirage III strikes on Egyptian airfields.
- **Operation Mole Cricket** — 1982 SEAD-like package against Egyptian SAM belt (alt-history Sinai variant).
- **Gulf of Aqaba naval intercept** — anti-ship strike on Egyptian missile boats.

### Kola

- **Norwegian Sea Cold War** — F-14A / Tomcat outer air battle vs. Tu-22M Backfire raid on NATO carrier.
- **Murmansk strike (alt-history WW3)** — F-15E deep strike on the Northern Fleet's home port.
- **Bear-F intercept** — MiG-31 / F-14 long-range intercept of Soviet maritime patrol over the Barents.
- **Olenya bomber field strike** — F/A-18C anti-bomber strike before regeneration.
- **NATO carrier defense Bjørnøya** — Su-33 / MiG-29K vs. F/A-18C over the Bear Island gap.
- **Kola Peninsula SCUD hunt** — F-15E precision strike on mobile launchers north of the Arctic Circle.
- **GIUK gap ASW** — P-3 / P-8 equivalent submarine prosecution.

### Afghanistan

- **Soviet-Afghan 1986** — Mi-24P / MiG-21 strikes on mujahideen positions; SA-7 / Stinger threat after 1986.
- **Salang Pass interdiction** — Su-25 / Mi-24P CAS in the high-altitude pass.
- **Bagram defense** — modern AH-64D defending Bagram perimeter against Taliban infiltration.
- **Kabul airlift** — escort for civilian evacuation (2021 scenario).
- **Khost mountain strike** — F-14A long-range strike (1980s alt-history US intervention).
- **Panjshir Valley CAS** — Su-25 / A-10C close support in the deep valley terrain.
- **Spin Boldak border** — JF-17 / F-16 strike on cross-border insurgent staging.

### Iraq

- **Desert Storm opening night** — F-117 / F-15E precision strike on Baghdad, no-fly enforcement.
- **Highway of Death** — A-10A tank-plinking on retreating Iraqi armor.
- **Karbala gap CAS** — A-10C / F/A-18C support for the V Corps push north (2003).
- **Tikrit hardened bunker strike** — F-15E / F-117 GBU-28 deep strike.
- **Al-Asad Airbase strike** — F-117 / F-15E strike on Iraqi Mirage F1 base.
- **Mosul ISIS strike (2017)** — F/A-18C / F-16C strike with strict ROE in urban area.
- **Erbil CAP** — modern F-16C defensive patrol over Kurdish territory.

### Germany Cold War

- **Fulda Gap CAS** — A-10A / Su-25 supporting the line as Soviet T-72 columns push west.
- **Ramstein strike** — Su-24 strike on NATO main hub (Soviet perspective).
- **Berlin corridor enforcement** — F-4E intercepting MiG-23 over the air corridors.
- **Bitburg scramble** — F-15A QRA against Su-27 incursion.
- **East-West border violation** — Mirage F1 / F-104 visual ID intercept.
- **Templin airfield strike** — A-10A / F-16A strike on East German MiG-29 base.

---

## 18. DCS Module-Specific Mission Profiles

Mission profiles authored to specific aircraft modules — leverages each module's signature systems.

### F-14A/B Tomcat

- **AIM-54 Phoenix shootout** — long-range BVR scenario where the Phoenix's massive range matters (Bear/Backfire intercept).
- **Op Praying Mantis** — strike escort from the Enterprise battle group (1988).
- **Cold War carrier intercept** — outer air battle CAP defending the Forrestal class.
- **Iranian Tomcat CAP** — Iran's actual F-14A flying defensive patrols over Bandar Abbas.
- **Top Gun training scenario** — multi-bogey BFM training over the Pacific.

### F/A-18C Hornet

- **Carrier strike package lead** — multi-target SEAD/strike with SLAM-ER and HARM.
- **CAP with AIM-7/AIM-120** — air-to-air defense of a CSG.
- **JDAM precision strike** — GPS-guided strike with strict ROE.
- **Buddy lase CAS** — designate for AH-1Z Cobra friendlies.

### F-16C Viper Block 50

- **HARM Targeting System SEAD sweep** — pure HTS profile against KARI-style network.
- **JDAM strike with link-16 update** — coordinates pushed mid-flight.
- **CAP with AIM-120C** — modern air superiority.
- **Wild Weasel profile** — Block 50 with HTS pod, HARM ranger ahead of strike package.

### F-15E Strike Eagle

- **Deep strike with GBU-28** — single-bunker hardened target.
- **TGP/JDAM CAS** — high-altitude precision support to ground force.
- **Long-range tanking** — multi-tanker mission with deep penetration.
- **SCUD hunt** — 1991 Desert Storm role with LANTIRN.

### A-10C II Warthog

- **Tank plinking with AGM-65 Maverick** — Iraqi armored column.
- **Gun-only column kill** — low-level cannon attack.
- **JTAC nine-line procedure** — full CAS doctrine flow with friendly handoff.
- **Forward air control (FAC-A)** — mark targets for following A-10 / F/A-18C.

### F-5E Tiger II

- **Aggressor sortie at Red Flag** — F-5E vs F-15C / F-16C in Nevada.
- **Iran 1979 transition** — pre-revolution scenarios over Persian Gulf.
- **Vietnam-era CAS** — bombs and rockets against ground targets.
- **South Vietnamese Air Force scenario** — late-war defense.

### MiG-21bis

- **Bekaa Valley defender** — Syrian MiG-21 vs. Israeli F-4E / F-15A.
- **Vietnam Linebacker** — North Vietnamese intercept of B-52 stream.
- **Yom Kippur Egyptian patrol** — defensive CAP over the canal.
- **GCI-driven intercept** — full ground-control vector with limited radar.

### Mirage F1

- **French ECM corridor over Iraq** — 1980s Iran-Iraq War (Iraqi F1).
- **Argentinian Falklands (alt-history)** — Mirage F1 instead of historical IIIE.
- **Chad-Libya 1987** — Mirage F1 vs. MiG-21 / MiG-23.
- **Operation Daguet (1991)** — French F1 in Desert Storm.

### Mirage 2000C

- **Allied Force 1999** — Kosovo CAP and SEAD against Serbian SAMs.
- **Operation Harmattan (2011)** — Libya no-fly zone enforcement.
- **Op Chammal / Inherent Resolve** — modern Iraq/Syria ISIS strike.
- **Indian Air Force scenario** — alt-history Kashmir scenario.

### AJS-37 Viggen

- **Cold War Baltic intercept** — anti-ship strike with RB-15 against Soviet landing fleet.
- **Bornholm Gap defense** — low-level strike profile against Soviet force.
- **Norwegian Sea naval reconnaissance** — RB-04 anti-ship in Kola theater.

### JF-17 Thunder

- **Pakistan-India 2019 Balakot scenario** — strike package profile.
- **CAP with PL-12** — Chinese-Pakistani BVR doctrine.
- **C-802AK anti-ship** — small-coastal anti-ship profile.

### AV-8B Harrier

- **Falklands-style Sea Harrier role (proxy)** — short-runway carrier ops.
- **Marine LHA strike** — Tarawa launch profile in Persian Gulf.
- **Forward base CAS** — operating from short improvised strip.

### F-86 Sabre / MiG-15bis

- **MiG Alley dogfight** — F-86 vs MiG-15 over Yalu River.
- **Bomber intercept** — MiG-15 against B-29 stream.
- **Ground attack** — F-86 with bombs/rockets.

### F-4E Phantom II

- **Wild Weasel 1972** — Vietnam-era SAM suppression.
- **Yom Kippur Israeli kurnass** — IDF F-4E strikes.
- **MiG sweep over Hanoi** — air superiority with sparrow/sidewinder.
- **Greek/Turkish Phantom engagement** — Aegean tension scenario.

### F-117 (mod / hypothetical)

- **Baghdad first night** — opening strike of Desert Storm.
- **Kosovo (1999)** — F-117 sortie before the historic shoot-down.
- **Hardened bunker single-aircraft strike** — solo profile.

### AH-64D Apache

- **Karbala gap CAS** — AH-64 supporting V Corps push (2003).
- **Iraqi Republican Guard hunt** — desert anti-armor.
- **Modern coastal defense** — anti-ship with Hellfire.
- **JAAT (Joint Air Attack Team)** — coordinated with A-10 / F/A-18C.

### UH-1H Huey

- **Vietnam slick lift** — combat assault into LZ.
- **Medevac mission** — extraction under fire.
- **CSAR pickup** — Korea / Vietnam / training scenarios.

### Mi-24P Hind

- **Soviet-Afghan 1985** — Mi-24P CAS in the Panjshir.
- **Angola alt-history** — Cold War proxy support.
- **Cold War European strike** — anti-armor in Germany scenario.

### Ka-50 Black Shark

- **Modern Russian deep strike** — solo helo penetration.
- **Anti-armor solo** — Vikhr-laden anti-tank.
- **Coastal patrol** — modern Russian Navy attack helo role.

### SA342 Gazelle

- **French Operation Daguet** — 1991 Desert Storm deployment.
- **80s Cold War scout** — French Army ROE / scouting.
- **Hostage rescue support** — small-team support.

### Mi-8 / UH-1H Transport

- **CSAR pickup** — fly into the eject site, recover pilot.
- **Black Hawk Down style** — urban transport under fire.
- **Special operations insertion** — drop SOF team behind lines.

### F-86 / MiG-15 (Korean War)

- **MiG Alley sweep** — pure dogfight scenario over Yalu River.
- **Bomber escort against MiG-15** — F-86 protecting B-29 stream.

### WW2 Aircraft (Spitfire / Bf 109 / Fw 190 / P-51 / I-16)

- **Battle of Britain** — Spitfire vs. Bf 109 over the Channel.
- **D-Day morning** — P-51 over Normandy beaches.
- **Eastern Front** — I-16 / Bf 109 over Caucasus map (alt-history).
- **Falaise Pocket** — Typhoon / P-51 ground attack on retreating German column.
- **V-1 chase** — Spitfire intercepting buzzbomb over Channel.

### Supercarrier Module

- **Recovery cycle stress** — must trap during a defined window.
- **Weather minimums approach** — Case III in low ceiling.
- **Plane guard helo** — UH-1 flying plane guard during launch/recovery.
- **Carrier deck choreography** — multi-flight launch with realistic timing.
- **Battle damage trap** — landing with degraded systems / one engine.
- **Foul deck wave-off** — go-around scenario.

### Combined Arms

- **Ground commander view** — tank-on-tank engagement supported by air.
- **JTAC role from ground** — designating targets for friendly aircraft.
- **SAM operator scenario** — playing the SAM crew defending against air strike.
- **Convoy escort ground command** — directing armor in defense of convoy.

---

## 19. DCS-Specific Beats (using actual game systems)

Beats that leverage real DCS triggers, modules, and asset behavior.

### Supercarrier-specific beats

- LSO call mid-approach: "Power!" or "Easy with it!"
- Wave-off due to fouled deck (real Supercarrier mechanic).
- Bolter — go around for second pass.
- Pri-Fly directive: "Switch to button 2."
- Tanker overhead carrier (S-3 Viking equivalent) — emergency top-off.
- Plane guard helicopter launches automatically when player goes below 200 ft on approach.

### CTLD / DCS Liberation-style beats (third-party but commonly used)

- Friendly armor advance triggers on objective completion.
- FARP captured triggers refueling option.
- Civilian truck drives onto objective (visual cue for ROE).
- Logistics resupply animation (cargo unload).

### JTAC / Combined Arms beats

- JTAC voice (DCS native) reads laser code.
- JTAC marks target with smoke (red/white/yellow).
- JTAC calls "Cleared hot" only when player meets parameters.
- JTAC death — "JTAC down, weapons hold" until reacquired.

### AWACS beats (DCS Magic system)

- "Picture clear" or "Picture is dirty."
- "Bullseye 270 for 60, hot."
- "Declare" responses (friend/foe identification).
- "Vector" updates as bandits maneuver.

### Tanker beats (DCS native)

- "Cleared to pre-contact."
- "Contact, taking fuel."
- "Disconnect" on completion.
- Tanker drift / orbit return.

### F10 menu beats (player-triggered)

- Request CAS — JTAC offers nine-line.
- Request SAR — helicopter dispatched.
- Request tanker vector — AWACS responds.
- Request ROE update — command authorizes / denies.

### Module-specific beats

- F/A-18C — Bingo Bingo audio when fuel low (native).
- F-16C — SAM warning with bearing in MFD (native).
- A-10C — JTAC nine-line readback in radio (native).
- AH-64D — Longbow radar handoff to wingman (native).
- F-14 — Jester RIO call-outs (native).
- Mi-8 — Co-pilot voice for systems (native).

---

## Use as input for:

- **Phase 2 story-beat infrastructure** — events from Section 1 are the test cases.
- **Phase 3 random setbacks system** — events from Section 2 are the catalogue.
- **Phase 5 historical profiles** — Sections 9, 17, 18 are the seed list (map+module+era combinations).
- **Phase 6 LangGraph agent** — Sections 1–14 are narrative library; Sections 17–19 are the
  authenticity grounding (only suggest scenarios with available DCS modules and maps).
- **Module/map filtering** — when the agent generates a mission, it must filter by what
  the user actually owns. Section 17/18 are the inventory of valid combinations.

Mix, mutate, recombine. The point is not to implement all of these — it's to have a deep
well of options to pull from when authoring presets and writing the agent's narrative library.
