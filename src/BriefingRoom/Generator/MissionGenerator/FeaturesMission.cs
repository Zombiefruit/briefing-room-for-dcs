/*
==========================================================================
This file is part of Briefing Room for DCS World, a mission
generator for DCS World, by @akaAgar (https://github.com/akaAgar/briefing-room-for-dcs)

Briefing Room for DCS World is free software: you can redistribute it
and/or modify it under the terms of the GNU General Public License
as published by the Free Software Foundation, either version 3 of
the License, or (at your option) any later version.

Briefing Room for DCS World is distributed in the hope that it will
be useful, but WITHOUT ANY WARRANTY; without even the implied warranty
of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with Briefing Room for DCS World. If not, see https://www.gnu.org/licenses/
==========================================================================
*/

using System;
using System.Collections.Generic;
using System.Linq;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Generator.UnitMaker;
using BriefingRoom4DCS.Mission;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Generator.Mission
{
    internal class FeaturesMission : Features<DBEntryFeatureMission>
    {

        internal static void GenerateMissionFeature(IBriefingRoom briefingRoom, ref DCSMission mission, string featureID)
        {
            DBEntryFeatureMission featureDB = briefingRoom.Database.GetEntry<DBEntryFeatureMission>(featureID);
            if (featureDB == null) // Feature doesn't exist
            {
                briefingRoom.PrintTranslatableWarning("MissionFeatureNotFound", featureID);
                return;
            }
            Coalition coalition = featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.Friendly) ? mission.TemplateRecord.ContextPlayerCoalition : mission.TemplateRecord.ContextPlayerCoalition.GetEnemy();

            if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.ForEachAirbase))
            {
                ForEachAirbase(briefingRoom, ref mission, featureID, featureDB, coalition);
                return;
            }

            if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.ForEachCarrier))
            {
                ForEachCarrier(briefingRoom, ref mission, featureDB);
                return;
            }

            if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.ForEachFOB))
            {
                ForEachFob(briefingRoom, ref mission, featureID, featureDB);
                return;
            }
            Coordinates? spawnPoint = null;
            Coordinates? coordinates2 = null;
            if (FeatureHasUnitGroup(featureDB))
            {
                var unitFamily = Toolbox.RandomFrom(featureDB.UnitGroupFamilies);
                var useFrontLine = mission.FrontLine.Count > 0 && featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.UseFrontLine);
                Coordinates pointSearchCenter = useFrontLine ? mission.FrontLine[(int)Math.Floor((double)mission.FrontLine.Count / 2)] : Coordinates.Lerp(mission.AverageInitialPosition, mission.ObjectivesCenter, featureDB.UnitGroupSpawnDistance);
                var spawnDistance = new MinMaxD(0, 25);
                if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.SpawnAnywhere))
                    spawnDistance = new MinMaxD(0, 100);
                else if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.AwayFromMissionArea))
                    spawnDistance = new MinMaxD(50, 100);
                spawnPoint =
                    SpawnPointSelector.GetRandomSpawnPoint(
                        briefingRoom.Database,
                        ref mission,
                        featureDB.UnitGroupValidSpawnPoints, pointSearchCenter,
                        spawnDistance,
                        coalition: (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.IgnoreBorders) || featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.Neutral)) ? null : coalition,
                        nearFrontLineFamily: useFrontLine ? unitFamily : null
                        );
                if (!spawnPoint.HasValue) // No spawn point found
                {
                    throw new BriefingRoomException(briefingRoom.Database, mission.LangKey, "NoSpawnPointForMissionFeature", featureID);
                }


                var goPoint = spawnPoint.Value;

                if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.MoveTowardObjectives))
                    goPoint = mission.ObjectivesCenter;
                else if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.MoveAnyWhere))
                    goPoint = goPoint.CreateNearRandom(50 * Toolbox.NM_TO_METERS, 100 * Toolbox.NM_TO_METERS);
                else if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.MoveTowardPlayerBase))
                    goPoint = mission.AverageInitialPosition;

                coordinates2 = goPoint + Coordinates.CreateRandom(5, 20) * Toolbox.NM_TO_METERS;

                if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.DestinationSpawnPoint))
                    coordinates2 = SpawnPointSelector.GetNearestSpawnPoint(mission, featureDB.UnitGroupValidSpawnPoints, goPoint);
            }
            Dictionary<string, object> extraSettings = new();
            GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, spawnPoint, coordinates2, ref extraSettings, missionLevelFeature: true);

            if (featureID == "RandomSetbacks")
                mission.AppendValue("ScriptMissionFeatures", BuildRandomSetbackEventsLua(TryCreateRandomSetbackSamGroup(briefingRoom, ref mission), mission.TemplateRecord.RandomSetbackChance, GetMissionDistanceNm(mission)));
            if (featureID == "ReactiveScripting")
                mission.AppendValue("ScriptMissionFeatures", BuildReactiveScriptingLua(mission.TemplateRecord.ReactiveScriptingIntensity, GetMissionDistanceNm(mission)));
            if (featureID == "StoryBeats")
                mission.AppendValue("ScriptMissionFeatures", BuildStoryBeatsLua(mission.TemplateRecord.StoryBeatDensity, GetMissionDistanceNm(mission)));

            AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);
        }

        private static string BuildRandomSetbackEventsLua() => BuildRandomSetbackEventsLua("", 100);

        private static string BuildRandomSetbackEventsLua(string hiddenSamGroupName) => BuildRandomSetbackEventsLua(hiddenSamGroupName, 100);

        private static string BuildReactiveScriptingLua(int intensity) => BuildReactiveScriptingLua(intensity, 80);

        private static string BuildReactiveScriptingLua(int intensity, double missionDistanceNm)
        {
            var earlyRevealSeconds = GetMissionPacingSeconds(missionDistanceNm, 4.0, 360, 900);
            var midRevealSeconds = GetMissionPacingSeconds(missionDistanceNm, 6.5, 600, 1500);
            var lateRevealSeconds = GetMissionPacingSeconds(missionDistanceNm, 8.0, 720, 1800);
            return @"
briefingRoom.reactive = briefingRoom.reactive or {}
briefingRoom.reactive.scripts = briefingRoom.reactive.scripts or {}
briefingRoom.reactive.intensity = " + intensity + @"
briefingRoom.reactive.missionDistanceNm = " + missionDistanceNm.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + @"
briefingRoom.reactive.scripts = {
  { id = ""qra_scramble"", family = ""modern_airfield_qra"", trigger = ""objective_proximity"", distance = 65000, chance = 75, message = ""$LANG_REACTIVEQRA$"", effect = ""push_reserve_air"", wingmanMessage = ""$LANG_WINGMANQRA$"", wingmanPosture = ""engage"" },
  { id = ""gci_intercept_vector"", family = ""gci_intercept_vector"", trigger = ""objective_proximity"", distance = 85000, chance = 45, message = ""$LANG_REACTIVEGCIINTERCEPT$"", effect = ""air_intercept"", wingmanMessage = ""$LANG_WINGMANGCI$"", wingmanPosture = ""engage"" },
  { id = ""airfield_scramble_staged"", family = ""airfield_scramble_staged"", trigger = ""time_elapsed"", after = " + earlyRevealSeconds + @", chance = 50, message = ""$LANG_REACTIVEAIRFIELDSCRAMBLE$"", effect = ""airfield_scramble"" },
  { id = ""runway_denial_crews"", family = ""runway_denial_airfield_ops"", trigger = ""weapon_release"", chance = 45, message = ""$LANG_REACTIVERUNWAYDENIAL$"", effect = ""runway_denial"" },
  { id = ""convoy_dispersal"", family = ""convoy_reactive_dispersal"", trigger = ""weapon_release"", chance = 70, message = ""$LANG_REACTIVECONVOYDISPERSAL$"", effect = ""ground_disperse"", wingmanMessage = ""$LANG_WINGMANGROUNDMOVE$"", wingmanPosture = ""cover"" },
  { id = ""convoy_escort_retask"", family = ""convoy_escort_retask"", trigger = ""hit"", chance = 50, message = ""$LANG_REACTIVECONVOYESCORT$"", effect = ""ground_patrol"" },
  { id = ""marshalling_yard_dispersal"", family = ""marshalling_yard_dispersal"", trigger = ""objective_proximity"", distance = 30000, chance = 55, message = ""$LANG_REACTIVEMARSHALLINGYARD$"", effect = ""marshalling_yard_disperse"" },
  { id = ""shoot_and_scoot_sam"", family = ""mobile_sam_shoot_and_scoot"", trigger = ""sam_launch"", chance = 80, message = ""$LANG_REACTIVESAMSHOOTSCOOT$"", effect = ""sam_relocate"", wingmanMessage = ""$LANG_WINGMANSAMMOVE$"", wingmanPosture = ""defend"" },
  { id = ""scud_tel_hunt"", family = ""scud_tel_hunt"", trigger = ""time_elapsed"", after = " + midRevealSeconds + @", chance = 65, message = ""$LANG_REACTIVESCUDTEL$"", effect = ""target_relocate_flag"" },
  { id = ""ww2_train_evasion"", family = ""ww2_train_evasion"", trigger = ""objective_proximity"", distance = 35000, chance = 65, message = ""$LANG_REACTIVETRAINEVASION$"", effect = ""ground_withdraw"" },
  { id = ""ww2_bridge_convoy"", family = ""ww2_bridge_convoy"", trigger = ""weapon_release"", chance = 65, message = ""$LANG_REACTIVEBRIDGECONVOY$"", effect = ""ground_disperse"" },
  { id = ""v1_v2_chase_proxy"", family = ""v_weapon_chase"", trigger = ""time_elapsed"", after = " + earlyRevealSeconds + @", chance = 55, message = ""$LANG_REACTIVEVWEAPON$"", effect = ""time_pressure"" },
  { id = ""bomber_escort_reaction"", family = ""bomber_escort"", trigger = ""objective_proximity"", distance = 80000, chance = 70, message = ""$LANG_REACTIVEBOMBERESCORT$"", effect = ""push_reserve_air"" },
  { id = ""anti_shipping_escort"", family = ""anti_shipping_escort"", trigger = ""weapon_release"", chance = 65, message = ""$LANG_REACTIVENAVALESCORT$"", effect = ""push_reserve_air"" },
  { id = ""recon_flak_alert"", family = ""recon_flak"", trigger = ""objective_proximity"", distance = 30000, chance = 70, message = ""$LANG_REACTIVERECONFLAK$"", effect = ""sam_alert"" },
  { id = ""glider_escort_reaction"", family = ""glider_escort"", trigger = ""objective_proximity"", distance = 60000, chance = 60, message = ""$LANG_REACTIVEGLIDERESCORT$"", effect = ""push_reserve_air"" },
  { id = ""bocage_cas_counterattack"", family = ""bocage_cas"", trigger = ""objective_complete"", chance = 70, message = ""$LANG_REACTIVEBOCAGECAS$"", effect = ""ground_counterattack"" },
  { id = ""armored_reserve_counterattack"", family = ""armored_reserve_counterattack"", trigger = ""objective_complete"", chance = 55, message = ""$LANG_REACTIVEARMOREDRESERVE$"", effect = ""ground_counterattack"" },
  { id = ""naval_layered_defense"", family = ""naval_layered_defense"", trigger = ""weapon_release"", chance = 70, message = ""$LANG_REACTIVENAVALDEFENSE$"", effect = ""naval_defense"" },
  { id = ""naval_intercept_screen"", family = ""naval_intercept_screen"", trigger = ""objective_proximity"", distance = 65000, chance = 45, message = ""$LANG_REACTIVENAVALINTERCEPT$"", effect = ""naval_defense"" },
  { id = ""submarine_prosecution_proxy"", family = ""submarine_prosecution"", trigger = ""time_elapsed"", after = " + lateRevealSeconds + @", chance = 55, message = ""$LANG_REACTIVESUBMARINE$"", effect = ""search_pattern"" },
  { id = ""adaptive_fighter_drag"", family = ""adaptive_enemy_fighter"", trigger = ""weapon_release"", chance = 60, message = ""$LANG_REACTIVEFIGHTERADAPT$"", effect = ""fighter_adapt"" },
  { id = ""adaptive_sam_emcon"", family = ""adaptive_sam_operator"", trigger = ""weapon_release"", chance = 65, message = ""$LANG_REACTIVESAMADAPT$"", effect = ""sam_emcon"" },
  { id = ""adaptive_ground_forces"", family = ""adaptive_ground_forces"", trigger = ""hit"", chance = 65, message = ""$LANG_REACTIVEGROUNDADAPT$"", effect = ""ground_fortify"" },
  { id = ""reactive_friendly_ai"", family = ""reactive_friendly_ai"", trigger = ""player_damage"", chance = 80, message = ""$LANG_REACTIVEFRIENDLYAI$"", effect = ""friendly_support"", wingmanMessage = ""$LANG_WINGMANPLAYERDAMAGED$"", wingmanPosture = ""defend"" },
  { id = ""supporting_capture_force_retreat"", family = ""supporting_units_capture_point"", trigger = ""support_damage"", chance = 85, effect = ""support_retreat_cover"", wingmanMessage = ""$LANG_WINGMANCOVERGROUND$"", wingmanPosture = ""cover"", chain = {
      { message = ""$LANG_REACTIVESUPPORTRETREAT$"", sound = ""RadioHQNewObjective"" },
      { acknowledge = true, prompt = ""$LANG_RADIOACKCOVERRETREATPROMPT$"", commandText = ""$LANG_RADIOACKCOVERRETREAT$"", flagName = ""BR_ACK_COVER_RETREAT"", userFlag = ""BR_USER_ACK_COVER_RETREAT"", response = ""$LANG_RADIOACKCOVERRETREATRESPONSE$"" },
      { message = ""$LANG_RADIOACKCOVERRETREATFOLLOWUP$"", sound = ""Radio0"" },
    } },
  { id = ""supporting_capture_force_push"", family = ""supporting_units_capture_point"", trigger = ""objective_proximity"", distance = 22000, chance = 55, message = ""$LANG_REACTIVECAPTUREPUSH$"", effect = ""support_capture_push"", wingmanMessage = ""$LANG_WINGMANCOVERGROUND$"", wingmanPosture = ""cover"" },
  { id = ""contested_capture_zone"", family = ""contested_capture_zone"", trigger = ""objective_proximity"", distance = 18000, chance = 45, message = ""$LANG_REACTIVECAPTURECONTESTED$"", effect = ""support_capture_push"" },
  { id = ""ground_force_needs_cover"", family = ""friendly_ground_task"", trigger = ""objective_proximity"", distance = 30000, chance = 55, message = ""$LANG_REACTIVEGROUNDCOVER$"", effect = ""friendly_ground_cover"" },
  { id = ""enemy_counter_battery"", family = ""artillery_counterfire"", trigger = ""objective_complete"", chance = 45, message = ""$LANG_REACTIVECOUNTERBATTERY$"", effect = ""ground_counterattack"" },
  { id = ""enemy_recon_drone_spotted"", family = ""uav_recon_spotted"", trigger = ""time_elapsed"", after = " + lateRevealSeconds + @", chance = 45, message = ""$LANG_REACTIVEDRONE$"", effect = ""sam_alert"" },
  { id = ""emcon_breach_intercept"", family = ""defensive_cap_emcon"", trigger = ""weapon_release"", chance = 45, message = ""$LANG_REACTIVEEMCONBREACH$"", effect = ""push_reserve_air"" },
  { id = ""vip_intercept_escape"", family = ""vip_transport_intercept"", trigger = ""objective_proximity"", distance = 45000, chance = 50, message = ""$LANG_REACTIVEVIPESCAPE$"", effect = ""vip_escape_route"" },
  { id = ""tanker_defense_scramble"", family = ""tanker_defense"", trigger = ""objective_proximity"", distance = 70000, chance = 45, message = ""$LANG_REACTIVETANKERDEFENSE$"", effect = ""push_reserve_air"" },
  { id = ""aew_protection_pressure"", family = ""aew_protection"", trigger = ""objective_proximity"", distance = 80000, chance = 45, message = ""$LANG_REACTIVEAEWPROTECTION$"", effect = ""push_reserve_air"" },
  { id = ""civilian_shipping_mask"", family = ""civilian_shipping_identification"", trigger = ""weapon_release"", chance = 35, message = ""$LANG_REACTIVECIVILIANSHIPPING$"", effect = ""identify_before_release"", markerText = ""$LANG_REACTIVECIVILIANSHIPPINGMARKER$"", specialTargetMessage = ""$LANG_REACTIVECIVILIANSHIPPINGVISUAL$"", violationMessage = ""$LANG_REACTIVECIVILIANSHIPPINGVIOLATION$"", specialFlag = ""BR_REACTIVE_CIVILIAN_SHIPPING_ID"", roePenalty = -10, smokeColor = ""white"" },
  { id = ""carrier_missile_salvo"", family = ""carrier_defense_salvo"", trigger = ""weapon_release"", chance = 40, message = ""$LANG_REACTIVECARRIERSALVO$"", effect = ""naval_defense"" },
  { id = ""buddy_lase_window"", family = ""buddy_lase"", trigger = ""objective_proximity"", distance = 28000, chance = 45, message = ""$LANG_REACTIVEBUDDYLASE$"", effect = ""laser_window"" },
  { id = ""fac_a_retask"", family = ""fac_a"", trigger = ""objective_proximity"", distance = 35000, chance = 45, message = ""$LANG_REACTIVEFACA$"", effect = ""task_injection"" },
  { id = ""photo_recon_pop_up_flak"", family = ""photo_recon"", trigger = ""objective_proximity"", distance = 25000, chance = 50, message = ""$LANG_REACTIVEPHOTORECON$"", effect = ""sam_alert"" },
  { id = ""bridge_civilian_traffic"", family = ""bridge_civilian_traffic"", trigger = ""objective_proximity"", distance = 22000, chance = 40, message = ""$LANG_REACTIVEBRIDGETRAFFIC$"", effect = ""identify_before_release"", markerText = ""$LANG_REACTIVEBRIDGETRAFFICMARKER$"", specialTargetMessage = ""$LANG_REACTIVEBRIDGETRAFFICVISUAL$"", violationMessage = ""$LANG_REACTIVEBRIDGETRAFFICVIOLATION$"", specialFlag = ""BR_REACTIVE_BRIDGE_CIVILIAN_ID"", roePenalty = -8, smokeColor = ""white"" },
  { id = ""low_altitude_aaa_spool"", family = ""low_altitude_aaa"", trigger = ""altitude_below"", altitude = 900, distance = 18000, chance = 50, message = ""$LANG_REACTIVELOWALTAAA$"", effect = ""sam_alert"" },
  { id = ""fast_ingress_radar_cue"", family = ""fast_ingress_detection"", trigger = ""speed_above"", speed = 280, distance = 65000, chance = 45, message = ""$LANG_REACTIVEFASTINGRESS$"", effect = ""sam_alert"" },
  { id = ""fuel_critical_tanker_reposition"", family = ""fuel_critical_tanker"", trigger = ""fuel_below"", fuel = 0.18, chance = 55, message = ""$LANG_REACTIVEFUELTANKER$"", effect = ""tanker_reposition"", wingmanMessage = ""$LANG_WINGMANFUEL$"", wingmanPosture = ""defend"" },
  { id = ""roe_hold_dual_key"", family = ""roe_dual_key_release"", trigger = ""time_elapsed"", after = " + earlyRevealSeconds + @", chance = 35, effect = ""roe_hold"", chain = {
      { message = ""$LANG_REACTIVEROEHOLD$"", sound = ""RadioHQNewObjective"" },
      { acknowledge = true, prompt = ""$LANG_RADIOACKROEPROMPT$"", commandText = ""$LANG_RADIOACKROE$"", flagName = ""BR_ACK_ROE_HOLD"", userFlag = ""BR_USER_ACK_ROE_HOLD"", response = ""$LANG_RADIOACKROERESPONSE$"" },
      { message = ""$LANG_RADIOACKROEFOLLOWUP$"", sound = ""Radio0"" },
    } },
  { id = ""comms_jammed_visual_signals"", family = ""comms_jamming"", trigger = ""objective_proximity"", distance = 50000, chance = 35, message = ""$LANG_REACTIVECOMMSJAMMED$"", effect = ""comms_degraded"", wingmanMessage = ""$LANG_WINGMANCOMMS$"", wingmanPosture = ""defend"" },
  { id = ""sar_enemy_race"", family = ""csar_enemy_race"", trigger = ""ejection"", chance = 75, message = ""$LANG_REACTIVESARRACE$"", effect = ""sar_dispatch"" },
  { id = ""forward_base_threatened"", family = ""forward_base_threatened"", trigger = ""objective_failed"", chance = 45, message = ""$LANG_REACTIVEFORWARDBASE$"", effect = ""divert_field"" },
  { id = ""ew_jamming_corridor"", family = ""ew_jamming_corridor"", trigger = ""time_elapsed"", after = " + earlyRevealSeconds + @", chance = 40, message = ""$LANG_REACTIVEJAMMINGCORRIDOR$"", effect = ""jamming_corridor"" },
  { id = ""weather_divert_recovery"", family = ""weather_divert"", trigger = ""time_elapsed"", after = " + lateRevealSeconds + @", chance = 35, message = ""$LANG_REACTIVEWEATHERDIVERT$"", effect = ""divert_field"" },
  { id = ""border_violation_intercept"", family = ""border_violation_intercept"", trigger = ""objective_proximity"", distance = 90000, chance = 35, message = ""$LANG_REACTIVEBORDERVIOLATION$"", effect = ""border_violation"" },
  { id = ""carrier_recovery_pressure"", family = ""carrier_recovery_pressure"", trigger = ""objective_complete"", chance = 35, message = ""$LANG_REACTIVECARRIERRECOVERY$"", effect = ""carrier_recovery_pressure"" },
  { id = ""weather_window_closing"", family = ""weather_window"", trigger = ""time_elapsed"", after = " + midRevealSeconds + @", chance = 30, message = ""$LANG_REACTIVEWEATHERWINDOW$"", effect = ""weather_window"" },
  { id = ""v_weapon_stream_followup"", family = ""v_weapon_chase"", trigger = ""time_elapsed"", after = " + midRevealSeconds + @", chance = 40, message = ""$LANG_REACTIVEVWEAPONSTREAM$"", effect = ""time_pressure"" },
  { id = ""decoy_v_weapon"", family = ""v_weapon_chase"", trigger = ""weapon_release"", chance = 25, message = ""$LANG_REACTIVEDECOYVWEAPON$"", effect = ""identify_before_release"", markerText = ""$LANG_REACTIVEDECOYVWEAPONMARKER$"", specialTargetMessage = ""$LANG_REACTIVEDECOYVWEAPONVISUAL$"", violationMessage = ""$LANG_REACTIVEDECOYVWEAPONVIOLATION$"", specialFlag = ""BR_REACTIVE_DECOY_V_WEAPON_ID"", roePenalty = -3, smokeColor = ""orange"" },
  { id = ""hospital_ship_roe"", family = ""hospital_ship_identification"", trigger = ""objective_proximity"", distance = 30000, chance = 35, message = ""$LANG_REACTIVEHOSPITALSHIP$"", effect = ""identify_before_release"", markerText = ""$LANG_REACTIVEHOSPITALSHIPMARKER$"", specialTargetMessage = ""$LANG_REACTIVEHOSPITALSHIPVISUAL$"", violationMessage = ""$LANG_REACTIVEHOSPITALSHIPVIOLATION$"", specialFlag = ""BR_REACTIVE_HOSPITAL_SHIP_ID"", roePenalty = -15, smokeColor = ""white"", wingmanMessage = ""$LANG_WINGMANVISUALID$"", wingmanPosture = ""identify"" },
  { id = ""pow_transport_overfly"", family = ""pow_transport_roe"", trigger = ""objective_proximity"", distance = 24000, chance = 35, message = ""$LANG_REACTIVEPOWTRANSPORT$"", effect = ""identify_before_release"", markerText = ""$LANG_REACTIVEPOWTRANSPORTMARKER$"", specialTargetMessage = ""$LANG_REACTIVEPOWTRANSPORTVISUAL$"", violationMessage = ""$LANG_REACTIVEPOWTRANSPORTVIOLATION$"", specialFlag = ""BR_REACTIVE_POW_TRANSPORT_ID"", roePenalty = -15, smokeColor = ""blue"", wingmanMessage = ""$LANG_WINGMANVISUALID$"", wingmanPosture = ""identify"" },
  { id = ""sam_trap_reveal"", family = ""sam_trap_reveal"", trigger = ""objective_proximity"", distance = 20000, chance = 35, message = ""$LANG_REACTIVESAMTRAP$"", effect = ""sam_alert"" },
  { id = ""decoy_sam_site_revealed"", family = ""sam_decoy_reveal"", trigger = ""weapon_release"", chance = 30, message = ""$LANG_REACTIVEDECOYSAM$"", effect = ""sam_emcon"" },
  { id = ""tanker_convoy_escort"", family = ""tanker_convoy_escort"", trigger = ""objective_proximity"", distance = 55000, chance = 35, message = ""$LANG_REACTIVETANKERCONVOY$"", effect = ""naval_defense"" },
  { id = ""refugee_column_roe"", family = ""refugee_column_roe"", trigger = ""objective_proximity"", distance = 18000, chance = 30, message = ""$LANG_REACTIVEREFUGEECOLUMN$"", effect = ""identify_before_release"", markerText = ""$LANG_REACTIVEREFUGEECOLUMNMARKER$"", specialTargetMessage = ""$LANG_REACTIVEREFUGEECOLUMNVISUAL$"", violationMessage = ""$LANG_REACTIVEREFUGEECOLUMNVIOLATION$"", specialFlag = ""BR_REACTIVE_REFUGEE_COLUMN_ID"", roePenalty = -12, smokeColor = ""white"" },
  { id = ""press_helicopter_eyes"", family = ""press_helicopter_public_eye"", trigger = ""time_elapsed"", after = " + earlyRevealSeconds + @", chance = 25, message = ""$LANG_REACTIVEPRESSHELO$"", effect = ""roe_hold"" },
  { id = ""gps_jamming_offset"", family = ""gps_jamming"", trigger = ""objective_proximity"", distance = 50000, chance = 35, message = ""$LANG_REACTIVEGPSJAMMING$"", effect = ""comms_degraded"", wingmanMessage = ""$LANG_WINGMANJAMMING$"", wingmanPosture = ""defend"" },
  { id = ""artillery_overhead_warning"", family = ""artillery_overhead"", trigger = ""objective_proximity"", distance = 26000, chance = 35, message = ""$LANG_REACTIVEARTILLERYOVERHEAD$"", effect = ""friendly_ground_cover"", wingmanMessage = ""$LANG_WINGMANCOVERGROUND$"", wingmanPosture = ""cover"" },
  { id = ""enemy_bugout_column"", family = ""retreating_column"", trigger = ""hit"", chance = 40, message = ""$LANG_REACTIVEBUGOUTCOLUMN$"", effect = ""ground_withdraw"" },
  { id = ""pincer_gci_cutoff"", family = ""adaptive_enemy_fighter"", trigger = ""objective_proximity"", distance = 70000, chance = 35, message = ""$LANG_REACTIVEPINCERGCI$"", effect = ""air_intercept"", wingmanMessage = ""$LANG_WINGMANPINCER$"", wingmanPosture = ""engage"" },
  { id = ""show_of_force_surrender"", family = ""show_of_force_surrender"", trigger = ""altitude_below"", altitude = 700, distance = 10000, chance = 35, message = ""$LANG_REACTIVESHOWOFFORCE$"", effect = ""ground_withdraw"" },
  { id = ""bomber_straggler_cover"", family = ""bomber_escort"", trigger = ""support_damage"", chance = 45, message = ""$LANG_REACTIVEBOMBERSTRAGGLER$"", effect = ""friendly_support"" },
  { id = ""launch_site_countdown"", family = ""v2_launch_site"", trigger = ""time_elapsed"", after = " + lateRevealSeconds + @", chance = 40, message = ""$LANG_REACTIVELAUNCHCOUNTDOWN$"", effect = ""time_pressure"" },
  { id = ""asw_torpedo_warning"", family = ""submarine_prosecution"", trigger = ""weapon_release"", chance = 35, message = ""$LANG_REACTIVETORPEDO$"", effect = ""naval_defense"" },
  { id = ""naval_landing_support"", family = ""naval_landing_support"", trigger = ""objective_complete"", chance = 35, message = ""$LANG_REACTIVENAVALLANDING$"", effect = ""support_capture_push"" },
}
briefingRoom.reactive.start()
";
        }

        private static string BuildStoryBeatsLua(int density) => BuildStoryBeatsLua(density, 80);

        private static string BuildStoryBeatsLua(int density, double missionDistanceNm)
        {
            var earlySeconds = GetMissionPacingSeconds(missionDistanceNm, 3.5, 240, 720);
            var midSeconds = GetMissionPacingSeconds(missionDistanceNm, 5.5, 420, 1200);
            var logisticsSeconds = GetMissionPacingSeconds(missionDistanceNm, 7.0, 600, 1500);
            var quietSeconds = GetMissionPacingSeconds(missionDistanceNm, 9.0, 840, 1800);
            var chainSeconds = GetMissionPacingSeconds(missionDistanceNm, 8.0, 720, 1700);
            var lateRevealSeconds = GetMissionPacingSeconds(missionDistanceNm, 10.0, 900, 2100);
            return @"
briefingRoom.storyBeats = briefingRoom.storyBeats or {}
briefingRoom.storyBeats.beats = briefingRoom.storyBeats.beats or {}
briefingRoom.storyBeats.density = " + density + @"
briefingRoom.storyBeats.missionDistanceNm = " + missionDistanceNm.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + @"
briefingRoom.storyBeats.commonChains = {
  sar_rescue = {
    variants = {
      { id = ""sar_alive_clean"", weight = 30, flagName = ""BR_CHAIN_VARIANT_SAR_ALIVE"", steps = {
          { message = ""$LANG_STORYCHAINCAPTUREDPILOT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SAR_BEACON"" },
          { message = ""$LANG_STORYCHAINSARALIVE$"", sound = ""Radio0"", delay = 35, flagName = ""BR_CHAIN_SAR_PILOT_ALIVE"", score = 2 },
          { message = ""$LANG_STORYCHAINCAPTUREDPILOT3$"", sound = ""Radio0"", delay = 60, flagName = ""BR_CHAIN_SAR_WINDOW_OPEN"" },
        } },
      { id = ""sar_alive_ambush"", weight = 35, flagName = ""BR_CHAIN_VARIANT_SAR_ALIVE_AMBUSH"", steps = {
          { message = ""$LANG_STORYCHAINCAPTUREDPILOT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SAR_BEACON"" },
          { message = ""$LANG_STORYCHAINSARAMBUSH$"", sound = ""Radio0"", delay = 30, flagName = ""BR_CHAIN_SAR_AMBUSH"", score = -2 },
          { message = ""$LANG_STORYCHAINSARALIVEAMBUSH$"", sound = ""Radio0"", delay = 70, flagName = ""BR_CHAIN_SAR_PILOT_ALIVE"" },
        } },
      { id = ""sar_dead_ambush"", weight = 20, flagName = ""BR_CHAIN_VARIANT_SAR_DEAD_AMBUSH"", score = -3, steps = {
          { message = ""$LANG_STORYCHAINCAPTUREDPILOT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SAR_BEACON"" },
          { message = ""$LANG_STORYCHAINSARDEAD$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_SAR_PILOT_DEAD"", score = -3 },
          { message = ""$LANG_STORYCHAINSARDEADAMBUSH$"", sound = ""Radio0"", delay = 80, flagName = ""BR_CHAIN_SAR_AMBUSH"" },
        } },
      { id = ""sar_cold_trail"", weight = 15, flagName = ""BR_CHAIN_VARIANT_SAR_COLD_TRAIL"", score = -2, steps = {
          { message = ""$LANG_STORYCHAINCAPTUREDPILOT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SAR_BEACON"" },
          { message = ""$LANG_STORYCHAINSARCOLD$"", sound = ""Radio0"", delay = 50, flagName = ""BR_CHAIN_SAR_COLD_TRAIL"", score = -2 },
          { message = ""$LANG_STORYCHAINSARCOLD2$"", sound = ""Radio0"", delay = 90, flagName = ""BR_CHAIN_SAR_RECOVERY_DENIED"" },
        } },
    },
  },
  pow_transit = {
    variants = {
      { id = ""pow_real_convoy"", weight = 45, flagName = ""BR_CHAIN_VARIANT_POW_REAL"", steps = {
          { message = ""$LANG_STORYCHAINPOW1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_POW_INTEL"" },
          { message = ""$LANG_STORYCHAINPOW2$"", sound = ""Radio0"", delay = 35, flagName = ""BR_CHAIN_POW_ESCORTS_ONLY"" },
          { message = ""$LANG_STORYCHAINPOW3$"", sound = ""Radio0"", delay = 90, flagName = ""BR_CHAIN_POW_RECOVERY_TEAM"" },
        } },
      { id = ""pow_ambush_convoy"", weight = 30, flagName = ""BR_CHAIN_VARIANT_POW_AMBUSH"", steps = {
          { message = ""$LANG_STORYCHAINPOW1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_POW_INTEL"" },
          { message = ""$LANG_STORYCHAINPOWAMBUSH$"", sound = ""Radio0"", delay = 40, flagName = ""BR_CHAIN_POW_AMBUSH"", score = -2 },
          { message = ""$LANG_STORYCHAINPOW2$"", sound = ""Radio0"", delay = 85, flagName = ""BR_CHAIN_POW_ESCORTS_ONLY"" },
        } },
      { id = ""pow_decoy_convoy"", weight = 15, flagName = ""BR_CHAIN_VARIANT_POW_DECOY"", score = -1, steps = {
          { message = ""$LANG_STORYCHAINPOW1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_POW_INTEL"" },
          { message = ""$LANG_STORYCHAINPOWDECOY$"", sound = ""Radio0"", delay = 50, flagName = ""BR_CHAIN_POW_DECOY"", score = -1 },
          { message = ""$LANG_STORYCHAINPOWDECOY2$"", sound = ""Radio0"", delay = 85, flagName = ""BR_CHAIN_POW_RECHECK_ROUTE"" },
        } },
      { id = ""pow_moved_before_arrival"", weight = 10, flagName = ""BR_CHAIN_VARIANT_POW_MOVED"", score = -2, steps = {
          { message = ""$LANG_STORYCHAINPOW1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_POW_INTEL"" },
          { message = ""$LANG_STORYCHAINPOWMOVED$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_POW_MOVED"", score = -2 },
          { message = ""$LANG_STORYCHAINPOWMOVED2$"", sound = ""Radio0"", delay = 85, flagName = ""BR_CHAIN_POW_SEARCH_ROUTE"" },
        } },
    },
  },
  scud_hunt = {
    variants = {
      { id = ""scud_relocating_tel"", weight = 40, flagName = ""BR_CHAIN_VARIANT_SCUD_RELOCATING"", steps = {
          { message = ""$LANG_STORYCHAINSCUD1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SCUD_PREP"" },
          { message = ""$LANG_STORYCHAINSCUD2$"", sound = ""Radio0"", delay = 40, flagName = ""BR_CHAIN_SCUD_TEL_REFINED"" },
          { message = ""$LANG_STORYCHAINSCUDRELOCATE$"", sound = ""Radio0"", delay = 95, flagName = ""BR_CHAIN_SCUD_RELOCATING"" },
        } },
      { id = ""scud_launch_imminent"", weight = 35, flagName = ""BR_CHAIN_VARIANT_SCUD_LAUNCH"", score = -3, steps = {
          { message = ""$LANG_STORYCHAINSCUD1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SCUD_PREP"" },
          { message = ""$LANG_STORYCHAINSCUDLAUNCH$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_SCUD_LAUNCH_IMMINENT"", score = -2 },
          { message = ""$LANG_STORYCHAINSCUD3$"", sound = ""Radio0"", delay = 95, flagName = ""BR_CHAIN_SCUD_BOOST_PRIORITY"", score = -3 },
        } },
      { id = ""scud_decoy_tel"", weight = 15, flagName = ""BR_CHAIN_VARIANT_SCUD_DECOY"", steps = {
          { message = ""$LANG_STORYCHAINSCUD1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SCUD_PREP"" },
          { message = ""$LANG_STORYCHAINSCUDDECOY$"", sound = ""Radio0"", delay = 50, flagName = ""BR_CHAIN_SCUD_DECOY_TEL"" },
          { message = ""$LANG_STORYCHAINSCUDDECOY2$"", sound = ""Radio0"", delay = 90, flagName = ""BR_CHAIN_SCUD_SEARCH_EXPANDED"" },
        } },
      { id = ""scud_already_fired"", weight = 10, flagName = ""BR_CHAIN_VARIANT_SCUD_FIRED"", score = -4, steps = {
          { message = ""$LANG_STORYCHAINSCUD1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SCUD_PREP"" },
          { message = ""$LANG_STORYCHAINSCUDFIRED$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_SCUD_ALREADY_FIRED"", score = -4 },
          { message = ""$LANG_STORYCHAINSCUDFIRED2$"", sound = ""Radio0"", delay = 95, flagName = ""BR_CHAIN_SCUD_SECONDARY_SITE"" },
        } },
    },
  },
  ground_assault = {
    variants = {
      { id = ""ground_assault_breakthrough"", weight = 30, flagName = ""BR_CHAIN_VARIANT_GROUND_BREAKTHROUGH"", score = 2, steps = {
          { message = ""$LANG_STORYCHAINGROUNDASSAULT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_GROUND_ASSAULT_START_LINE"" },
          { message = ""$LANG_STORYCHAINGROUNDBREAKTHROUGH$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_GROUND_ASSAULT_BREAKTHROUGH"", score = 2 },
          { message = ""$LANG_STORYCHAINGROUNDBREAKTHROUGH2$"", sound = ""Radio0"", delay = 95, flagName = ""BR_CHAIN_GROUND_ASSAULT_EXPLOIT"" },
        } },
      { id = ""ground_assault_taking_fire"", weight = 40, flagName = ""BR_CHAIN_VARIANT_GROUND_TAKING_FIRE"", steps = {
          { message = ""$LANG_STORYCHAINGROUNDASSAULT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_GROUND_ASSAULT_START_LINE"" },
          { message = ""$LANG_STORYCHAINGROUNDASSAULT2$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_GROUND_ASSAULT_TAKING_FIRE"", score = -2 },
          { message = ""$LANG_STORYCHAINGROUNDASSAULT3$"", sound = ""Radio0"", delay = 110, flagName = ""BR_CHAIN_GROUND_ASSAULT_SUPPRESSION_REQUIRED"" },
        } },
      { id = ""ground_assault_retreat"", weight = 20, flagName = ""BR_CHAIN_VARIANT_GROUND_RETREAT"", score = -3, steps = {
          { message = ""$LANG_STORYCHAINGROUNDASSAULT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_GROUND_ASSAULT_START_LINE"" },
          { message = ""$LANG_STORYCHAINGROUNDRETREAT$"", sound = ""Radio0"", delay = 50, flagName = ""BR_CHAIN_GROUND_ASSAULT_RETREAT"", score = -3 },
          { message = ""$LANG_STORYCHAINGROUNDRETREAT2$"", sound = ""Radio0"", delay = 95, flagName = ""BR_CHAIN_GROUND_ASSAULT_COVER_RETREAT"" },
        } },
      { id = ""ground_assault_ambush"", weight = 10, flagName = ""BR_CHAIN_VARIANT_GROUND_AMBUSH"", score = -4, steps = {
          { message = ""$LANG_STORYCHAINGROUNDASSAULT1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_GROUND_ASSAULT_START_LINE"" },
          { message = ""$LANG_STORYCHAINGROUNDAMBUSH$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_GROUND_ASSAULT_AMBUSH"", score = -4 },
          { message = ""$LANG_STORYCHAINGROUNDAMBUSH2$"", sound = ""Radio0"", delay = 100, flagName = ""BR_CHAIN_GROUND_ASSAULT_REPLAN"" },
        } },
    },
  },
}
briefingRoom.storyBeats.beats = {
  { id = ""takeoff_check_in"", family = ""mission_phase"", trigger = ""mission_start"", chance = 75, message = ""$LANG_STORYBEATTAKEOFF$"", wingmanMessage = ""$LANG_WINGMANTAKEOFF$"", wingmanPosture = ""defend"" },
  { id = ""border_crossing"", family = ""zone_phase"", trigger = ""objective_proximity"", distance = 90000, chance = 65, message = ""$LANG_STORYBEATBORDER$"" },
  { id = ""target_approach"", family = ""strike_cas"", trigger = ""objective_proximity"", distance = 45000, chance = 80, message = ""$LANG_STORYBEATTARGETAPPROACH$"", wingmanMessage = ""$LANG_WINGMANTARGET$"", wingmanPosture = ""cover"" },
  { id = ""first_weapon_release"", family = ""combat"", trigger = ""weapon_release"", chance = 80, message = ""$LANG_STORYBEATWEAPONRELEASE$"", wingmanMessage = ""$LANG_WINGMANWEAPONS$"", wingmanPosture = ""cover"" },
  { id = ""sam_launch"", family = ""sam_sead"", trigger = ""sam_launch"", chance = 85, message = ""$LANG_STORYBEATSAMLAUNCH$"", wingmanMessage = ""$LANG_WINGMANSAMLAUNCH$"", wingmanPosture = ""defend"" },
  { id = ""player_damaged"", family = ""failure_mode"", trigger = ""player_damage"", chance = 85, message = ""$LANG_STORYBEATDAMAGE$"", score = -5, wingmanMessage = ""$LANG_WINGMANPLAYERDAMAGED$"", wingmanPosture = ""defend"" },
  { id = ""enemy_aircraft_destroyed"", family = ""cap_escort"", trigger = ""kill"", chance = 70, message = ""$LANG_STORYBEATAIRKILL$"" },
  { id = ""objective_success"", family = ""objective_state"", trigger = ""objective_complete"", chance = 90, message = ""$LANG_STORYBEATOBJECTIVECOMPLETE$"", wingmanMessage = ""$LANG_WINGMANOBJECTIVECOMPLETE$"", wingmanPosture = ""defend"" },
  { id = ""objective_failed"", family = ""failure_mode"", trigger = ""objective_failed"", chance = 90, message = ""$LANG_STORYBEATOBJECTIVEFAILED$"", score = -10 },
  { id = ""naval_contact"", family = ""naval"", trigger = ""weapon_release"", chance = 45, message = ""$LANG_STORYBEATNAVAL$"" },
  { id = ""logistics_update"", family = ""logistics"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 50, message = ""$LANG_STORYBEATLOGISTICS$"" },
  { id = ""quiet_moment"", family = ""quiet_moment"", trigger = ""time_elapsed"", after = " + quietSeconds + @", chance = 45, message = ""$LANG_STORYBEATQUIET$"" },
  { id = ""surprise_reveal"", family = ""surprise_reveal"", trigger = ""objective_proximity"", distance = 25000, chance = 55, message = ""$LANG_STORYBEATSURPRISE$"" },
  { id = ""captured_pilot_chain"", family = ""captured_pilot_rescue"", trigger = ""ejection"", chance = 80, flag = ""BR_STORY_CAPTURED_PILOT"", chainTemplate = ""sar_rescue"" },
  { id = ""diplomatic_incident_chain"", family = ""diplomatic_incident"", trigger = ""hit"", chance = 35, score = -5, chain = {
      { message = ""$LANG_STORYCHAINDIPLOMATIC1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_DIPLOMATIC_HOLD_FIRE"" },
      { message = ""$LANG_STORYCHAINDIPLOMATIC2$"", sound = ""Radio0"", delay = 30, flagName = ""BR_CHAIN_DIPLOMATIC_REVIEW"" },
      { message = ""$LANG_STORYCHAINDIPLOMATIC3$"", sound = ""Radio0"", delay = 70, flagName = ""BR_CHAIN_DIPLOMATIC_SCORE_ACTIVE"", score = -2 },
    } },
  { id = ""enemy_ace_chain"", family = ""enemy_ace"", trigger = ""objective_proximity"", distance = 70000, chance = 35, effect = ""push_reserve_air"", chain = {
      { message = ""$LANG_STORYCHAINACE1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_ACE_ACTIVE"" },
      { message = ""$LANG_STORYCHAINACE2$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_ACE_DRAG_WARNING"" },
      { message = ""$LANG_STORYCHAINACE3$"", sound = ""Radio0"", delay = 85, flagName = ""BR_CHAIN_ACE_EXIT_VECTOR"" },
    } },
  { id = ""cascading_sam_chain"", family = ""cascading_sam_network"", trigger = ""sam_launch"", chance = 45, flag = ""BR_STORY_CASCADING_SAM"", chain = {
      { message = ""$LANG_STORYCHAINSAM1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_SAM_OUTER_RING"" },
      { message = ""$LANG_STORYCHAINSAM2$"", sound = ""Radio0"", delay = 35, flagName = ""BR_CHAIN_SAM_INNER_RING"" },
      { message = ""$LANG_STORYCHAINSAM3$"", sound = ""Radio0"", delay = 90, flagName = ""BR_CHAIN_SAM_CORRIDOR_CONTESTED"", score = -2 },
    } },
  { id = ""defection_chain"", family = ""defection_sequence"", trigger = ""time_elapsed"", after = " + chainSeconds + @", chance = 30, flag = ""BR_STORY_DEFECTION"", chain = {
      { message = ""$LANG_STORYCHAINDEFECTION1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_DEFECTION_GUARD_CALL"" },
      { message = ""$LANG_STORYCHAINDEFECTION2$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_DEFECTION_ESCORT_ROE"" },
      { message = ""$LANG_STORYCHAINDEFECTION3$"", sound = ""Radio0"", delay = 90, flagName = ""BR_CHAIN_DEFECTION_CORRIDOR"" },
    } },
  { id = ""airliner_emergency_chain"", family = ""civilian_airliner_emergency"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 25, flag = ""BR_STORY_AIRLINER"", chain = {
      { message = ""$LANG_STORYCHAINAIRLINER1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_AIRLINER_EMERGENCY"" },
      { message = ""$LANG_STORYCHAINAIRLINER2$"", sound = ""Radio0"", delay = 35, flagName = ""BR_CHAIN_AIRLINER_ESCORT_REQUEST"" },
      { message = ""$LANG_STORYCHAINAIRLINER3$"", sound = ""Radio0"", delay = 80, flagName = ""BR_CHAIN_AIRLINER_DECONFLICTION_SCORE"", score = -2 },
    } },
  { id = ""carrier_defense_chain"", family = ""carrier_defense"", trigger = ""weapon_release"", chance = 35, flag = ""BR_STORY_CARRIER_DEFENSE"", chain = {
      { message = ""$LANG_STORYCHAINCARRIER1$"", sound = ""RadioHQNewObjective"", flagName = ""BR_CHAIN_CARRIER_THREAT"" },
      { message = ""$LANG_STORYCHAINCARRIER2$"", sound = ""Radio0"", delay = 45, flagName = ""BR_CHAIN_CARRIER_SCREEN_ACTIVE"" },
      { message = ""$LANG_STORYCHAINCARRIER3$"", sound = ""Radio0"", delay = 100, flagName = ""BR_CHAIN_CARRIER_STATUS_AFFECTS_RECOVERY"" },
    } },
  { id = ""scud_hunt_chain"", family = ""scud_hunt"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 45, flag = ""BR_STORY_SCUD_HUNT"", chainTemplate = ""scud_hunt"" },
  { id = ""pow_transit_chain"", family = ""pow_transit"", trigger = ""objective_complete"", chance = 35, flag = ""BR_STORY_POW_TRANSIT"", chainTemplate = ""pow_transit"" },
  { id = ""ground_assault_chain"", family = ""ground_assault_support"", trigger = ""objective_complete"", chance = 50, flag = ""BR_STORY_GROUND_ASSAULT"", chainTemplate = ""ground_assault"" },
  { id = ""jtac_contact"", family = ""jtac_cas"", trigger = ""objective_proximity"", distance = 35000, chance = 55, flag = ""BR_STORY_JTAC_CONTACT"", chain = {
      { message = ""$LANG_STORYBEATJTAC$"", sound = ""RadioHQNewObjective"" },
      { acknowledge = true, prompt = ""$LANG_RADIOACKJTACPROMPT$"", commandText = ""$LANG_RADIOACKJTAC$"", flagName = ""BR_ACK_JTAC_READY"", userFlag = ""BR_USER_ACK_JTAC_READY"", response = ""$LANG_RADIOACKJTACRESPONSE$"" },
      { message = ""$LANG_RADIOACKJTACFOLLOWUP$"", sound = ""Radio0"" },
    } },
  { id = ""awacs_picture"", family = ""awacs"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 45, message = ""$LANG_STORYBEATAWACS$"", flag = ""BR_STORY_AWACS"" },
  { id = ""tanker_state"", family = ""tanker"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 40, message = ""$LANG_STORYBEATTANKER$"", flag = ""BR_STORY_TANKER"", wingmanMessage = ""$LANG_WINGMANFUEL$"", wingmanPosture = ""defend"" },
  { id = ""rtb_call"", family = ""mission_phase"", trigger = ""objective_complete"", chance = 65, message = ""$LANG_STORYBEATRTB$"" },
  { id = ""wingman_damaged"", family = ""combat"", trigger = ""support_damage"", chance = 45, message = ""$LANG_STORYBEATWINGMANDAMAGE$"", score = -3, wingmanMessage = ""$LANG_WINGMANDAMAGED$"", wingmanPosture = ""defend"" },
  { id = ""carrier_under_attack"", family = ""supercarrier"", trigger = ""weapon_release"", chance = 35, message = ""$LANG_STORYBEATCARRIERUNDERATTACK$"", flag = ""BR_STORY_CARRIER_ATTACK"" },
  { id = ""freq_change"", family = ""comms"", trigger = ""time_elapsed"", after = " + quietSeconds + @", chance = 35, message = ""$LANG_STORYBEATFREQCHANGE$"", flag = ""BR_STORY_FREQ_CHANGE"" },
  { id = ""bingo_fuel_state"", family = ""fuel_state"", trigger = ""fuel_below"", fuel = 0.2, chance = 65, message = ""$LANG_STORYBEATBINGOFUEL$"", flag = ""BR_STORY_BINGO_FUEL"" },
  { id = ""home_airfield_closed"", family = ""divert_field"", trigger = ""time_elapsed"", after = " + lateRevealSeconds + @", chance = 25, message = ""$LANG_STORYBEATHOMEFIELDCLOSED$"", flag = ""BR_STORY_HOME_FIELD_CLOSED"" },
  { id = ""comms_jammed"", family = ""comms_jamming"", trigger = ""objective_proximity"", distance = 50000, chance = 35, message = ""$LANG_STORYBEATCOMMSJAMMED$"", flag = ""BR_STORY_COMMS_JAMMED"" },
  { id = ""roe_update_hold"", family = ""roe_update"", trigger = ""time_elapsed"", after = " + chainSeconds + @", chance = 30, flag = ""BR_STORY_ROE_HOLD"", score = -2, chain = {
      { message = ""$LANG_STORYBEATROEHOLD$"", sound = ""RadioHQNewObjective"" },
      { acknowledge = true, prompt = ""$LANG_RADIOACKROEPROMPT$"", commandText = ""$LANG_RADIOACKROE$"", flagName = ""BR_ACK_STORY_ROE_HOLD"", userFlag = ""BR_USER_ACK_STORY_ROE_HOLD"", response = ""$LANG_RADIOACKROERESPONSE$"" },
      { message = ""$LANG_RADIOACKROEFOLLOWUP$"", sound = ""Radio0"" },
    } },
  { id = ""sar_launch"", family = ""csar_launch"", trigger = ""ejection"", chance = 80, message = ""$LANG_STORYBEATSARLAUNCH$"", flag = ""BR_STORY_SAR_LAUNCH"" },
  { id = ""forward_base_lost"", family = ""forward_base_state"", trigger = ""objective_failed"", chance = 40, message = ""$LANG_STORYBEATFORWARDBASELOST$"", flag = ""BR_STORY_FORWARD_BASE_LOST"", score = -4 },
  { id = ""supercarrier_recovery_window"", family = ""supercarrier_recovery"", trigger = ""objective_complete"", chance = 35, message = ""$LANG_STORYBEATRECOVERYWINDOW$"", flag = ""BR_STORY_RECOVERY_WINDOW"" },
  { id = ""enemy_awacs_detected"", family = ""enemy_awacs"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 35, message = ""$LANG_STORYBEATENEMYAWACS$"", flag = ""BR_STORY_ENEMY_AWACS"" },
  { id = ""departure_mortar_attack"", family = ""departure_airfield_attack"", trigger = ""time_elapsed"", after = 90, chance = 25, message = ""$LANG_STORYBEATMORTARATTACK$"", flag = ""BR_STORY_DEPARTURE_MORTAR_ATTACK"" },
  { id = ""weather_divert"", family = ""weather_divert"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 30, message = ""$LANG_STORYBEATWEATHERDIVERT$"", flag = ""BR_STORY_WEATHER_DIVERT"" },
  { id = ""tower_cleared_departure"", family = ""mission_phase"", trigger = ""mission_start"", chance = 55, message = ""$LANG_STORYBEATTOWERCLEARED$"" },
  { id = ""wingman_airborne"", family = ""mission_phase"", trigger = ""mission_start"", chance = 50, message = ""$LANG_STORYBEATWINGMANAIRBORNE$"" },
  { id = ""tanker_on_station"", family = ""tanker"", trigger = ""time_elapsed"", after = " + earlySeconds + @", chance = 35, message = ""$LANG_STORYBEATTANKERONSTATION$"", flag = ""BR_STORY_TANKER_ON_STATION"" },
  { id = ""civilian_departure_freq"", family = ""civilian_air_traffic"", trigger = ""time_elapsed"", after = " + earlySeconds + @", chance = 25, message = ""$LANG_STORYBEATCIVILIANFREQ$"", flag = ""BR_STORY_CIVILIAN_FREQ"" },
  { id = ""master_arm_hot"", family = ""mission_phase"", trigger = ""objective_proximity"", distance = 60000, chance = 55, message = ""$LANG_STORYBEATMASTERARM$"" },
  { id = ""ew_corridor_open"", family = ""ew_support"", trigger = ""time_elapsed"", after = " + earlySeconds + @", chance = 35, message = ""$LANG_STORYBEATEWCORRIDOR$"", flag = ""BR_STORY_EW_CORRIDOR"" },
  { id = ""enemy_group_detected"", family = ""cap_escort"", trigger = ""objective_proximity"", distance = 85000, chance = 45, message = ""$LANG_STORYBEATENEMYDETECTED$"" },
  { id = ""bvr_shot_called"", family = ""cap_escort"", trigger = ""weapon_release"", chance = 35, message = ""$LANG_STORYBEATBVRSHOT$"" },
  { id = ""enemy_gci_vector"", family = ""gci_intercept"", trigger = ""objective_proximity"", distance = 70000, chance = 35, message = ""$LANG_STORYBEATENEMYGCI$"", effect = ""push_reserve_air"" },
  { id = ""air_picture_clear"", family = ""cap_escort"", trigger = ""objective_complete"", chance = 45, message = ""$LANG_STORYBEATAIRPICTURECLEAR$"" },
  { id = ""guns_kill_confirmed"", family = ""combat"", trigger = ""kill"", chance = 25, message = ""$LANG_STORYBEATGUNSKILL$"" },
  { id = ""wingman_ejected"", family = ""failure_mode"", trigger = ""ejection"", chance = 30, message = ""$LANG_STORYBEATWINGMANEJECTED$"", score = -4 },
  { id = ""last_friendly_in_zone"", family = ""failure_mode"", trigger = ""support_damage"", chance = 25, message = ""$LANG_STORYBEATLASTFRIENDLY$"", score = -3 },
  { id = ""rwr_spike"", family = ""sam_sead"", trigger = ""objective_proximity"", distance = 52000, chance = 45, message = ""$LANG_STORYBEATRWRSPIKE$"", wingmanMessage = ""$LANG_WINGMANRWR$"", wingmanPosture = ""defend"" },
  { id = ""magnum_call"", family = ""sam_sead"", trigger = ""weapon_release"", chance = 30, message = ""$LANG_STORYBEATMAGNUM$"" },
  { id = ""harm_miss_warning"", family = ""sam_sead"", trigger = ""sam_launch"", chance = 25, message = ""$LANG_STORYBEATHARMMISS$"", score = -2 },
  { id = ""sam_site_silent"", family = ""sam_sead"", trigger = ""objective_complete"", chance = 40, message = ""$LANG_STORYBEATSAMSILENT$"" },
  { id = ""corridor_clear"", family = ""sam_sead"", trigger = ""objective_complete"", chance = 30, message = ""$LANG_STORYBEATCORRIDORCLEAR$"" },
  { id = ""sam_relocation_update"", family = ""sam_sead"", trigger = ""time_elapsed"", after = " + midSeconds + @", chance = 35, message = ""$LANG_STORYBEATSAMRELOCATED$"", flag = ""BR_STORY_SAM_RELOCATED"" },
  { id = ""laser_code_match"", family = ""jtac_cas"", trigger = ""objective_proximity"", distance = 24000, chance = 35, message = ""$LANG_STORYBEATLASERCODE$"", wingmanMessage = ""$LANG_WINGMANLASER$"", wingmanPosture = ""cover"" },
  { id = ""bomb_on_target"", family = ""strike_cas"", trigger = ""hit"", chance = 45, message = ""$LANG_STORYBEATBOMBONTARGET$"" },
  { id = ""near_miss_bda"", family = ""strike_cas"", trigger = ""hit"", chance = 18, message = ""$LANG_STORYBEATNEARMISS$"", score = -2 },
  { id = ""jtac_silent"", family = ""jtac_cas"", trigger = ""support_damage"", chance = 30, message = ""$LANG_STORYBEATJTACSILENT$"", score = -3 },
  { id = ""strike_egress"", family = ""strike_cas"", trigger = ""objective_complete"", chance = 50, message = ""$LANG_STORYBEATSTRIKEEGRESS$"" },
  { id = ""bridge_span_down"", family = ""bridge_strike"", trigger = ""objective_complete"", chance = 35, message = ""$LANG_STORYBEATBRIDGEDOWN$"" },
  { id = ""runway_closed"", family = ""airfield_strike"", trigger = ""objective_complete"", chance = 35, message = ""$LANG_STORYBEATRUNWAYCLOSED$"" },
  { id = ""hangar_destroyed"", family = ""airfield_strike"", trigger = ""objective_complete"", chance = 30, message = ""$LANG_STORYBEATHANGARDESTROYED$"" },
  { id = ""target_hardened"", family = ""strike_cas"", trigger = ""objective_proximity"", distance = 25000, chance = 30, message = ""$LANG_STORYBEATTARGETHARDENED$"" },
  { id = ""secondary_cookoff"", family = ""strike_cas"", trigger = ""hit"", chance = 30, message = ""$LANG_STORYBEATCOOKOFF$"" },
  { id = ""bda_recon_requested"", family = ""photo_recon"", trigger = ""objective_complete"", chance = 35, message = ""$LANG_STORYBEATBDARECON$"" },
  { id = ""escort_package_ingress"", family = ""cap_escort"", trigger = ""time_elapsed"", after = " + midSeconds + @", chance = 35, message = ""$LANG_STORYBEATESCORTINGRESS$"" },
  { id = ""escort_threat_inbound"", family = ""cap_escort"", trigger = ""objective_proximity"", distance = 65000, chance = 35, message = ""$LANG_STORYBEATESCORTTHREAT$"", wingmanMessage = ""$LANG_WINGMANESCORTTHREAT$"", wingmanPosture = ""engage"" },
  { id = ""escort_package_lost"", family = ""cap_escort"", trigger = ""support_damage"", chance = 25, message = ""$LANG_STORYBEATESCORTLOST$"", score = -5 },
  { id = ""escort_complete_sweep"", family = ""cap_escort"", trigger = ""objective_complete"", chance = 35, message = ""$LANG_STORYBEATESCORTCOMPLETE$"" },
  { id = ""vip_escort_public_eye"", family = ""vip_escort"", trigger = ""time_elapsed"", after = " + earlySeconds + @", chance = 25, message = ""$LANG_STORYBEATVIPSTART$"" },
  { id = ""vip_threat_pop_up"", family = ""vip_escort"", trigger = ""objective_proximity"", distance = 60000, chance = 30, message = ""$LANG_STORYBEATVIPTHREAT$"" },
  { id = ""zone_violator"", family = ""intercept_roe"", trigger = ""objective_proximity"", distance = 90000, chance = 30, message = ""$LANG_STORYBEATZONEVIOLATOR$"" },
  { id = ""visual_id_required"", family = ""intercept_roe"", trigger = ""objective_proximity"", distance = 40000, chance = 30, message = ""$LANG_STORYBEATVISUALID$"", effect = ""identify_before_release"", markerText = ""$LANG_REACTIVEVISUALIDMARKER$"", specialTargetMessage = ""$LANG_STORYBEATVISUALIDMARKED$"", violationMessage = ""$LANG_REACTIVEROEPENALTY$"", specialFlag = ""BR_STORY_VISUAL_ID_REQUIRED"", roePenalty = -8, smokeColor = ""white"", wingmanMessage = ""$LANG_WINGMANVISUALID$"", wingmanPosture = ""identify"" },
  { id = ""surface_contact"", family = ""naval"", trigger = ""objective_proximity"", distance = 60000, chance = 35, message = ""$LANG_STORYBEATSURFACECONTACT$"" },
  { id = ""anti_ship_release"", family = ""naval"", trigger = ""weapon_release"", chance = 35, message = ""$LANG_STORYBEATANTISHIPRELEASE$"" },
  { id = ""ship_hit"", family = ""naval"", trigger = ""hit"", chance = 35, message = ""$LANG_STORYBEATSHIPHIT$"", wingmanMessage = ""$LANG_WINGMANSHIPHIT$"", wingmanPosture = ""cover"" },
  { id = ""torpedo_in_water"", family = ""naval"", trigger = ""weapon_release"", chance = 25, message = ""$LANG_STORYBEATTORPEDO$"", flag = ""BR_STORY_TORPEDO"" },
  { id = ""carrier_struck"", family = ""carrier_defense"", trigger = ""support_damage"", chance = 25, message = ""$LANG_STORYBEATCARRIERSTRUCK$"", score = -6 },
  { id = ""encrypted_intercept"", family = ""comms_intel"", trigger = ""time_elapsed"", after = " + midSeconds + @", chance = 35, message = ""$LANG_STORYBEATINTERCEPT$"", flag = ""BR_STORY_INTERCEPT"", wingmanMessage = ""$LANG_WINGMANINTEL$"", wingmanPosture = ""defend"" },
  { id = ""intercept_decoded"", family = ""comms_intel"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 30, message = ""$LANG_STORYBEATDECODED$"", flag = ""BR_STORY_DECODED"" },
  { id = ""enemy_fighter_bingo"", family = ""comms_intel"", trigger = ""kill"", chance = 25, message = ""$LANG_STORYBEATENEMYBINGO$"" },
  { id = ""enemy_commander_voice"", family = ""comms_intel"", trigger = ""objective_proximity"", distance = 35000, chance = 25, message = ""$LANG_STORYBEATCOMMANDER$"" },
  { id = ""humint_target_moved"", family = ""comms_intel"", trigger = ""time_elapsed"", after = " + midSeconds + @", chance = 30, message = ""$LANG_STORYBEATHUMINTMOVED$"", flag = ""BR_STORY_HUMINT_MOVED"" },
  { id = ""uav_link_lost"", family = ""comms_intel"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 25, message = ""$LANG_STORYBEATUAVLOST$"", flag = ""BR_STORY_UAV_LOST"" },
  { id = ""tanker_offline_story"", family = ""logistics"", trigger = ""time_elapsed"", after = " + logisticsSeconds + @", chance = 25, message = ""$LANG_STORYBEATTANKEROFFLINE$"", flag = ""BR_STORY_TANKER_OFFLINE"" },
  { id = ""alternate_tanker_dispatched"", family = ""logistics"", trigger = ""fuel_below"", fuel = 0.25, chance = 30, message = ""$LANG_STORYBEATALTTANKER$"", flag = ""BR_STORY_ALT_TANKER"" },
  { id = ""forward_base_captured"", family = ""forward_base_state"", trigger = ""objective_complete"", chance = 25, message = ""$LANG_STORYBEATFORWARDBASECAPTURED$"", score = 4 },
  { id = ""package_low_ordnance"", family = ""logistics"", trigger = ""weapon_release"", chance = 20, message = ""$LANG_STORYBEATLOWORDNANCE$"" },
  { id = ""multiple_bingo_calls"", family = ""fuel_state"", trigger = ""fuel_below"", fuel = 0.28, chance = 25, message = ""$LANG_STORYBEATMULTIBINGO$"" },
  { id = ""mez_entered"", family = ""zone_phase"", trigger = ""objective_proximity"", distance = 55000, chance = 35, message = ""$LANG_STORYBEATMEZENTERED$"", wingmanMessage = ""$LANG_WINGMANMEZ$"", wingmanPosture = ""defend"" },
  { id = ""mez_exited"", family = ""zone_phase"", trigger = ""objective_complete"", chance = 30, message = ""$LANG_STORYBEATMEZEXITED$"" },
  { id = ""aaa_box_warning"", family = ""zone_phase"", trigger = ""altitude_below"", altitude = 1200, distance = 20000, chance = 35, message = ""$LANG_STORYBEATAAABOX$"" },
  { id = ""no_fly_line_warning"", family = ""zone_phase"", trigger = ""objective_proximity"", distance = 95000, chance = 30, message = ""$LANG_STORYBEATNOFLYWARNING$"" },
  { id = ""kill_box_weapons_free"", family = ""zone_phase"", trigger = ""objective_proximity"", distance = 30000, chance = 35, message = ""$LANG_STORYBEATKILLBOXFREE$"" },
  { id = ""kill_box_weapons_hold"", family = ""zone_phase"", trigger = ""objective_complete"", chance = 25, message = ""$LANG_STORYBEATKILLBOXHOLD$"" },
  { id = ""weather_window_open"", family = ""weather_window"", trigger = ""time_elapsed"", after = " + earlySeconds + @", chance = 25, message = ""$LANG_STORYBEATWEATHEROPEN$"", wingmanMessage = ""$LANG_WINGMANWEATHER$"", wingmanPosture = ""defend"" },
  { id = ""convoy_shift_change"", family = ""scheduled_ground_activity"", trigger = ""time_elapsed"", after = " + midSeconds + @", chance = 30, message = ""$LANG_STORYBEATCONVOYSHIFT$"" },
  { id = ""decoy_site_real"", family = ""surprise_reveal"", trigger = ""weapon_release"", chance = 25, message = ""$LANG_STORYBEATDECOYREAL$"" },
  { id = ""awacs_spoof_warning"", family = ""surprise_reveal"", trigger = ""time_elapsed"", after = " + quietSeconds + @", chance = 25, message = ""$LANG_STORYBEATAWACSSPOOF$"", score = -2 },
  { id = ""tanker_masquerade"", family = ""surprise_reveal"", trigger = ""objective_proximity"", distance = 70000, chance = 18, message = ""$LANG_STORYBEATTANKERMASQUERADE$"" },
  { id = ""previous_strike_fires"", family = ""atmospheric"", trigger = ""objective_proximity"", distance = 42000, chance = 30, message = ""$LANG_STORYBEATFIRES$"" },
  { id = ""oil_well_smoke"", family = ""atmospheric"", trigger = ""objective_proximity"", distance = 50000, chance = 25, message = ""$LANG_STORYBEATOILSMOKE$"" },
  { id = ""local_guard_chatter"", family = ""atmospheric"", trigger = ""time_elapsed"", after = " + midSeconds + @", chance = 25, message = ""$LANG_STORYBEATLOCALCHATTER$"" },
  { id = ""weapon_malfunction_report"", family = ""failure_mode"", trigger = ""weapon_release"", chance = 12, message = ""$LANG_STORYBEATWEAPONMALFUNCTION$"", score = -2 },
  { id = ""radar_failure_report"", family = ""failure_mode"", trigger = ""time_elapsed"", after = " + midSeconds + @", chance = 15, message = ""$LANG_STORYBEATRADARFAILURE$"", score = -2 },
  { id = ""engine_flameout_call"", family = ""failure_mode"", trigger = ""player_damage"", chance = 18, message = ""$LANG_STORYBEATENGINEFLAMEOUT$"", score = -3 },
  { id = ""awacs_goes_silent"", family = ""failure_mode"", trigger = ""time_elapsed"", after = " + lateRevealSeconds + @", chance = 15, message = ""$LANG_STORYBEATAWACSSILENT$"", score = -2 },
  { id = ""solo_player_support_delay"", family = ""quiet_moment"", trigger = ""time_elapsed"", after = " + quietSeconds + @", chance = 20, message = ""$LANG_STORYBEATSOLO$"" },
  { id = ""radio_silence_window"", family = ""quiet_moment"", trigger = ""time_elapsed"", after = " + quietSeconds + @", chance = 25, message = ""$LANG_STORYBEATRADIOSILENCE$"" },
  { id = ""guard_bleedthrough"", family = ""atmospheric"", trigger = ""time_elapsed"", after = " + earlySeconds + @", chance = 20, message = ""$LANG_STORYBEATGUARDBLEED$"" },
  { id = ""birthday_call"", family = ""quiet_moment"", trigger = ""time_elapsed"", after = " + lateRevealSeconds + @", chance = 12, message = ""$LANG_STORYBEATBIRTHDAY$"" },
}
briefingRoom.storyBeats.start()
";
        }

        private static string BuildRandomSetbackEventsLua(string hiddenSamGroupName, int randomSetbackChance) => BuildRandomSetbackEventsLua(hiddenSamGroupName, randomSetbackChance, 80);

        private static string BuildRandomSetbackEventsLua(string hiddenSamGroupName, int randomSetbackChance, double missionDistanceNm)
        {
            var hiddenSamGroupLua = string.IsNullOrEmpty(hiddenSamGroupName) ? "nil" : $@"""{hiddenSamGroupName}""";
            var intervalMin = GetMissionPacingSeconds(missionDistanceNm, 2.5, 150, 420);
            var intervalMax = GetMissionPacingSeconds(missionDistanceNm, 4.0, 240, 720);
            return @"
briefingRoom.mission = briefingRoom.mission or {}
briefingRoom.mission.missionFeatures = briefingRoom.mission.missionFeatures or {}
briefingRoom.mission.missionFeatures.randomSetbacks = briefingRoom.mission.missionFeatures.randomSetbacks or {}
briefingRoom.mission.missionFeatures.randomSetbacks.chance = " + randomSetbackChance + @"
briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin = " + intervalMin + @"
briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax = " + intervalMax + @"
briefingRoom.mission.missionFeatures.randomSetbacks.foreshadowChance = 65
briefingRoom.mission.missionFeatures.randomSetbacks.antiForeshadowChance = 35
briefingRoom.mission.missionFeatures.randomSetbacks.events = {
  {
    id = ""target_relocated"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"", ""FlyNearEnemy"" },
    chance = 30,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWINTEL$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWEASY$"",
    radioMessage = ""$LANG_RANDOMSETBACKTARGETRELOCATED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event)
    end,
  },
  {
    id = ""strike_target_reinforced"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"", ""SupportAttack"" },
    chance = 25,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWTHREAT$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWEASY$"",
    radioMessage = ""$LANG_RANDOMSETBACKTARGETREINFORCED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event, 1, 3)
    end,
  },
  {
    id = ""sam_active"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"", ""FlyNearEnemy"", ""SupportAttack"", ""DefendAttack"" },
    chance = 20,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWSAM$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWQUIET$"",
    radioMessage = ""$LANG_RANDOMSETBACKSAMACTIVE$"",
    radioSound = ""RadioHQNewObjective"",
    activateGroupName = " + hiddenSamGroupLua + @",
  },
  {
    id = ""strike_intel_wrong"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKINTELWRONG$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event)
    end,
  },
  {
    id = ""strike_targets_dispersed"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKTARGETSDISPERSED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 3000, 10000)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event, 1, 2)
    end,
  },
  {
    id = ""air_reinforcements_inbound"",
    taskTypes = { ""HoldSuperiority"", ""Escort"", ""FlyNearAlly"", ""FlyNearEnemy"" },
    chance = 25,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWAIR$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWEASY$"",
    radioMessage = ""$LANG_RANDOMSETBACKREINFORCEMENTS$"",
    radioSound = ""RadioHQCAPSupport"",
    callback = function(event)
      if briefingRoom.aircraftActivator ~= nil then
        briefingRoom.aircraftActivator.pushFromReserveQueue()
      end
    end,
  },
  {
    id = ""air_picture_changed"",
    taskTypes = { ""HoldSuperiority"", ""Escort"", ""FlyNearAlly"", ""FlyNearEnemy"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKAIRPICTURECHANGED$"",
    radioSound = ""RadioHQCAPSupport"",
    flagName = ""BR_RANDOMSETBACK_AIR_PICTURE_CHANGED"",
  },
  {
    id = ""air_friendlies_delayed"",
    taskTypes = { ""HoldSuperiority"", ""Escort"", ""FlyNearAlly"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKFRIENDLIESDELAYED$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_FRIENDLIES_DELAYED"",
  },
  {
    id = ""escort_principal_delayed"",
    taskTypes = { ""Escort"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKESCORTDELAYED$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_ESCORT_DELAYED"",
  },
  {
    id = ""transport_lz_compromised"",
    taskTypes = { ""TransportCargo"", ""TransportDynamicCargo"", ""TransportTroops"", ""ExtractTroops"", ""LandNearAlly"", ""LandNearEnemy"", ""CaptureLocation"" },
    chance = 30,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWGROUND$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWEASY$"",
    radioMessage = ""$LANG_RANDOMSETBACKLZCOMPROMISED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 1500, 7000)
    end,
  },
  {
    id = ""transport_ground_fire"",
    taskTypes = { ""TransportCargo"", ""TransportDynamicCargo"", ""TransportTroops"", ""ExtractTroops"", ""LandNearAlly"", ""LandNearEnemy"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKGROUNDFIRE$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_GROUND_FIRE"",
  },
  {
    id = ""transport_delay"",
    taskTypes = { ""TransportCargo"", ""TransportDynamicCargo"", ""TransportTroops"", ""ExtractTroops"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKTRANSPORTDELAY$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_TRANSPORT_DELAY"",
  },
  {
    id = ""ground_counterattack"",
    taskTypes = { ""DefendAttack"", ""SupportAttack"", ""Hold"", ""CaptureLocation"" },
    chance = 30,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWGROUND$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWEASY$"",
    radioMessage = ""$LANG_RANDOMSETBACKCOUNTERATTACK$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event, 1, 4)
    end,
  },
  {
    id = ""ground_push_stalled"",
    taskTypes = { ""DefendAttack"", ""SupportAttack"", ""Hold"", ""CaptureLocation"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKFRIENDLYPUSHSTALLED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.stallFriendlyPush()
    end,
  },
  {
    id = ""ground_axis_changed"",
    taskTypes = { ""DefendAttack"", ""SupportAttack"", ""Hold"", ""CaptureLocation"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKGROUNDAXISCHANGED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 2000, 8000)
    end,
  },
  {
    id = ""recon_emissions_intermittent"",
    taskTypes = { ""FlyNearEnemy"", ""FlyNearAlly"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKEMISSIONSINTERMITTENT$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_EMISSIONS_INTERMITTENT"",
  },
  {
    id = ""recon_target_moved"",
    taskTypes = { ""FlyNearEnemy"", ""FlyNearAlly"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKRECONTARGETMOVED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 3000, 12000)
    end,
  },
  {
    id = ""recon_patrol_alerted"",
    taskTypes = { ""FlyNearEnemy"", ""FlyNearAlly"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKPATROLALERTED$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_PATROL_ALERTED"",
  },
  {
    id = ""civilian_traffic_restriction"",
    taskTypes = { ""Disable"", ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""FlyNearEnemy"", ""ShowOfForce"" },
    chance = 18,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWCIVILIAN$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWQUIET$"",
    radioMessage = ""$LANG_RANDOMSETBACKCIVILIANTRAFFIC$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_CIVILIAN_TRAFFIC"",
  },
  {
    id = ""weather_window_closing"",
    taskTypes = { ""FlyNearEnemy"", ""FlyNearAlly"", ""DestroyAll"", ""TransportCargo"", ""TransportDynamicCargo"", ""TransportTroops"", ""ExtractTroops"" },
    chance = 18,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWWEATHER$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWEASY$"",
    radioMessage = ""$LANG_RANDOMSETBACKWEATHERWINDOW$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_WEATHER_WINDOW"",
  },
  {
    id = ""tanker_offline"",
    taskTypes = { ""Escort"", ""HoldSuperiority"", ""FlyNearEnemy"", ""DestroyAll"", ""DestroyAllExceptAirDefense"" },
    chance = 16,
    foreshadowMessage = ""$LANG_RANDOMSETBACKFORESHADOWLOGISTICS$"",
    antiForeshadowMessage = ""$LANG_RANDOMSETBACKANTIFORESHADOWEASY$"",
    radioMessage = ""$LANG_RANDOMSETBACKTANKEROFFLINE$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_TANKER_OFFLINE"",
  },
  {
    id = ""supporting_force_retreating"",
    taskTypes = { ""DefendAttack"", ""SupportAttack"", ""CaptureLocation"", ""Hold"", ""Escort"" },
    chance = 24,
    radioMessage = ""$LANG_RANDOMSETBACKSUPPORTRETREAT$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_SUPPORT_RETREAT"",
  },
  {
    id = ""enemy_decoys_reported"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"", ""FlyNearEnemy"", ""FlyNearAlly"" },
    chance = 18,
    radioMessage = ""$LANG_RANDOMSETBACKDECOYS$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_DECOYS"",
  },
  {
    id = ""command_authority_delay"",
    taskTypes = { ""ShowOfForce"", ""Interception"", ""Escort"", ""FlyNearAlly"" },
    chance = 15,
    radioMessage = ""$LANG_RANDOMSETBACKAUTHORITYDELAY$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_AUTHORITY_DELAY"",
  },
}
";
        }

        private static double GetMissionDistanceNm(DCSMission mission)
        {
            if (mission.ObjectiveCoordinates.Count == 0)
                return mission.TemplateRecord.FlightPlanObjectiveDistance.Min;

            return mission.AverageInitialPosition.GetDistanceFrom(mission.ObjectivesCenter) * Toolbox.METERS_TO_NM;
        }

        private static int GetMissionPacingSeconds(double missionDistanceNm, double secondsPerNm, int minimum, int maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, (int)Math.Round(missionDistanceNm * secondsPerNm)));
        }

        private static string TryCreateRandomSetbackSamGroup(IBriefingRoom briefingRoom, ref DCSMission mission)
        {
            var families = new List<UnitFamily>
            {
                UnitFamily.VehicleSAMShortIR,
                UnitFamily.VehicleSAMShort,
                UnitFamily.VehicleAAA,
                UnitFamily.InfantryMANPADS
            };
            var validSpawnPoints = new[] { SpawnPointType.LandSmall, SpawnPointType.LandMedium, SpawnPointType.LandLarge };
            var spawnPoint = SpawnPointSelector.GetRandomSpawnPoint(
                briefingRoom.Database,
                ref mission,
                validSpawnPoints,
                mission.ObjectivesCenter,
                new MinMaxD(5, 25),
                mission.AverageInitialPosition,
                new MinMaxD(5, 99999),
                GeneratorTools.GetSpawnPointCoalition(mission.TemplateRecord, Side.Enemy),
                UnitFamily.VehicleSAMShort);

            if (!spawnPoint.HasValue)
            {
                briefingRoom.PrintTranslatableWarning("NoSpawnPointForMissionFeature", "RandomSetbacks");
                return "";
            }

            var extraSettings = new Dictionary<string, object>();
            var (units, unitDBs) = UnitGenerator.GetUnits(
                briefingRoom,
                ref mission,
                families,
                1,
                Side.Enemy,
                GroupFlags.AlwaysHidden,
                ref extraSettings,
                true);

            if (units.Count == 0 || unitDBs.Count == 0)
            {
                SpawnPointSelector.RecoverSpawnPoint(ref mission, spawnPoint.Value);
                return "";
            }

            var groupInfo = UnitGenerator.AddUnitGroup(
                briefingRoom,
                ref mission,
                units,
                Side.Enemy,
                unitDBs.First().Families.First(),
                "Vehicle",
                "Vehicle",
                spawnPoint.Value,
                GroupFlags.AlwaysHidden,
                extraSettings);

            if (!groupInfo.HasValue)
            {
                SpawnPointSelector.RecoverSpawnPoint(ref mission, spawnPoint.Value);
                return "";
            }

            groupInfo.Value.DCSGroup.LateActivation = true;
            groupInfo.Value.DCSGroup.HiddenOnMFD = true;
            groupInfo.Value.DCSGroup.HiddenOnPlanner = true;

            return groupInfo.Value.Name;
        }

        private static void ForEachAirbase(IBriefingRoom briefingRoom, ref DCSMission mission, string featureID, DBEntryFeatureMission featureDB, Coalition coalition)
        {
            var activeAirbases = mission.PopulatedAirbaseIds[coalition];
            var theaterId = mission.TheaterID.ToLower();
            var airbases = briefingRoom.Database.GetAllEntries<DBEntryAirbase>().Where(x => x.Theater == theaterId && activeAirbases.Contains(x.DCSID)).ToList();
            foreach (DBEntryAirbase airbase in airbases)
            {

                Coordinates? spawnPoint = SpawnPointSelector.GetNearestSpawnPoint(mission, featureDB.UnitGroupValidSpawnPoints, airbase.Coordinates);
                if (!spawnPoint.HasValue) // No spawn point found
                {
                    throw new BriefingRoomException(briefingRoom.Database, mission.LangKey, "NoSpawnPointForMissionFeature", featureID);
                }

                Dictionary<string, object> extraSettings = new() { { "TACAN_NAME", airbase.UIDisplayName.Get(mission.LangKey) } };
                GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, spawnPoint.Value, spawnPoint.Value, ref extraSettings);

                AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);
                if (featureID == "TacanAirbases")
                    AppendTacanToBriefing(ref mission, airbase.UIDisplayName.Get(mission.LangKey), extraSettings);

            }
        }

        private static void ForEachCarrier(IBriefingRoom briefingRoom, ref DCSMission mission, DBEntryFeatureMission featureDB)
        {
            var carriers = mission.CarrierDictionary
                .Where(x => !x.Value.GroupInfo.UnitDB.Families.Contains(UnitFamily.FOB))
                .Select(x => x.Value)
                .ToList();
            foreach (var carrier in carriers)
            {

                var coordinates = carrier.GroupInfo.Coordinates + Coordinates.CreateRandom(30, 100);
                Dictionary<string, object> extraSettings = new() { { "CarrierGroupId", carrier.GroupInfo.GroupID } };
                GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, coordinates, coordinates, ref extraSettings);

                AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);

            }
        }

        private static void ForEachFob(IBriefingRoom briefingRoom, ref DCSMission mission, string featureID, DBEntryFeatureMission featureDB)
        {
            var fobs = mission.CarrierDictionary
                .Where(x => x.Value.GroupInfo.UnitDB.Families.Contains(UnitFamily.FOB))
                .Select(x => x.Value)
                .ToList();
            foreach (var fob in fobs)
            {

                var coordinates = fob.GroupInfo.Coordinates + Coordinates.CreateRandom(150, 400);
                Dictionary<string, object> extraSettings = new() { { "TACAN_NAME", fob.GroupInfo.Name.Replace("FOB ", "") } };
                GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, coordinates, coordinates, ref extraSettings);

                AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);
                if (featureID == "TacanFOBs")
                    AppendTacanToBriefing(ref mission, fob.GroupInfo.Name, extraSettings);
            }
        }

        private static void AppendTacanToBriefing(ref DCSMission mission, string name, Dictionary<string, object> extraSettings)
        {
            var airbaseBriefingItems = mission.Briefing.GetItems(DCSMissionBriefingItemType.Airbase);
            var airbaseIdx = airbaseBriefingItems.FindIndex(x => x.StartsWith(name));
            if (airbaseIdx == -1)
                return;
            var airbaseStr = airbaseBriefingItems[airbaseIdx];
            airbaseStr += $"{(!airbaseStr.EndsWith("\t") ? "/" : "")}{extraSettings.GetValueOrDefault("TACANChannel", "")}X";
            mission.Briefing.UpdateItem(DCSMissionBriefingItemType.Airbase, airbaseIdx, airbaseStr);
        }
    }

}
