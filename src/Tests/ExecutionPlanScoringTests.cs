using System.Text;
using System.Text.RegularExpressions;
using BriefingRoom4DCS;
using BriefingRoom4DCS.Generator.Mission.Objectives;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Tests;

[Collection("Database collection")]
public class ExecutionPlanScoringTests
{
    private readonly DatabaseFixture fixture;

    public ExecutionPlanScoringTests(DatabaseFixture fixture)
    {
        this.fixture = fixture;
    }

    [Fact]
    public void SecondaryObjectiveSettingIsClampedThroughTemplateRoundTrip()
    {
        var template = new MissionTemplate(fixture.Db);
        template.Objectives[0].IsSecondaryObjective = true;

        var roundTrip = new MissionTemplate(fixture.Db);
        roundTrip.LoadFromString(Encoding.ASCII.GetString(template.GetIniBytes()));

        Assert.True(roundTrip.Objectives[0].IsSecondaryObjective);
    }

    [Fact]
    public void ObjectiveSubTasksBecomeSecondaryObjectiveRecords()
    {
        var template = new MissionTemplate(fixture.Db);
        template.Objectives[0].SubTasks.Add(new MissionTemplateSubTask(fixture.Db));

        var record = new MissionTemplateObjectiveRecord(template.Objectives[0]);

        Assert.False(record.IsSecondaryObjective);
        Assert.True(record.SubTasks[0].IsSecondaryObjective);
    }

    [Fact]
    public void ObjectiveLuaIncludesSecondaryFlag()
    {
        var method = typeof(ObjectiveCreationHelpers).GetMethod(
            "BuildObjectiveLuaTable",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        Assert.NotNull(method);

        var target = fixture.Db.GetEntry<BriefingRoom4DCS.Data.DBEntryObjectiveTarget>("VehicleAny");
        var task = fixture.Db.GetEntry<BriefingRoom4DCS.Data.DBEntryObjectiveTask>("DestroyAll");
        var templateTask = new MissionTemplateSubTaskRecord(new MissionTemplateSubTask(fixture.Db) { IsSecondaryObjective = true });
        var lua = Assert.IsType<string>(method.Invoke(null, [0, "ALPHA", "GROUP", target, task, "Destroy ALPHA", templateTask]));

        Assert.Contains("isSecondary = true", lua);
    }

    [Fact]
    public void MissionInitCalculatesScoreAndStoresMissionScoreFlag()
    {
        var lua = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "Mission",
            "Script",
            "MissionInit.lua"));

        Assert.Contains("calculateScore", lua);
        Assert.Contains("BR_MISSION_SCORE", lua);
        Assert.Contains("$LANG_MISSIONSCORE$", lua);
        Assert.DoesNotContain("completeCount >= table.count(briefingRoom.mission.objectives)", lua);
        Assert.Matches(new Regex("primaryCompleteCount >= primaryCount"), lua);
    }
}
