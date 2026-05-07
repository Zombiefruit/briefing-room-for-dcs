using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using BriefingRoom4DCS.Generator.Mission;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Tests;

[Collection("Database collection")]
public class ExecutionPlanReactiveStoryTests
{
    private readonly DatabaseFixture fixture;

    public ExecutionPlanReactiveStoryTests(DatabaseFixture fixture)
    {
        this.fixture = fixture;
    }

    [Fact]
    public void AdvancedMissionFeatureSettingsAreClampedAndSavedInTemplates()
    {
        var template = new MissionTemplate(fixture.Db)
        {
            ReactiveScriptingIntensity = 125,
            StoryBeatDensity = -10,
        };

        Assert.Equal(100, template.ReactiveScriptingIntensity);
        Assert.Equal(0, template.StoryBeatDensity);

        template.ReactiveScriptingIntensity = 65;
        template.StoryBeatDensity = 40;

        var roundTrip = new MissionTemplate(fixture.Db);
        roundTrip.LoadFromString(Encoding.ASCII.GetString(template.GetIniBytes()));

        Assert.Equal(65, roundTrip.ReactiveScriptingIntensity);
        Assert.Equal(40, roundTrip.StoryBeatDensity);
    }

    [Fact]
    public void ReactiveScriptingFeatureIncludesBundledMooseAndRuntime()
    {
        var feature = fixture.Db.GetEntry<Data.DBEntryFeatureMission>("ReactiveScripting");

        Assert.NotNull(feature);
        Assert.Contains("Moose_.lua", feature.IncludeLua);
        Assert.Contains("ReactiveScripting.lua", feature.IncludeLua);
    }

