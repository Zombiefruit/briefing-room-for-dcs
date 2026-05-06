using System.Reflection;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Generator.UnitMaker;
using BriefingRoom4DCS.Mission;
using BriefingRoom4DCS.Template;
using YamlDotNet.Serialization;

namespace BriefingRoom4DCS.Tests;

[Collection("Database collection")]
public class ExecutionPlanPhase1Tests
{
    private readonly DatabaseFixture fixture;

    public ExecutionPlanPhase1Tests(DatabaseFixture fixture)
    {
        this.fixture = fixture;
    }

    [Theory]
    [InlineData("AircraftPatrol.yml")]
    [InlineData("AircraftOrbitingCAP.yml")]
    public void CapAircraftUseSingleEvadeFireAndAttackReaction(string templateName)
    {
        var reactionTasks = GetFirstWaypointOptionValues(templateName, 1);

        Assert.Single(reactionTasks);
        Assert.Equal(2, reactionTasks[0]);
    }

    [Fact]
    public void SeadAircraftUseOpenFireRulesOfEngagement()
    {
        var roeTasks = GetFirstWaypointOptionValues("AircraftSEAD.yml", 0);

        Assert.Single(roeTasks);
        Assert.Equal(2, roeTasks[0]);
    }

    [Fact]
    public void TaskableSeadIngressUsesOpenFireRulesOfEngagement()
    {
        var taskableSeadLua = File.ReadAllText(
            Path.Combine(BriefingRoom.GetBriefingRoomRootPath(), "Include", "Lua", "MissionFeatures", "FriendlyTaskableSEAD.lua"));

        Assert.Contains("name = 0", taskableSeadLua);
        Assert.Contains("value = 2", taskableSeadLua);
    }

    [Fact]
    public void CountryWithoutExactLiveryUsesCoalitionLiveryOptions()
    {
        var template = new MissionTemplate(fixture.Db, Path.Combine(BriefingRoom.GetBriefingRoomRootPath(), "Default.brt"));
        var templateRecord = new MissionTemplateRecord(fixture.Db, template);
        var mission = new DCSMission(fixture.Db, "en", templateRecord)
        {
            CoalitionsCountries =
            [
                [Country.Israel, Country.USA],
                [Country.Syria],
                []
            ],
        };
        mission.SetValue("TheaterID", "Syria");
        mission.SetValue("DateMonth", "6");

        var unit = new DBEntryJSONUnit
        {
            Liveries = new Dictionary<Country, List<Tuple<string, string>>>
            {
                [Country.USA] = [Tuple.Create("us-blue", "USAF standard")]
            },
        };
        var extraSettings = new Dictionary<string, object>();

        InvokeGetLivery(ref mission, unit, Country.Israel, Coalition.Blue, ref extraSettings);

        Assert.Equal("us-blue", extraSettings["Livery"]);
    }

    private static List<int> GetFirstWaypointOptionValues(string templateName, int optionName)
    {
        var path = Path.Combine(BriefingRoom.GetBriefingRoomRootPath(), "Include", "Yaml", "Group", templateName);
        var deserializer = new DeserializerBuilder().Build();
        var group = deserializer.Deserialize<Dictionary<object, object>>(File.ReadAllText(path));
        var waypoints = (List<object>)group["waypoints"];
        var firstWaypoint = (Dictionary<object, object>)waypoints[0];
        var tasks = (List<object>)firstWaypoint["tasks"];

        return tasks
            .Cast<Dictionary<object, object>>()
            .Where(task => task["id"].ToString() == "Option")
            .Select(task => (Dictionary<object, object>)task["parameters"])
            .Where(parameters => Convert.ToInt32(parameters["name"]) == optionName)
            .Select(parameters => Convert.ToInt32(parameters["value"]))
            .ToList();
    }

    private static void InvokeGetLivery(
        ref DCSMission mission,
        DBEntryJSONUnit unit,
        Country country,
        Coalition coalition,
        ref Dictionary<string, object> extraSettings)
    {
        var method = typeof(UnitGenerator).GetMethod("GetLivery", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);

        object[] args = [mission, unit, country, coalition, extraSettings];
        method.Invoke(null, args);

        mission = (DCSMission)args[0];
        extraSettings = (Dictionary<string, object>)args[4];
    }
}
