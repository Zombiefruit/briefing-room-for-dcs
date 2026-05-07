using System.Collections.Generic;
using System.Linq;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Generator
{
    internal static class HistoricalProfileSelector
    {
        internal static DBEntryHistoricalProfile GetMatchingProfile(IDatabase database, string situation, Decade decade)
        {
            if (string.IsNullOrEmpty(situation) || situation == "None")
                return null;

            return database.GetAllEntries<DBEntryHistoricalProfile>()
                .FirstOrDefault(profile => profile.Situation == situation && profile.Decade == decade);
        }

        internal static List<string> GetObjectivePresetPool(IDatabase database, string situation, Decade decade, IEnumerable<string> candidates)
        {
            var candidateList = candidates.Distinct().ToList();
            var profile = GetMatchingProfile(database, situation, decade);
            if (profile == null)
                return candidateList;

            var weighted = new List<string>();
            AddWeighted(weighted, profile.PrimaryObjectives, candidateList, 4);
            AddWeighted(weighted, profile.SecondaryObjectives, candidateList, 2);

            if (weighted.Count == 0)
                return candidateList;

            weighted.AddRange(candidateList.Except(weighted.Distinct()));
            return weighted;
        }

        internal static void ApplyRecommendations(IDatabase database, DBEntryHistoricalProfile profile, MissionTemplateSubTask task)
        {
            if (profile == null || task == null || profile.TargetBehaviors.Length == 0)
                return;

            var targetDB = database.GetEntry<DBEntryObjectiveTarget>(task.Target);
            if (targetDB == null)
                return;

            var behaviorOptions = profile.TargetBehaviors
                .Select(database.GetEntry<DBEntryObjectiveTargetBehavior>)
                .Where(behavior => behavior != null
                    && behavior.ValidUnitCategories.Contains(targetDB.UnitCategory)
                    && !behavior.InvalidTasks.Contains(task.Task))
                .Select(behavior => behavior.ID)
                .ToList();

            if (behaviorOptions.Count > 0)
                task.TargetBehavior = Toolbox.RandomFrom(behaviorOptions);
        }

        internal static void ApplyMissionFeatureRecommendations(DBEntryHistoricalProfile profile, List<string> missionFeatures)
        {
            if (profile == null || missionFeatures == null || profile.MissionFeatures.Length == 0)
                return;

            foreach (var feature in profile.MissionFeatures)
                if (!missionFeatures.Contains(feature))
                    missionFeatures.Add(feature);
        }

        private static void AddWeighted(List<string> weighted, IEnumerable<string> objectives, List<string> candidates, int weight)
        {
            foreach (var objective in objectives.Where(candidates.Contains))
                for (var i = 0; i < weight; i++)
                    weighted.Add(objective);
        }
    }
}
