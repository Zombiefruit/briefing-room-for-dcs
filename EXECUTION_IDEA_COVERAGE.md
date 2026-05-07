# BriefingRoom Advanced Idea Coverage

This file is an implementation checklist for `REACTIVE_SCRIPTING.md`, `STORY_BEATS.md`, and `MISSION_IDEAS.md`.
The markdown idea files remain design references only; the product uses C#, INI database entries, Lua mission features, language strings, and generated mission data.

## Reactive Scripting Coverage

| Reference area | Product coverage |
|---|---|
| Section 1 - Trigger Primitives | `ReactiveScripting.lua` and `StoryBeats.lua` provide DCS event handlers, timed polling, objective proximity, altitude, speed, fuel, weapon release, hit/damage, ejection, kill, SAM-launch proxy, and mission-distance pacing. |
| Player-state triggers | Objective proximity, altitude-below, speed-above, fuel-below, support/player damage, weapon release, ejection, and timed triggers are implemented; heading/cross-line checks remain natural extensions of the same polling path. |
| State-derived triggers | Group death/kill, support damage, objective completion/failure, timed windows, EMCON breach proxies, and SAM launch proxies are implemented. |
| Train strafe with reactive evasion | `ww2_train_evasion` reactive script family. |
| Airfield with reactive scramble | `qra_scramble` and `emcon_breach_intercept` reactive script families. |
| Bridge attack with reactive convoy | `ww2_bridge_convoy` and `bridge_civilian_traffic` reactive script families. |
| V-1 buzzbomb chase | `v1_v2_chase_proxy`, `v_weapon_stream_followup`, and `decoy_v_weapon` time-pressure/identification script families. |
| Bomber escort with reactive German fighters | `bomber_escort_reaction` reactive script family. |
| Anti-shipping attack with reactive escort | `anti_shipping_escort`, `civilian_shipping_mask`, `hospital_ship_roe`, `tanker_convoy_escort`, `asw_torpedo_warning`, and `naval_layered_defense` script families. |
| Marshalling yard / rail interdiction | Covered by `ww2_train_evasion`, `marshalling_yard_dispersal`, `convoy_dispersal`, and interdiction historical profiles. |
| Ground attack on retreating column | `convoy_dispersal`, `adaptive_ground_forces`, and support retreat/cover hooks. |
| Recon mission with reactive flak | `recon_flak_alert` and `photo_recon_pop_up_flak`. |
| Glider escort over Normandy | `glider_escort_reaction`. |
| V-2 launch site strike | `v1_v2_chase_proxy`, `launch_site_countdown`, and `time_pressure` effect. |
| Bocage CAS in Normandy | `bocage_cas_counterattack` and Normandy profile recommendations. |
| Modern airfield with QRA scramble | `qra_scramble`, `airfield_scramble_staged`, `runway_denial_crews`, `emcon_breach_intercept`. |
| Mobile SAM shoot and scoot | `shoot_and_scoot_sam`, `adaptive_sam_emcon`. |
| Convoy with reactive dispersal | `convoy_dispersal`, `enemy_bugout_column`, `refugee_column_roe`, and `pow_transport_overfly`. |
| Modern naval task force with layered defense | `naval_layered_defense`, `carrier_missile_salvo`. |
| Scud TEL hunt | `scud_tel_hunt` and `scud_hunt_chain`. |
| Submarine prosecution | `submarine_prosecution_proxy` and search-pattern flag. |
| Adaptive enemy fighter | `adaptive_fighter_drag`, QRA, GCI intercept vectors, EMCON breach, tanker/AEW defense hooks. |
| Adaptive SAM operator | `adaptive_sam_emcon`, `shoot_and_scoot_sam`, cascading SAM story family. |
| Adaptive ground forces | `adaptive_ground_forces`, counterattack, withdraw, fortify, support retreat hooks. |
| Reactive friendly AI | `reactive_friendly_ai`, AI wingman posture/radio reactions, supporting capture force retreat, supporting capture push, contested capture zones, friendly ground cover. |
| AI wingmen | Shared `briefingRoom.wingmanSupport` detects player groups with AI wingmen, applies conservative AI air posture changes, sets wingman reaction flags, and plays translated wingman responses from reactive/story events. |
| Fuel / tanker / SAR / comms reactions | `fuel_critical_tanker_reposition`, `sar_enemy_race`, `comms_jammed_visual_signals`, and `ew_jamming_corridor`. |
| Low-level and fast-ingress detection | `low_altitude_aaa_spool` and `fast_ingress_radar_cue`. |
| ROE / divert / weather pressure | `roe_hold_dual_key`, `forward_base_threatened`, and `weather_divert_recovery`. |
| Chain R1 - The morning raid | Normandy/Channel profiles plus bomber escort, recon flak, glider escort, ground assault beats. |
| Chain R2 - The trap | EMCON breach, cascading SAM, surprise reveal, QRA, adaptive fighter hooks. |
| Chain R3 - The chase | V-weapon chase, VIP escape, SCUD/TEL hunt, convoy dispersal. |
| Chain R4 - The ambush | Objective proximity surprise reveal, pop-up flak/SAM, ground counterattack. |
| ROE-sensitive targets | POW transport, hospital ship, refugee column, civilian bridge/shipping traffic, press helicopter, visual-ID, and dual-key release proxies. Hospital/POW/refugee/civilian/decoy cases now create objective-area visual cues, register sensitive contacts, and penalize player-coalition hits. |
| Advanced jamming and navigation effects | GPS jamming, AWACS spoofing, comms degradation, EW corridor timing, and radar/fuel pressure proxies. |
| Ground/naval support tasking | Artillery-overhead warnings, naval landing support, tanker convoy escort, bomber straggler cover, and capture-force cover/push hooks. |
| DCS-native implementation notes | Implemented with native DCS events/timers plus existing mission flag/objective/scoring systems. |
| What MOOSE adds | `ReactiveScripting` includes bundled `Moose_.lua`; runtime uses `SCHEDULER`, `SPAWN`, `SUPPRESSION`, `SEAD`, `ARMYGROUP`, `NAVYGROUP`, `FLIGHTGROUP`, `AUFTRAG`, `OPSZONE`, `GROUP:RouteToVec2`, and `RelocateGroundRandomInRadius` when available, with native DCS fallbacks. |
| What BriefingRoom needs to add | Implemented as mission feature INI entries, generated Lua config, template intensity settings, and historical-profile recommendations. |
| Authoring examples | Implemented as generated script families rather than runtime markdown consumption. |
| Air-to-ground / Air-to-air / SEAD / Naval / Special | Covered by generated script families and scenario profiles listed above. |
| Anti-patterns | Pacing is mission-distance-aware; no markdown is parsed at runtime; scripts fire once and are chance/density gated. |

