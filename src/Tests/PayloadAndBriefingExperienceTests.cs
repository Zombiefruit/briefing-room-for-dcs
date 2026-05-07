using System.Reflection;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Data.JSON;
using BriefingRoom4DCS.Generator.Mission;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Tests;

[Collection("Database collection")]
public class PayloadAndBriefingExperienceTests
{
    private readonly DatabaseFixture fixture;

    public PayloadAndBriefingExperienceTests(DatabaseFixture fixture)
    {
        this.fixture = fixture;
    }

    [Fact]
    public void StructureStrikeObjectivesMapToPinpointStrikePayloadTask()
    {
        var task = InvokeAssignTask(new MissionTemplateSubTaskRecord
        {
            Task = "DestroyAll",
            Target = "StructureMilitary",
            Preset = "Custom",
            Options = [],
            ProgressionDependentTasks = [],
            ProgressionOptions = [],
            ProgressionOverrideCondition = "",
        });

        Assert.Equal(DCSTask.PinpointStrike, task);
    }

    [Fact]
    public void F4StructureStrikePayloadPoolUsesGuidedBombsInsteadOfClusterBombs()
    {
        var aircraft = GetAircraft("F-4E-45MC") ?? GetAircraft("F-4E");

        Assert.NotNull(aircraft);
        var task = InvokeAssignTask(new MissionTemplateSubTaskRecord
        {
            Task = "DestroyAll",
            Target = "StructureMilitary",
            Preset = "Custom",
            Options = [],
            ProgressionDependentTasks = [],
            ProgressionOptions = [],
            ProgressionOverrideCondition = "",
        });
        var payloads = aircraft.Payloads
            .Where(x => x.tasks.Contains((int)task) && (int)x.decade <= (int)Decade.Decade1980)
            .ToList();
        var refinedPayloads = InvokeRefinePayloadOptionsForTask(payloads, task, Decade.Decade1980);

        Assert.NotEmpty(refinedPayloads);
        Assert.Contains(refinedPayloads, payload =>
        {
            var name = $"{payload.name} {payload.displayName}".ToUpperInvariant();
            return name.Contains("GBU") || name.Contains("WALLEYE") || name.Contains("AGM-65") || name.Contains("HOBOS");
        });
        Assert.All(refinedPayloads, payload =>
        {
            var name = $"{payload.name} {payload.displayName}".ToUpperInvariant();
            Assert.DoesNotContain("CBU", name);
            Assert.DoesNotContain("ROCKEYE", name);
            Assert.DoesNotContain("MK20", name);
        });
    }

    [Fact]
    public void PinpointStrikePayloadFallbackRejectsAreaEffectLoadsWhenNoGuidedPayloadExists()
    {
        var aircraft = new DBEntryAircraft
        {
            Payloads =
            [
                new Payload
                {
                    name = "Cluster",
                    displayName = "CBU-87*4",
                    decade = Decade.Decade1980,
                    tasks = [(int?)DCSTask.PinpointStrike],
                    pylons = [new Pylon { num = 1, CLSID = "{CBU-87}" }]
                },
                new Payload
                {
                    name = "Iron",
                    displayName = "Mk-84*2",
                    decade = Decade.Decade1980,
                    tasks = [(int?)DCSTask.PinpointStrike],
                    pylons = [new Pylon { num = 1, CLSID = "{MK-84}" }]
                }
            ]
        };

        var pylons = aircraft.GetPylonsObject(DCSTask.PinpointStrike, Decade.Decade1980);
        var clsids = string.Join(" ", pylons.Values.Select(x => x["CLSID"]?.ToString()));

        Assert.DoesNotContain("CBU", clsids);
        Assert.Contains("MK-84", clsids);
    }

    [Fact]
    public void DcsMissionBriefingUsesPlainTextSectionsInsteadOfWallOfText()
    {
        var template = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Html",
            "Briefing.txt"));
        var language = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Database",
            "Language",
            "en.ini"));

        Assert.Contains("== $LANG_BRIEFINGSECTIONMISSION$ ==", template);
        Assert.Contains("== $LANG_BRIEFINGSECTIONOBJECTIVES$ ==", template);
        Assert.Contains("BriefingSectionNavigation=Navigation", language);
    }

    [Fact]
    public void ProgressionChatterCallsOutDistanceTargetStabilityAndSupportMovement()
    {
        var missionInit = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "Mission",
            "Script",
            "MissionInit.lua"));
        var language = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Database",
            "Language",
            "en.ini"));

        Assert.Contains("briefingRoom.mission.progressionChatter", missionInit);
        Assert.Contains("distanceThresholdsNm = { 50, 25, 10, 5 }", missionInit);
        Assert.Contains("getNearestPlayerPositionToObjective", missionInit);
        Assert.Contains("hasRandomSetbackRisk", missionInit);
        Assert.Contains("progressionChatterUpdate", missionInit);
        Assert.Contains("MissionProgressDistanceCall=", language);
        Assert.Contains("MissionProgressTargetMayMove=", language);
        Assert.Contains("MissionProgressSupportDeparted=", language);
    }

    private DBEntryAircraft? GetAircraft(string id) =>
        fixture.Db.GetEntry<DBEntryJSONUnit>(id) as DBEntryAircraft;

    private static DCSTask InvokeAssignTask(MissionTemplateSubTaskRecord objective)
    {
        var method = typeof(PlayerFlightGroups).GetMethod("AssignTask", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);

        return (DCSTask)method.Invoke(null, [objective])!;
    }

    private static List<Payload> InvokeRefinePayloadOptionsForTask(List<Payload> payloads, DCSTask task, Decade decade)
    {
        var method = typeof(DBEntryAircraft).GetMethod("RefinePayloadOptionsForTask", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);

        return (List<Payload>)method.Invoke(null, [payloads, task, decade])!;
    }
}
