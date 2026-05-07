using BriefingRoom4DCS.Generator;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Tests;

[Collection("Database collection")]
public class ExecutionPlanPhase5Tests
{
    private readonly DatabaseFixture fixture;

    public ExecutionPlanPhase5Tests(DatabaseFixture fixture)
    {
        this.fixture = fixture;
    }

    [Fact]
    public void HistoricalProfileMatchesSituationAndDecade()
    {
        var profile = HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "PersianGulfDesertStorm",
            Decade.Decade1990);

        Assert.NotNull(profile);
        Assert.Contains("DEAD", profile.PrimaryObjectives);
        Assert.Contains("RelocateToNewPositionOnRoads", profile.TargetBehaviors);
    }

    [Fact]
    public void HistoricalProfileWeightsRecommendedCampaignObjectivePool()
    {
        var pool = HistoricalProfileSelector.GetObjectivePresetPool(
            fixture.Db,
            "PersianGulfDesertStorm",
            Decade.Decade1990,
            ["DEAD", "CombatAirPatrol", "Interdiction"]);

        Assert.Equal(4, pool.Count(x => x == "DEAD"));
        Assert.Equal(2, pool.Count(x => x == "CombatAirPatrol"));
        Assert.Single(pool, x => x == "Interdiction");
    }

    [Fact]
    public void HistoricalProfilePreservesUserRestrictedObjectivePoolWhenNoRecommendationsOverlap()
    {
        var pool = HistoricalProfileSelector.GetObjectivePresetPool(
            fixture.Db,
            "PersianGulfDesertStorm",
            Decade.Decade1990,
            ["Interdiction"]);

        Assert.Equal(["Interdiction"], pool);
    }

    [Fact]
    public void HistoricalProfileCanApplyTargetBehaviorRecommendations()
    {
        var profile = HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "PersianGulfDesertStorm",
            Decade.Decade1990);
        var task = new MissionTemplateSubTask(fixture.Db, "Interdiction", Amount.Average)
        {
            TargetBehavior = "Idle"
        };

        HistoricalProfileSelector.ApplyRecommendations(fixture.Db, profile, task);

        Assert.Contains(task.TargetBehavior, profile!.TargetBehaviors);
    }

    [Fact]
    public void HistoricalProfilesCoverMultipleMiddleEastContexts()
    {
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "SinaiMapSixDayWar3",
            Decade.Decade1960));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "SyriaIsraielLebanonWar",
            Decade.Decade1980));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "SyriaIraq2003",
            Decade.Decade2000));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "SinaiMapWarOverSinai",
            Decade.Decade1970));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "NormandyDDayP1",
            Decade.Decade1940));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "GermanyCWMainBorder",
            Decade.Decade1980));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "PersianGulfSecuringtheStraitStart",
            Decade.Decade1980));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "SyriaCivilWarPreSpillover",
            Decade.Decade2010));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "CaucasusRussoGeorgianWar2008",
            Decade.Decade2000));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "MarianaIslandsWWIIHoppingOne",
            Decade.Decade1940));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "NevadaConflict",
            Decade.Decade2000));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "IraqNorthSouthSplit",
            Decade.Decade2000));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "AfghanistanHostileMountains",
            Decade.Decade1980));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "AfghanistanMinimalControl",
            Decade.Decade2020));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "KolaRussianInvasion",
            Decade.Decade1980));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "KolaWinterWar",
            Decade.Decade1940));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "CaucasusBeslanRebellion",
            Decade.Decade2010));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "GermanyCWBerlinOnly",
            Decade.Decade1980));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "PersianGulfCivilWarInIran",
            Decade.Decade1980));
        Assert.NotNull(HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "FalklandsChileVsArgy",
            Decade.Decade1980));
    }

    [Fact]
    public void NewHistoricalProfilesRecommendPlayerStateAndLogisticsHooks()
    {
        var afghanSoviet = HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "AfghanistanHostileMountains",
            Decade.Decade1980);
        var berlin = HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "GermanyCWBerlinOnly",
            Decade.Decade1980);
        var falklands = HistoricalProfileSelector.GetMatchingProfile(
            fixture.Db,
            "FalklandsChileVsArgy",
            Decade.Decade1980);

        Assert.Contains("low_altitude_aaa_spool", afghanSoviet!.ReactiveScripts);
        Assert.Contains("sar_enemy_race", afghanSoviet.ReactiveScripts);
        Assert.Contains("roe_hold_dual_key", berlin!.ReactiveScripts);
        Assert.Contains("diplomatic_incident", berlin.StoryBeatFamilies);
        Assert.Contains("fuel_critical_tanker_reposition", falklands!.ReactiveScripts);
        Assert.Contains("weather_divert", falklands.StoryBeatFamilies);
    }

    [Fact]
    public void AllHistoricalProfilesCarryDynamicScriptingRecommendations()
    {
        var profiles = fixture.Db.GetAllEntries<DBEntryHistoricalProfile>().ToList();

        Assert.True(profiles.Count >= 37, "Phase 5 should keep broad historical-profile coverage loaded.");
        foreach (var profile in profiles)
        {
            Assert.Contains("ReactiveScripting", profile.MissionFeatures);
            Assert.Contains("StoryBeats", profile.MissionFeatures);
            Assert.Contains("RandomSetbacks", profile.MissionFeatures);
            Assert.True(profile.ReactiveScripts.Length >= 3, $"{profile.ID} should recommend multiple reactive script families.");
            Assert.True(profile.StoryBeatFamilies.Length >= 3, $"{profile.ID} should recommend multiple story beat families.");
            Assert.True(profile.UnitBehaviors.Length >= 3, $"{profile.ID} should recommend multiple unit behavior themes.");
        }
    }

    [Fact]
    public void DesktopMissionFeaturesUiGroupsPhaseFiveDynamicsControls()
    {
        var root = BriefingRoom.GetBriefingRoomRootPath();
        var missionFeatures = File.ReadAllText(Path.Combine(
            root,
            "src",
            "CommonGUI",
            "Shared",
            "Sections",
            "MissionFeatures.razor"));
        var language = File.ReadAllText(Path.Combine(root, "Database", "Language", "en.ini"));

        Assert.Contains("MissionDynamics", missionFeatures);
        Assert.Contains("MissionDynamicsDcsBriefing", missionFeatures);
        Assert.Contains("MissionDynamicsHistoricalProfileNote", missionFeatures);
        Assert.Contains("MissionDynamicsTargetImageryNote", missionFeatures);
        Assert.Contains("RandomSetbackChance", missionFeatures);
        Assert.Contains("ReactiveScriptingIntensity", missionFeatures);
        Assert.Contains("StoryBeatDensity", missionFeatures);
        Assert.Contains("ExecutionPlanBuildBadge=Phase 5 dev build", language);
        Assert.Contains("MissionDynamicsTargetImageryNote=", language);
    }
}
