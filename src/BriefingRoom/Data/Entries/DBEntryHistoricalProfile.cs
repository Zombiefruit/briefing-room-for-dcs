/*
==========================================================================
This file is part of Briefing Room for DCS World, a mission
generator for DCS World, by @akaAgar (https://github.com/akaAgar/briefing-room-for-dcs)

Briefing Room for DCS World is free software: you can redistribute it
and/or modify it under the terms of the GNU General Public License
as published by the Free Software Foundation, either version 3 of
the License, or (at your option) any later version.

Briefing Room for DCS World is distributed in the hope that it will
be useful, but WITHOUT ANY WARRANTY; without even the implied warranty
of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with Briefing Room for DCS World. If not, see https://www.gnu.org/licenses/
==========================================================================
*/

using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Data
{
    internal class DBEntryHistoricalProfile : DBEntry
    {
        internal string Situation { get; private set; }

        internal Decade Decade { get; private set; }

        internal string[] PrimaryObjectives { get; private set; }

        internal string[] SecondaryObjectives { get; private set; }

        internal string[] TargetBehaviors { get; private set; }

        internal string[] MissionFeatures { get; private set; }

        internal string[] ReactiveScripts { get; private set; }

        internal string[] StoryBeatFamilies { get; private set; }

        internal string[] UnitBehaviors { get; private set; }

        internal LanguageString Description { get; private set; }

        protected override bool OnLoad(string iniFilePath)
        {
            var ini = new INIFile(iniFilePath);

            Situation = Database.CheckID<DBEntrySituation>(ini.GetValue<string>("Profile", "Situation"));
            if (string.IsNullOrEmpty(Situation))
            {
                BriefingRoom.PrintToLog($"No valid situation for historical profile \"{ID}\"", LogMessageErrorLevel.Warning);
                return false;
            }

            Decade = ini.GetValue<Decade>("Profile", "Decade");
            PrimaryObjectives = Database.CheckIDs<DBEntryObjectivePreset>(ini.GetValueArray<string>("RecommendedObjectives", "Primary"));
            SecondaryObjectives = Database.CheckIDs<DBEntryObjectivePreset>(ini.GetValueArray<string>("RecommendedObjectives", "Secondary"));
            TargetBehaviors = Database.CheckIDs<DBEntryObjectiveTargetBehavior>(ini.GetValueArray<string>("RecommendedTargetBehaviors", "Default"));
            MissionFeatures = Database.CheckIDs<DBEntryFeatureMission>(ini.GetValueArray<string>("RecommendedMissionFeatures", "Default"));
            ReactiveScripts = ini.GetValueArray<string>("AdvancedScripting", "ReactiveScripts");
            StoryBeatFamilies = ini.GetValueArray<string>("AdvancedScripting", "StoryBeatFamilies");
            UnitBehaviors = ini.GetValueArray<string>("AdvancedScripting", "UnitBehaviors");
            Description = ini.GetLangStrings(Database.Language, "HistoricalProfile", ID, "ContextualNotes", "Description");

            if (PrimaryObjectives.Length == 0 && SecondaryObjectives.Length == 0)
            {
                BriefingRoom.PrintToLog($"No valid objective recommendations for historical profile \"{ID}\"", LogMessageErrorLevel.Warning);
                return false;
            }

            return true;
        }
    }
}

