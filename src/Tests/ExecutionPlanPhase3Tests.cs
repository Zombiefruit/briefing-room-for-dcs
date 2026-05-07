using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using BriefingRoom4DCS;
using BriefingRoom4DCS.Generator.Mission;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Tests;

[Collection("Database collection")]
public class ExecutionPlanPhase3Tests
{
    private readonly DatabaseFixture fixture;

    public ExecutionPlanPhase3Tests(DatabaseFixture fixture)
    {
        this.fixture = fixture;
    }

    [Fact]
    public void RandomSetbacksLuaSupportsGeneratedEventEffects()
    {
        var lua = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "MissionFeatures",
            "RandomSetbacks.lua"));

        Assert.Contains("relocateObjective", lua);
        Assert.Contains("increaseTargetCount", lua);
        Assert.Contains("stallFriendlyPush", lua);
        Assert.Contains("refreshObjectiveWaypointCommand", lua);
        Assert.Contains("fallbackUpdate", lua);
        Assert.Contains("isPlayerNearActiveObjective", lua);
        Assert.Contains("eventMatchesActiveObjective", lua);
        Assert.Contains("taskTypeMatches", lua);
        Assert.Contains("fireRandomUnfiredEvent(true)", lua);
    }

    [Fact]
    public void RandomSetbackReinforcementsPushAircraftFromReserveQueue()
    {
        var lua = InvokeBuildRandomSetbackEventsLua();

        Assert.Contains("id = \"air_reinforcements_inbound\"", lua);
        Assert.Contains("taskTypes = { \"HoldSuperiority\", \"Escort\"", lua);
        Assert.Contains("briefingRoom.aircraftActivator.pushFromReserveQueue()", lua);
    }

    [Fact]
    public void RandomSetbackEventsWireRemainingGeneratedEffects()
    {
        var lua = InvokeBuildRandomSetbackEventsLua();

        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks = briefingRoom.mission.missionFeatures.randomSetbacks or {}", lua);
        Assert.Contains("id = \"target_relocated\"", lua);
        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event)", lua);
        Assert.Contains("id = \"sam_active\"", lua);
        Assert.Contains("activateGroupName = nil", lua);
        Assert.Contains("id = \"strike_intel_wrong\"", lua);
        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event)", lua);
        Assert.Contains("id = \"ground_push_stalled\"", lua);
        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.stallFriendlyPush()", lua);
        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.foreshadowChance", lua);
        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.antiForeshadowChance", lua);
        Assert.Contains("foreshadowMessage", lua);
        Assert.Contains("antiForeshadowMessage", lua);
        Assert.Contains("id = \"civilian_traffic_restriction\"", lua);
        Assert.Contains("id = \"weather_window_closing\"", lua);
        Assert.Contains("id = \"tanker_offline\"", lua);
        Assert.Contains("id = \"supporting_force_retreating\"", lua);
        Assert.Contains("id = \"enemy_decoys_reported\"", lua);
        Assert.Contains("id = \"command_authority_delay\"", lua);
        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin", lua);
        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax", lua);
    }

    [Fact]
    public void RandomSetbacksRuntimeCanForeshadowOrAntiForeshadowSetbacksAtMissionStart()
    {
        var lua = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "MissionFeatures",
            "RandomSetbacks.lua"));

        Assert.Contains("playForeshadowing", lua);
        Assert.Contains("getCandidateEvents", lua);
        Assert.Contains("event.foreshadowMessage", lua);
        Assert.Contains("event.antiForeshadowMessage", lua);
        Assert.Contains("RandomSetbackAntiForeshadow", File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Database",
            "Language",
            "en.ini")));
    }

    [Fact]
    public void RandomSetbackGeneratedConfigInitializesTablesBeforeIndexingThem()
    {
        var lua = InvokeBuildRandomSetbackEventsLua();

        Assert.True(
            lua.IndexOf("briefingRoom.mission = briefingRoom.mission or {}", StringComparison.Ordinal) <
            lua.IndexOf("briefingRoom.mission.missionFeatures = briefingRoom.mission.missionFeatures or {}", StringComparison.Ordinal));
        Assert.True(
            lua.IndexOf("briefingRoom.mission.missionFeatures = briefingRoom.mission.missionFeatures or {}", StringComparison.Ordinal) <
            lua.IndexOf("briefingRoom.mission.missionFeatures.randomSetbacks = briefingRoom.mission.missionFeatures.randomSetbacks or {}", StringComparison.Ordinal));
        Assert.True(
            lua.IndexOf("briefingRoom.mission.missionFeatures.randomSetbacks = briefingRoom.mission.missionFeatures.randomSetbacks or {}", StringComparison.Ordinal) <
            lua.IndexOf("briefingRoom.mission.missionFeatures.randomSetbacks.chance =", StringComparison.Ordinal));
    }

    [Fact]
    public void RandomSetbackCatalogueHasMultipleEventsForEveryObjectiveTaskType()
    {
        var lua = InvokeBuildRandomSetbackEventsLua();
        var taskTypes = Directory
            .GetFiles(Path.Combine(BriefingRoom.GetBriefingRoomRootPath(), "Database", "ObjectiveTasks"), "*.ini")
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()
            .Where(taskType => taskType != "Custom")
            .ToList();

        foreach (var taskType in taskTypes)
        {
            var count = Regex.Matches(lua, $"\"{Regex.Escape(taskType)}\"").Count;
            Assert.True(count >= 2, $"{taskType} should have at least two random setback events.");
        }
    }

    [Fact]
    public void RandomSetbackSamEventCanActivateGeneratedHiddenGroup()
    {
        var lua = InvokeBuildRandomSetbackEventsLua("SAM-1-RANDOM");

        Assert.Contains("id = \"sam_active\"", lua);
        Assert.Contains("activateGroupName = \"SAM-1-RANDOM\"", lua);
    }

    [Fact]
    public void RandomSetbackChanceIsClampedAndSavedInTemplates()
    {
        var template = new MissionTemplate(fixture.Db)
        {
            RandomSetbackChance = 150,
        };

        Assert.Equal(100, template.RandomSetbackChance);

        template.RandomSetbackChance = -1;
        Assert.Equal(0, template.RandomSetbackChance);

        template.RandomSetbackChance = 35;
        var roundTrip = new MissionTemplate(fixture.Db);
        roundTrip.LoadFromString(Encoding.ASCII.GetString(template.GetIniBytes()));

        Assert.Equal(35, roundTrip.RandomSetbackChance);
    }

    [Fact]
    public void RandomSetbackChanceIsEmittedToGeneratedLua()
    {
        var lua = InvokeBuildRandomSetbackEventsLua("SAM-1-RANDOM", 35);

        Assert.Contains("briefingRoom.mission.missionFeatures.randomSetbacks.chance = 35", lua);
    }

    private static string InvokeBuildRandomSetbackEventsLua(string? hiddenSamGroupName = null, int? randomSetbackChance = null)
    {
        Type[] parameters = (hiddenSamGroupName, randomSetbackChance) switch
        {
            (null, null) => Type.EmptyTypes,
            ({ }, null) => [typeof(string)],
            ({ }, { }) => [typeof(string), typeof(int)],
            _ => throw new ArgumentException("Chance overload requires a group-name argument.")
        };
        var method = typeof(FeaturesMission).GetMethod(
            "BuildRandomSetbackEventsLua",
            BindingFlags.NonPublic | BindingFlags.Static,
            binder: null,
            types: parameters,
            modifiers: null);
        Assert.NotNull(method);

        object[]? args = (hiddenSamGroupName, randomSetbackChance) switch
        {
            (null, null) => null,
            ({ }, null) => [hiddenSamGroupName],
            ({ }, { }) => [hiddenSamGroupName, randomSetbackChance.Value],
            _ => null
        };
        return Assert.IsType<string>(method.Invoke(null, args));
    }
}
