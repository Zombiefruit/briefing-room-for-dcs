namespace BriefingRoom4DCS.Tests;

public class ExecutionPlanTargetImageryTests
{
    [Fact]
    public void BriefingUsesGeneratedTargetSiteImageInsteadOfInlineSvgPlaceholder()
    {
        var briefingSource = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "src",
            "BriefingRoom",
            "Mission",
            "DCSMissionBriefing.cs"));
        var imagerySource = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "src",
            "BriefingRoom",
            "Generator",
            "Imagery.cs"));
        var missionTemplate = File.ReadAllText(Path.Combine(
            BriefingRoom.GetBriefingRoomRootPath(),
            "Include",
            "Lua",
            "Mission.lua"));

        Assert.Contains("BRIEFINGTARGETIMAGERYHTML", briefingSource);
        Assert.DoesNotContain("GenerateTargetSiteImageryHTML", briefingSource);
        Assert.Contains("BuildTargetSiteMapHtml", imagerySource);
        Assert.Contains("L.esri.basemapLayer(\"Imagery\")", imagerySource);
        Assert.Contains("BuildTargetSiteFallbackHtml", imagerySource);
        Assert.Contains("ResKey_TargetSiteImage_", imagerySource);
        Assert.Contains("BriefingPictureFileNamesBlue", imagerySource);
        Assert.Contains("$BRIEFINGPICTUREFILENAMESBLUE$", missionTemplate);
    }
}
