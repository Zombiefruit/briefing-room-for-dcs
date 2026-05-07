namespace BriefingRoom4DCS.Tests;

public class ExecutionPlanRadioStateTests
{
    [Fact]
    public void MissionStartRadioRemindsPlayersOfVisibleObjectivesAndSetbackPosture()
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

        Assert.Contains("playInitialObjectiveReminder", missionInit);
        Assert.Contains("$LANG_MISSIONOBJECTIVEREMINDER$", missionInit);
        Assert.Contains("objective.isSecondary", missionInit);
        Assert.Contains("objective.task", missionInit);
        Assert.Contains("randomSetbacks.playForeshadowing", missionInit);
        Assert.Contains("MissionObjectiveReminder=", language);
    }

    [Fact]
    public void RadioManagerSupportsAcknowledgementGatedChains()
    {
        var radioManager = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "Mission",
            "Script",
            "RadioManager.lua"));
        var storyBeats = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "MissionFeatures",
            "StoryBeats.lua"));
        var reactiveScripting = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "MissionFeatures",
            "ReactiveScripting.lua"));
        var language = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Database",
            "Language",
            "en.ini"));

        Assert.Contains("playChain", radioManager);
        Assert.Contains("acknowledgements", radioManager);
        Assert.Contains("step.score", radioManager);
        Assert.Contains("BR_STORY_SCORE_ADJUSTMENT", radioManager);
        Assert.Contains("missionCommands.addCommandForCoalition", radioManager);
        Assert.Contains("trigger.misc.getUserFlag", radioManager);
        Assert.Contains("$LANG_RADIOACKNOWLEDGEMENTS$", radioManager);
        Assert.Contains("beat.chain", storyBeats);
        Assert.Contains("entry.chain", reactiveScripting);
        Assert.Contains("RadioAcknowledgements=", language);
        Assert.Contains("RadioAckJtac=", language);
        Assert.Contains("RadioAckRoe=", language);
        Assert.Contains("RadioAckCoverRetreat=", language);
    }

    [Fact]
    public void RadioManagerSupportsAiWingmanMissionReactions()
    {
        var radioManager = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "Mission",
            "Script",
            "RadioManager.lua"));

        Assert.Contains("briefingRoom.wingmanSupport", radioManager);
        Assert.Contains("getPlayerGroups", radioManager);
        Assert.Contains("groupHasAiWingmen", radioManager);
        Assert.Contains("applyGroupPosture", radioManager);
        Assert.Contains("AI.Option.Air.id", radioManager);
        Assert.Contains("RADAR_USING", radioManager);
        Assert.Contains("ECM_USING", radioManager);
        Assert.Contains("briefingRoom.radioManager.play(message", radioManager);
    }
}