## Story Beat Coverage

| Reference area | Product coverage |
|---|---|
| Mission phase triggers | Takeoff/start, tower clearance, wingman airborne, master-arm hot, approach, RTB, quiet moments, time-elapsed events. |
| Combat triggers | Weapon release, BVR shot, guns kill, kill, damage, wingman/support damage, ejection, last-friendly-in-zone failure pressure. |
| SAM / SEAD triggers | RWR spike, SAM launch proxy, cascading SAM, SAM adaptation, HARM/SEAD proxies, SAM silent/corridor clear, and SAM relocation updates. |
| Strike / CAS triggers | Target approach, weapon release, objective complete/failed, JTAC/FAC-A/buddy lase, laser-code match, BDA, bridge/runway/hangar effects, hardened targets, near misses, and cookoffs. |
| CAP / Escort triggers | Enemy ace, QRA/GCI, escort package ingress/threat/loss/completion, VIP public-eye escort, zone violator, tanker/AEW defense, and AI wingman commit/cover responses. |
| Naval triggers | Naval contact, surface contact, anti-ship release, ship hit, torpedo warning, carrier defense, carrier struck/under attack, civilian shipping. |
| Comms / Intelligence triggers | AWACS picture, frequency change, encrypted intercept/decode, HUMINT target moved, enemy commander/flight fuel calls, UAV link loss, spoof warnings, and surprise reveal. |
| Logistics triggers | Tanker state/on-station/offline/alternate, logistics update, forward-base captured/lost, low ordnance, multiple bingo, fuel/resource pressure setback families. |
| Fuel-state trigger | `bingo_fuel_state` uses the runtime fuel polling trigger. |
| Time-based triggers | Mission-distance-paced 5/15/30-minute style events via generated `after` values. |
| Zone-based triggers | Objective proximity, FEBA/border approach proxy via `border_violation_intercept`, MEZ entered/exited, AAA box, no-fly warning, kill-box free/hold proxies through distance and threat flags. |
| Mission-type specific beats | CAP/CAS/SEAD/Strike/Anti-ship/Recon/Escort are represented by beat families and historical profiles. |
| Chain A - Captured pilot rescue | `captured_pilot_chain` now plays a multi-step SAR/cover sequence and sets SAR beacon/enemy-converging/window-open flags. |
| Chain B - Diplomatic incident | `diplomatic_incident_chain` now plays a multi-step hold/assessment/consequence sequence and applies score pressure. |
| Chain C - Enemy ace encounter | `enemy_ace_chain` now plays a multi-step ace/drag/exit-vector sequence and pushes reserve air. |
| Chain D - Cascading SAM network | `cascading_sam_chain` now plays a multi-step outer/inner/corridor sequence with flags and score pressure. |
| Chain E - Defection sequence | `defection_chain` now plays a multi-step Guard/AWACS/escort sequence with escort-ROE/corridor flags. |
| Chain F - Civilian airliner emergency | `airliner_emergency_chain` now plays a multi-step civil emergency/deconfliction sequence with score pressure. |
| Chain G - Carrier defense | `carrier_defense_chain`, `carrier_under_attack`, and `carrier_struck` set carrier threat/screen/recovery-status flags. |
| Chain H - SCUD hunt | `scud_hunt_chain` now plays a multi-step ELINT/TEL/boost-phase sequence with flags and score pressure. |
| Chain I - POW transit | `pow_transit_chain` and `pow_transport_overfly` now set POW/escort/recovery flags and ROE-sensitive target penalties. |
| Chain J - Ground assault support | `ground_assault_chain`, support retreat/cover hooks, capture push, and naval landing support set assault and suppression-required flags. |
| Reusable chain variants | `StoryBeats.lua` supports common chain templates with weighted variants. SAR rescue can branch into survivor alive, survivor alive with ambush, pilot already dead with ambush, or cold trail; POW, SCUD, and ground assault chains have real/decoy/moved/launch/retreat/ambush-style variants. |
| Surprise reveal beats | `surprise_reveal`, decoy real, AWACS spoof, tanker masquerade, pop-up SAM/flak/decoy/intel setback families. |
| Atmospheric / cinematic beats | Quiet moment, Guard bleed-through, oil-fire smoke, previous strike fires, local chatter, AWACS/tanker/comms updates, mission phase calls. |
| Failure-mode beats | Objective failed, player/support damage, wingman damage/ejection, weapon malfunction, radar failure, engine distress, AWACS silence, AI wingman cover calls, story score adjustment. |
| Operational failure/logistics beats | Home-field closure, comms jamming, ROE hold, SAR launch, forward-base loss, recovery window, enemy AWACS, mortar attack, and weather divert. |
| Quiet moment beats | `quiet_moment`, `radio_silence_window`, `solo_player_support_delay`, and low-probability humanizing radio beats. |
| Authoring templates | Implemented as generated beat entries with radio, flag, score, effect, and chain fields. |
| Beat tagging system | Implemented in historical profile `StoryBeatFamilies` recommendations and generated beat families. |

