using System.Reflection;
using BriefingRoom4DCS.Generator.Mission;

namespace BriefingRoom4DCS.Tests;

public class GeneratedLuaSafetyTests
{
    [Theory]
    [InlineData("BuildRandomSetbackEventsLua", new[] {
        "briefingRoom.mission",
        "briefingRoom.mission.missionFeatures",
        "briefingRoom.mission.missionFeatures.randomSetbacks",
    }, "briefingRoom.mission.missionFeatures.randomSetbacks.chance =")]
    [InlineData("BuildReactiveScriptingLua", new[] {
        "briefingRoom.reactive",
        "briefingRoom.reactive.scripts",
    }, "briefingRoom.reactive.intensity =")]
    [InlineData("BuildStoryBeatsLua", new[] {
        "briefingRoom.storyBeats",
        "briefingRoom.storyBeats.beats",
    }, "briefingRoom.storyBeats.density =")]
    public void GeneratedLuaConfigInitializesNestedTablesBeforeAssignments(
        string methodName,
        string[] requiredInitializers,
        string firstAssignment)
    {
        var lua = InvokeGeneratedLua(methodName);
        var firstAssignmentIndex = lua.IndexOf(firstAssignment, StringComparison.Ordinal);

        Assert.True(firstAssignmentIndex >= 0, $"Missing expected generated assignment: {firstAssignment}");

        foreach (var initializer in requiredInitializers)
        {
            var initializerStatement = $"{initializer} = {initializer} or {{}}";
            var initializerIndex = lua.IndexOf(initializerStatement, StringComparison.Ordinal);
            Assert.True(initializerIndex >= 0, $"Missing Lua table initializer: {initializerStatement}");
            Assert.True(
                initializerIndex < firstAssignmentIndex,
                $"{initializerStatement} must appear before {firstAssignment}");
        }
    }

    private static string InvokeGeneratedLua(string methodName)
    {
        var method = methodName == "BuildRandomSetbackEventsLua"
            ? typeof(FeaturesMission).GetMethod(
                methodName,
                BindingFlags.NonPublic | BindingFlags.Static,
                binder: null,
                types: Type.EmptyTypes,
                modifiers: null)
            : typeof(FeaturesMission).GetMethod(
                methodName,
                BindingFlags.NonPublic | BindingFlags.Static,
                binder: null,
                types: [typeof(int)],
                modifiers: null);

        Assert.NotNull(method);
        var args = methodName == "BuildRandomSetbackEventsLua" ? null : new object[] { 50 };
        return Assert.IsType<string>(method.Invoke(null, args));
    }
}
