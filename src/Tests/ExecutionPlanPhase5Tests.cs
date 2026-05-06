using BriefingRoom4DCS.Generator;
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
    }
}