    [Fact]
    public void ReactiveScriptingLuaUsesMooseAndCoversReferenceScenarioFamilies()
    {
        var lua = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "MissionFeatures",
            "ReactiveScripting.lua"));
        var generated = InvokeStringBuilder("BuildReactiveScriptingLua", 70);

        Assert.Contains("SCHEDULER", lua);
        Assert.Contains("SPAWN:New", lua);
        Assert.Contains("getAllPlayers", lua);
        Assert.Contains("getNearestPlayerToObjective", lua);
        Assert.Contains("applyWingmanReaction", lua);
        Assert.Contains("wingmanSupport.react", lua);
        Assert.Contains("applyIdentifyBeforeRelease", lua);
        Assert.Contains("markToCoalition", lua);
        Assert.Contains("trigger.action.smoke", lua);
        Assert.Contains("registerSpecialTarget", lua);
        Assert.Contains("handleSpecialTargetHit", lua);
        Assert.Contains("penalizedById", lua);
        Assert.Contains("BR_REACTIVE_ROE_VIOLATION", lua);
        Assert.Contains("commandGroupToPoint", lua);
        Assert.Contains("controller:setTask(task)", lua);
        Assert.Contains("setGroupCombatPosture", lua);
        Assert.Contains("SUPPRESSION:New", lua);
        Assert.Contains("SEAD:New", lua);
        Assert.Contains("RelocateGroundRandomInRadius", lua);
        Assert.Contains("RouteToVec2", lua);
        Assert.Contains("ARMYGROUP:New", lua);
        Assert.Contains("NAVYGROUP:New", lua);
        Assert.Contains("FLIGHTGROUP:New", lua);
        Assert.Contains("AUFTRAG:NewGROUNDATTACK", lua);
        Assert.Contains("AUFTRAG:NewCAPTUREZONE", lua);
        Assert.Contains("AUFTRAG:NewNAVALENGAGEMENT", lua);
        Assert.Contains("AUFTRAG:NewINTERCEPT", lua);
        Assert.Contains("OPSZONE:New", lua);
        Assert.Contains("applySupportRetreat", lua);
        Assert.Contains("applyFriendlyGroundCover", lua);
        Assert.Contains("altitude_below", lua);
        Assert.Contains("speed_above", lua);
        Assert.Contains("fuel_below", lua);
        Assert.True(
            generated.IndexOf("briefingRoom.reactive = briefingRoom.reactive or {}", StringComparison.Ordinal) <
            generated.IndexOf("briefingRoom.reactive.intensity =", StringComparison.Ordinal));
        Assert.Contains("qra_scramble", generated);
        Assert.Contains("gci_intercept_vector", generated);
        Assert.Contains("airfield_scramble_staged", generated);
        Assert.Contains("runway_denial_crews", generated);
        Assert.Contains("convoy_dispersal", generated);
        Assert.Contains("convoy_escort_retask", generated);
        Assert.Contains("marshalling_yard_dispersal", generated);
        Assert.Contains("shoot_and_scoot_sam", generated);
        Assert.Contains("scud_tel_hunt", generated);
        Assert.Contains("ww2_train_evasion", generated);
        Assert.Contains("bomber_escort_reaction", generated);
        Assert.Contains("naval_layered_defense", generated);
        Assert.Contains("naval_intercept_screen", generated);
        Assert.Contains("submarine_prosecution_proxy", generated);
        Assert.Contains("armored_reserve_counterattack", generated);
        Assert.Contains("adaptive_ground_forces", generated);
        Assert.Contains("reactive_friendly_ai", generated);
        Assert.Contains("missionDistanceNm", generated);
        Assert.Contains("wingmanMessage", generated);
        Assert.Contains("wingmanPosture", generated);
        Assert.Contains("WINGMANQRA", generated);
        Assert.Contains("WINGMANCOVERGROUND", generated);
        Assert.Contains("WINGMANVISUALID", generated);
        Assert.Contains("WINGMANJAMMING", generated);
        Assert.Contains("markerText", generated);
        Assert.Contains("specialTargetMessage", generated);
        Assert.Contains("violationMessage", generated);
        Assert.Contains("roePenalty", generated);
        Assert.Contains("BR_REACTIVE_HOSPITAL_SHIP_ID", generated);
        Assert.Contains("BR_REACTIVE_POW_TRANSPORT_ID", generated);
        Assert.Contains("BR_REACTIVE_REFUGEE_COLUMN_ID", generated);
        Assert.Contains("BR_REACTIVE_CIVILIAN_SHIPPING_ID", generated);
        Assert.Contains("supporting_capture_force_retreat", generated);
        Assert.Contains("BR_ACK_COVER_RETREAT", generated);
        Assert.Contains("BR_USER_ACK_COVER_RETREAT", generated);
        Assert.Contains("supporting_capture_force_push", generated);
        Assert.Contains("contested_capture_zone", generated);
        Assert.Contains("ground_force_needs_cover", generated);
        Assert.Contains("emcon_breach_intercept", generated);
        Assert.Contains("vip_intercept_escape", generated);
        Assert.Contains("tanker_defense_scramble", generated);
        Assert.Contains("carrier_missile_salvo", generated);
        Assert.Contains("buddy_lase_window", generated);
        Assert.Contains("fac_a_retask", generated);
        Assert.Contains("photo_recon_pop_up_flak", generated);
        Assert.Contains("low_altitude_aaa_spool", generated);
        Assert.Contains("fast_ingress_radar_cue", generated);
        Assert.Contains("fuel_critical_tanker_reposition", generated);
        Assert.Contains("roe_hold_dual_key", generated);
        Assert.Contains("BR_ACK_ROE_HOLD", generated);
        Assert.Contains("BR_USER_ACK_ROE_HOLD", generated);
        Assert.Contains("comms_jammed_visual_signals", generated);
        Assert.Contains("sar_enemy_race", generated);
        Assert.Contains("weather_divert_recovery", generated);
        Assert.Contains("border_violation_intercept", generated);
        Assert.Contains("carrier_recovery_pressure", generated);
        Assert.Contains("weather_window_closing", generated);
        Assert.Contains("hospital_ship_roe", generated);
        Assert.Contains("pow_transport_overfly", generated);
        Assert.Contains("sam_trap_reveal", generated);
        Assert.Contains("decoy_sam_site_revealed", generated);
        Assert.Contains("refugee_column_roe", generated);
        Assert.Contains("gps_jamming_offset", generated);
        Assert.Contains("artillery_overhead_warning", generated);
        Assert.Contains("pincer_gci_cutoff", generated);
        Assert.Contains("show_of_force_surrender", generated);
        Assert.Contains("launch_site_countdown", generated);
        Assert.Contains("naval_landing_support", generated);
        Assert.True(Regex.Matches(generated, "id = ").Count >= 70);
    }

    [Fact]
    public void StoryBeatsLuaCoversTriggerFamiliesAndChains()
    {
        var lua = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "MissionFeatures",
            "StoryBeats.lua"));
        var generated = InvokeStringBuilder("BuildStoryBeatsLua", 55);

        Assert.Contains("weapon_release", lua);
        Assert.Contains("objective_proximity", lua);
        Assert.Contains("getAllPlayers", lua);
        Assert.Contains("getNearestPlayerToObjective", lua);
        Assert.Contains("fuel_below", lua);
        Assert.Contains("altitude_below", lua);
        Assert.Contains("isPlayerBelowAltitude", lua);
        Assert.Contains("wingmanSupport.react", lua);
        Assert.Contains("identify_before_release", lua);
        Assert.Contains("applyIdentifyBeforeRelease", lua);
        Assert.Contains("commonChains", lua);
        Assert.Contains("selectVariant", lua);
        Assert.Contains("resolveChain", lua);
        Assert.Contains("BR_STORY_SCORE_ADJUSTMENT", lua);
        Assert.True(
            generated.IndexOf("briefingRoom.storyBeats = briefingRoom.storyBeats or {}", StringComparison.Ordinal) <
            generated.IndexOf("briefingRoom.storyBeats.density =", StringComparison.Ordinal));
        Assert.Contains("missionDistanceNm", generated);
        Assert.Contains("wingmanMessage", generated);
        Assert.Contains("wingmanPosture", generated);
        Assert.Contains("WINGMANTAKEOFF", generated);
        Assert.Contains("WINGMANSAMLAUNCH", generated);
        Assert.Contains("WINGMANMEZ", generated);
        Assert.Contains("WINGMANESCORTTHREAT", generated);
        Assert.Contains("sar_rescue", generated);
        Assert.Contains("pow_transit", generated);
        Assert.Contains("scud_hunt", generated);
        Assert.Contains("ground_assault", generated);
        Assert.Contains("chainTemplate", generated);
        Assert.Contains("sar_alive_ambush", generated);
        Assert.Contains("sar_dead_ambush", generated);
        Assert.Contains("BR_CHAIN_VARIANT_SAR_DEAD_AMBUSH", generated);
        Assert.Contains("pow_decoy_convoy", generated);
        Assert.Contains("BR_CHAIN_VARIANT_POW_DECOY", generated);
        Assert.Contains("scud_launch_imminent", generated);
        Assert.Contains("BR_CHAIN_VARIANT_SCUD_FIRED", generated);
        Assert.Contains("ground_assault_retreat", generated);
        Assert.Contains("BR_CHAIN_VARIANT_GROUND_AMBUSH", generated);
        Assert.Contains("BR_CHAIN_SAR_BEACON", generated);
        Assert.Contains("BR_CHAIN_SAM_INNER_RING", generated);
        Assert.Contains("BR_CHAIN_SCUD_BOOST_PRIORITY", generated);
        Assert.Contains("BR_CHAIN_POW_ESCORTS_ONLY", generated);
        Assert.Contains("BR_CHAIN_GROUND_ASSAULT_SUPPRESSION_REQUIRED", generated);
        Assert.Contains("BR_STORY_VISUAL_ID_REQUIRED", generated);
        Assert.Contains("captured_pilot_chain", generated);
        Assert.Contains("diplomatic_incident_chain", generated);
        Assert.Contains("enemy_ace_chain", generated);
        Assert.Contains("cascading_sam_chain", generated);
        Assert.Contains("defection_chain", generated);
        Assert.Contains("airliner_emergency_chain", generated);
        Assert.Contains("carrier_defense_chain", generated);
        Assert.Contains("scud_hunt_chain", generated);
        Assert.Contains("pow_transit_chain", generated);
        Assert.Contains("ground_assault_chain", generated);
        Assert.Contains("jtac_contact", generated);
        Assert.Contains("BR_ACK_JTAC_READY", generated);
        Assert.Contains("BR_USER_ACK_JTAC_READY", generated);
        Assert.Contains("awacs_picture", generated);
        Assert.Contains("tanker_state", generated);
        Assert.Contains("rtb_call", generated);
        Assert.Contains("wingman_damaged", generated);
        Assert.Contains("bingo_fuel_state", generated);
        Assert.Contains("home_airfield_closed", generated);
        Assert.Contains("comms_jammed", generated);
        Assert.Contains("roe_update_hold", generated);
        Assert.Contains("BR_ACK_STORY_ROE_HOLD", generated);
        Assert.Contains("sar_launch", generated);
        Assert.Contains("supercarrier_recovery_window", generated);
        Assert.Contains("enemy_awacs_detected", generated);
        Assert.Contains("weather_divert", generated);
        Assert.Contains("tower_cleared_departure", generated);
        Assert.Contains("tanker_on_station", generated);
        Assert.Contains("ew_corridor_open", generated);
        Assert.Contains("enemy_gci_vector", generated);
        Assert.Contains("rwr_spike", generated);
        Assert.Contains("sam_relocation_update", generated);
        Assert.Contains("laser_code_match", generated);
        Assert.Contains("bridge_span_down", generated);
        Assert.Contains("escort_package_ingress", generated);
        Assert.Contains("vip_escort_public_eye", generated);
        Assert.Contains("visual_id_required", generated);
        Assert.Contains("ship_hit", generated);
        Assert.Contains("encrypted_intercept", generated);
        Assert.Contains("humint_target_moved", generated);
        Assert.Contains("tanker_offline_story", generated);
        Assert.Contains("mez_entered", generated);
        Assert.Contains("aaa_box_warning", generated);
        Assert.Contains("decoy_site_real", generated);
        Assert.Contains("awacs_spoof_warning", generated);
        Assert.Contains("weapon_malfunction_report", generated);
        Assert.Contains("radio_silence_window", generated);
        Assert.Contains("STORYCHAINCAPTUREDPILOT1", generated);
        Assert.Contains("STORYCHAINGROUNDASSAULT3", generated);
        Assert.True(Regex.Matches(generated, "id = ").Count >= 100);
    }

    [Fact]
    public void HistoricalProfilesCanRecommendAdvancedMissionFeatures()
    {
        var profile = Generator.HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "PersianGulfDesertStorm",
            Decade.Decade1990);
        var features = new List<string>();

        Generator.HistoricalProfileSelector.ApplyMissionFeatureRecommendations(profile, features);

        Assert.Contains("ReactiveScripting", features);
        Assert.Contains("StoryBeats", features);
        Assert.Contains("RandomSetbacks", features);
        Assert.Contains("scud_tel_hunt", profile!.ReactiveScripts);
        Assert.Contains("cascading_sam_network", profile.StoryBeatFamilies);
    }

    private static string InvokeStringBuilder(string methodName, int value)
    {
        var method = typeof(FeaturesMission).GetMethod(
            methodName,
            BindingFlags.NonPublic | BindingFlags.Static,
            binder: null,
            types: [typeof(int)],
            modifiers: null);
        Assert.NotNull(method);
        return Assert.IsType<string>(method.Invoke(null, [value]));
    }
}