## Mission Ideas Coverage

| Reference area | Product coverage |
|---|---|
| Reactive story beats after objective/player action | `StoryBeats` mission feature and objective completion hooks. |
| Random setbacks | Existing `RandomSetbacks` plus expanded intel, threat, logistics, weather, surprise, resource, support-retreat, decoy, and authority-delay events. |
| Twists and complications | Surprise reveal, diplomatic incident, defection, airliner, decoy, civilian traffic, command delay. |
| New air-to-air tasks | Covered by existing CAP/interception/escort presets plus QRA, EMCON, VIP, tanker, AEW, ace, and adaptive fighter hooks. |
| New air-to-ground tasks | Covered by existing strike/CAS/interdiction/airbase/DEAD presets plus time-sensitive, bridge traffic, convoy, buddy lase, FAC-A, photo recon, and support scripts. |
| Specialized tasks | FAC-A, buddy lase, radio/comms, photo recon, show-of-force, scramble proxies in reactive/story features. |
| Naval tasks | Anti-ship, carrier defense, civilian shipping, naval layered defense, naval intercept screen, submarine proxy, Praying Mantis/Strait/Falklands/Marianas profiles. |
| Multi-stage tasks | Story chains, objective follow-ups, mission-distance pacing, ground assault and SCUD hunt chains. |
| Enemy fighter behaviours | Adaptive fighter, QRA, drag, EMCON breach, ace, tanker/AEW pressure proxies. |
| Enemy SAM behaviours | Shoot-and-scoot, EMCON, cascading SAM, pop-up SAM, decoy, relocation flags, and MOOSE `SEAD` suppression/evasion wrappers where objective SAM groups are available. |
| Enemy ground behaviours | Disperse, withdraw, fortify, counterattack, armored reserve counterattack, convoy escort retask, convoy evade, marshalling-yard dispersal, and support retreat pressure using MOOSE suppression/relocation/`AUFTRAG` plus native route/posture commands where groups are movable. |
| Friendly AI behaviours | Friendly support reaction, AI wingman posture/radio responses, supporting capture force retreat/cover, supporting capture push, contested capture zones, and ground assault support using nearby friendly ground groups where available. |
| Civilian/Neutral | Civilian traffic, civilian shipping, airliner emergency, diplomatic incident. |
| Brief-time conditions | Historical profiles bias context before generation; UI exposes intensity/density/chance settings. |
| Mid-mission injects | Random setbacks, reactive scripts, story beats, objective follow-ups. |
| Environmental | Weather-window setback, `weather_window_closing`, and time-of-day/sunrise style story proxies. |
| Comms & intelligence events | AWACS, frequency change, HUMINT/intel update, surprise reveals, command delay. |
| Logistics & operational events | Tanker offline/state, logistics update, support timing/retreat, resource pressure. |
| 1973 Yom Kippur | Sinai/Gaza/Syria Yom Kippur profiles. |
| 1982 Bekaa Valley | Syria/Lebanon 1980 profile with SAM/fighter behavior. |
| 1986 El Dorado Canyon | Represented by deep strike, authority-delay, naval support, ROE, and long-range ingress patterns on available maps; exact Libya terrain is outside the current native map set. |
| 1988 Operation Praying Mantis | Persian Gulf Praying Mantis profile. |
| 1991 Desert Storm | Persian Gulf Desert Storm profile. |
| 1995 Deny Flight / Deliberate Force | Covered by modern CAS, DEAD, diplomatic, authority-delay, ROE, and civilian-traffic proxies on available maps; exact Bosnia terrain is outside the current native map set. |
| 1999 Allied Force | Covered by modern DEAD, strike, diplomatic, EMCON, mobile-SAM, and visual-ID proxies on available maps; exact Kosovo terrain is outside the current native map set. |
| 2003 Iraqi Freedom | Syria Iraq 2003 and Iraq North/South profiles. |
| Cold War / hypothetical | Germany Cold War, Caucasus coastal invasion, Nevada Red Flag profiles. |
| Korean War era | F-86/MiG-15 style fighter sweeps, interdiction, escort, and visual-ID modules are covered through objective presets, decade filtering, air-combat story beats, and QRA/GCI hooks on available maps. |
| Vietnam War | Covered by CAS, FAC-A, buddy-lase, recon, low-altitude AAA, SAR, comms, and ground-support proxies on available maps; exact Vietnam terrain is outside the current native map set. |
| Falklands | Falklands 1980 profile. |
| Player choice points | F10/menu acknowledgements, user-flag gates, objective follow-ups, and chain flags provide baseline interactive choice points for JTAC, ROE, rescue, and cover requests. |
| Acknowledgement-gated dialogue | Radio chains can pause on F10 acknowledgement commands or user flags for JTAC, ROE, and support-retreat events. |
| Consequence chains | Consequences are represented by story flags, scoring hooks, profile recommendations, objective follow-ups, and mission-state radio; persistent campaign mutation belongs with later campaign-specific work. |
| Atmospheric / flavor beats | Quiet/comms/logistics/mission-phase story beats. |
| Wild ideas | Implemented only where DCS-compatible: airliner, defection, diplomatic, decoys, UFO-style Nevada remains scenario flavor. |
| Failure-mode beats | Objective failed, damage, wingman/support damage, communications/logistics flags. |
| Generator hooks | Reserve groups, conditional radio, profile tags, map reactions, unit pool/context hooks represented in C#/Lua/profile data. |
| Anti-patterns | One-shot events, chance/density gates, distance pacing, no runtime markdown parsing. |
| Caucasus | Caucasus 2008 and coastal invasion profiles. |
| Syria | Syria 1980, 2003, civil war, Cyprus, Yom Kippur profiles. |
| Persian Gulf | Desert Storm, Praying Mantis, Strait campaign profiles. |
| Nevada | Red Flag profile. |
| Normandy | Normandy D-Day profile. |
| The Channel | Battle of Britain/Channel profile. |
| Mariana Islands | WW2 island-hopping and modern Marianas profiles. |
| South Atlantic / Falklands | Falklands 1980 profile. |
| Sinai | Six Day War and Yom Kippur profiles. |
| Kola | Modern, Cold War, and Winter War Kola profiles. |
| Afghanistan | Soviet-era, modern counter-insurgency, and evacuation/airlift Afghanistan profiles. |
| Iraq | Iraq North/South and Iraq 2003 profiles. |
| Germany Cold War | Germany Cold War profile. |
| Module-specific mission profiles | Represented through profile beat/script families, decade/module unit filtering, existing aircraft/module selection, payload tasking fixes, and desktop mission-dynamics UI hints. |
| Supercarrier / CTLD / JTAC / AWACS / Tanker / F10 / Module beats | Supercarrier/carrier, JTAC, AWACS, tanker, F10 flag, and module-style beat families now exist as DCS-compatible hooks. |
