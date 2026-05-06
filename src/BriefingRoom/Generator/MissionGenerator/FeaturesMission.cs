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

using System;
using System.Collections.Generic;
using System.Linq;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Generator.UnitMaker;
using BriefingRoom4DCS.Mission;
using BriefingRoom4DCS.Template;

namespace BriefingRoom4DCS.Generator.Mission
{
    internal class FeaturesMission : Features<DBEntryFeatureMission>
    {

        internal static void GenerateMissionFeature(IBriefingRoom briefingRoom, ref DCSMission mission, string featureID)
        {
            DBEntryFeatureMission featureDB = briefingRoom.Database.GetEntry<DBEntryFeatureMission>(featureID);
            if (featureDB == null) // Feature doesn't exist
            {
                briefingRoom.PrintTranslatableWarning("MissionFeatureNotFound", featureID);
                return;
            }
            Coalition coalition = featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.Friendly) ? mission.TemplateRecord.ContextPlayerCoalition : mission.TemplateRecord.ContextPlayerCoalition.GetEnemy();

            if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.ForEachAirbase))
            {
                ForEachAirbase(briefingRoom, ref mission, featureID, featureDB, coalition);
                return;
            }

            if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.ForEachCarrier))
            {
                ForEachCarrier(briefingRoom, ref mission, featureDB);
                return;
            }

            if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.ForEachFOB))
            {
                ForEachFob(briefingRoom, ref mission, featureID, featureDB);
                return;
            }
            Coordinates? spawnPoint = null;
            Coordinates? coordinates2 = null;
            if (FeatureHasUnitGroup(featureDB))
            {
                var unitFamily = Toolbox.RandomFrom(featureDB.UnitGroupFamilies);
                var useFrontLine = mission.FrontLine.Count > 0 && featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.UseFrontLine);
                Coordinates pointSearchCenter = useFrontLine ? mission.FrontLine[(int)Math.Floor((double)mission.FrontLine.Count / 2)] : Coordinates.Lerp(mission.AverageInitialPosition, mission.ObjectivesCenter, featureDB.UnitGroupSpawnDistance);
                var spawnDistance = new MinMaxD(0, 25);
                if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.SpawnAnywhere))
                    spawnDistance = new MinMaxD(0, 100);
                else if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.AwayFromMissionArea))
                    spawnDistance = new MinMaxD(50, 100);
                spawnPoint =
                    SpawnPointSelector.GetRandomSpawnPoint(
                        briefingRoom.Database,
                        ref mission,
                        featureDB.UnitGroupValidSpawnPoints, pointSearchCenter,
                        spawnDistance,
                        coalition: (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.IgnoreBorders) || featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.Neutral)) ? null : coalition,
                        nearFrontLineFamily: useFrontLine ? unitFamily : null
                        );
                if (!spawnPoint.HasValue) // No spawn point found
                {
                    throw new BriefingRoomException(briefingRoom.Database, mission.LangKey, "NoSpawnPointForMissionFeature", featureID);
                }


                var goPoint = spawnPoint.Value;

                if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.MoveTowardObjectives))
                    goPoint = mission.ObjectivesCenter;
                else if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.MoveAnyWhere))
                    goPoint = goPoint.CreateNearRandom(50 * Toolbox.NM_TO_METERS, 100 * Toolbox.NM_TO_METERS);
                else if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.MoveTowardPlayerBase))
                    goPoint = mission.AverageInitialPosition;

                coordinates2 = goPoint + Coordinates.CreateRandom(5, 20) * Toolbox.NM_TO_METERS;

                if (featureDB.UnitGroupFlags.HasFlag(FeatureUnitGroupFlags.DestinationSpawnPoint))
                    coordinates2 = SpawnPointSelector.GetNearestSpawnPoint(mission, featureDB.UnitGroupValidSpawnPoints, goPoint);
            }
            Dictionary<string, object> extraSettings = new();
            GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, spawnPoint, coordinates2, ref extraSettings, missionLevelFeature: true);

            if (featureID == "RandomSetbacks")
                mission.AppendValue("ScriptMissionFeatures", BuildRandomSetbackEventsLua(TryCreateRandomSetbackSamGroup(briefingRoom, ref mission), mission.TemplateRecord.RandomSetbackChance));

            AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);
        }

        private static string BuildRandomSetbackEventsLua() => BuildRandomSetbackEventsLua("", 100);

        private static string BuildRandomSetbackEventsLua(string hiddenSamGroupName) => BuildRandomSetbackEventsLua(hiddenSamGroupName, 100);

        private static string BuildRandomSetbackEventsLua(string hiddenSamGroupName, int randomSetbackChance)
        {
            var hiddenSamGroupLua = string.IsNullOrEmpty(hiddenSamGroupName) ? "nil" : $@"""{hiddenSamGroupName}""";
            return @"
briefingRoom.mission.missionFeatures.randomSetbacks.chance = " + randomSetbackChance + @"
briefingRoom.mission.missionFeatures.randomSetbacks.events = {
  {
    id = ""target_relocated"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"", ""FlyNearEnemy"" },
    chance = 30,
    radioMessage = ""$LANG_RANDOMSETBACKTARGETRELOCATED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event)
    end,
  },
  {
    id = ""strike_target_reinforced"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"", ""SupportAttack"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKTARGETREINFORCED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event, 1, 3)
    end,
  },
  {
    id = ""sam_active"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"", ""FlyNearEnemy"", ""SupportAttack"", ""DefendAttack"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKSAMACTIVE$"",
    radioSound = ""RadioHQNewObjective"",
    activateGroupName = " + hiddenSamGroupLua + @",
  },
  {
    id = ""strike_intel_wrong"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKINTELWRONG$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event)
    end,
  },
  {
    id = ""strike_targets_dispersed"",
    taskTypes = { ""DestroyAll"", ""DestroyAllExceptAirDefense"", ""DestroyTrackingRadars"", ""Disable"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKTARGETSDISPERSED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 3000, 10000)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event, 1, 2)
    end,
  },
  {
    id = ""air_reinforcements_inbound"",
    taskTypes = { ""HoldSuperiority"", ""Escort"", ""FlyNearAlly"", ""FlyNearEnemy"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKREINFORCEMENTS$"",
    radioSound = ""RadioHQCAPSupport"",
    callback = function(event)
      if briefingRoom.aircraftActivator ~= nil then
        briefingRoom.aircraftActivator.pushFromReserveQueue()
      end
    end,
  },
  {
    id = ""air_picture_changed"",
    taskTypes = { ""HoldSuperiority"", ""Escort"", ""FlyNearAlly"", ""FlyNearEnemy"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKAIRPICTURECHANGED$"",
    radioSound = ""RadioHQCAPSupport"",
    flagName = ""BR_RANDOMSETBACK_AIR_PICTURE_CHANGED"",
  },
  {
    id = ""air_friendlies_delayed"",
    taskTypes = { ""HoldSuperiority"", ""Escort"", ""FlyNearAlly"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKFRIENDLIESDELAYED$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_FRIENDLIES_DELAYED"",
  },
  {
    id = ""escort_principal_delayed"",
    taskTypes = { ""Escort"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKESCORTDELAYED$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_ESCORT_DELAYED"",
  },
  {
    id = ""transport_lz_compromised"",
    taskTypes = { ""TransportCargo"", ""TransportDynamicCargo"", ""TransportTroops"", ""ExtractTroops"", ""LandNearAlly"", ""LandNearEnemy"", ""CaptureLocation"" },
    chance = 30,
    radioMessage = ""$LANG_RANDOMSETBACKLZCOMPROMISED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 1500, 7000)
    end,
  },
  {
    id = ""transport_ground_fire"",
    taskTypes = { ""TransportCargo"", ""TransportDynamicCargo"", ""TransportTroops"", ""ExtractTroops"", ""LandNearAlly"", ""LandNearEnemy"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKGROUNDFIRE$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_GROUND_FIRE"",
  },
  {
    id = ""transport_delay"",
    taskTypes = { ""TransportCargo"", ""TransportDynamicCargo"", ""TransportTroops"", ""ExtractTroops"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKTRANSPORTDELAY$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_TRANSPORT_DELAY"",
  },
  {
    id = ""ground_counterattack"",
    taskTypes = { ""DefendAttack"", ""SupportAttack"", ""Hold"", ""CaptureLocation"" },
    chance = 30,
    radioMessage = ""$LANG_RANDOMSETBACKCOUNTERATTACK$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event, 1, 4)
    end,
  },
  {
    id = ""ground_push_stalled"",
    taskTypes = { ""DefendAttack"", ""SupportAttack"", ""Hold"", ""CaptureLocation"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKFRIENDLYPUSHSTALLED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.stallFriendlyPush()
    end,
  },
  {
    id = ""ground_axis_changed"",
    taskTypes = { ""DefendAttack"", ""SupportAttack"", ""Hold"", ""CaptureLocation"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKGROUNDAXISCHANGED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 2000, 8000)
    end,
  },
  {
    id = ""recon_emissions_intermittent"",
    taskTypes = { ""FlyNearEnemy"", ""FlyNearAlly"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKEMISSIONSINTERMITTENT$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_EMISSIONS_INTERMITTENT"",
  },
  {
    id = ""recon_target_moved"",
    taskTypes = { ""FlyNearEnemy"", ""FlyNearAlly"" },
    chance = 25,
    radioMessage = ""$LANG_RANDOMSETBACKRECONTARGETMOVED$"",
    radioSound = ""RadioHQNewObjective"",
    callback = function(event)
      briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, 3000, 12000)
    end,
  },
  {
    id = ""recon_patrol_alerted"",
    taskTypes = { ""FlyNearEnemy"", ""FlyNearAlly"" },
    chance = 20,
    radioMessage = ""$LANG_RANDOMSETBACKPATROLALERTED$"",
    radioSound = ""RadioHQNewObjective"",
    flagName = ""BR_RANDOMSETBACK_PATROL_ALERTED"",
  },
}
";
        }

        private static string TryCreateRandomSetbackSamGroup(IBriefingRoom briefingRoom, ref DCSMission mission)
        {
            var families = new List<UnitFamily>
            {
                UnitFamily.VehicleSAMShortIR,
                UnitFamily.VehicleSAMShort,
                UnitFamily.VehicleAAA,
                UnitFamily.InfantryMANPADS
            };
            var validSpawnPoints = new[] { SpawnPointType.LandSmall, SpawnPointType.LandMedium, SpawnPointType.LandLarge };
            var spawnPoint = SpawnPointSelector.GetRandomSpawnPoint(
                briefingRoom.Database,
                ref mission,
                validSpawnPoints,
                mission.ObjectivesCenter,
                new MinMaxD(5, 25),
                mission.AverageInitialPosition,
                new MinMaxD(5, 99999),
                GeneratorTools.GetSpawnPointCoalition(mission.TemplateRecord, Side.Enemy),
                UnitFamily.VehicleSAMShort);

            if (!spawnPoint.HasValue)
            {
                briefingRoom.PrintTranslatableWarning("NoSpawnPointForMissionFeature", "RandomSetbacks");
                return "";
            }

            var extraSettings = new Dictionary<string, object>();
            var (units, unitDBs) = UnitGenerator.GetUnits(
                briefingRoom,
                ref mission,
                families,
                1,
                Side.Enemy,
                GroupFlags.AlwaysHidden,
                ref extraSettings,
                true);

            if (units.Count == 0 || unitDBs.Count == 0)
            {
                SpawnPointSelector.RecoverSpawnPoint(ref mission, spawnPoint.Value);
                return "";
            }

            var groupInfo = UnitGenerator.AddUnitGroup(
                briefingRoom,
                ref mission,
                units,
                Side.Enemy,
                unitDBs.First().Families.First(),
                "Vehicle",
                "Vehicle",
                spawnPoint.Value,
                GroupFlags.AlwaysHidden,
                extraSettings);

            if (!groupInfo.HasValue)
            {
                SpawnPointSelector.RecoverSpawnPoint(ref mission, spawnPoint.Value);
                return "";
            }

            groupInfo.Value.DCSGroup.LateActivation = true;
            groupInfo.Value.DCSGroup.HiddenOnMFD = true;
            groupInfo.Value.DCSGroup.HiddenOnPlanner = true;

            return groupInfo.Value.Name;
        }

        private static void ForEachAirbase(IBriefingRoom briefingRoom, ref DCSMission mission, string featureID, DBEntryFeatureMission featureDB, Coalition coalition)
        {
            var activeAirbases = mission.PopulatedAirbaseIds[coalition];
            var theaterId = mission.TheaterID.ToLower();
            var airbases = briefingRoom.Database.GetAllEntries<DBEntryAirbase>().Where(x => x.Theater == theaterId && activeAirbases.Contains(x.DCSID)).ToList();
            foreach (DBEntryAirbase airbase in airbases)
            {

                Coordinates? spawnPoint = SpawnPointSelector.GetNearestSpawnPoint(mission, featureDB.UnitGroupValidSpawnPoints, airbase.Coordinates);
                if (!spawnPoint.HasValue) // No spawn point found
                {
                    throw new BriefingRoomException(briefingRoom.Database, mission.LangKey, "NoSpawnPointForMissionFeature", featureID);
                }

                Dictionary<string, object> extraSettings = new() { { "TACAN_NAME", airbase.UIDisplayName.Get(mission.LangKey) } };
                GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, spawnPoint.Value, spawnPoint.Value, ref extraSettings);

                AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);
                if (featureID == "TacanAirbases")
                    AppendTacanToBriefing(ref mission, airbase.UIDisplayName.Get(mission.LangKey), extraSettings);

            }
        }

        private static void ForEachCarrier(IBriefingRoom briefingRoom, ref DCSMission mission, DBEntryFeatureMission featureDB)
        {
            var carriers = mission.CarrierDictionary
                .Where(x => !x.Value.GroupInfo.UnitDB.Families.Contains(UnitFamily.FOB))
                .Select(x => x.Value)
                .ToList();
            foreach (var carrier in carriers)
            {

                var coordinates = carrier.GroupInfo.Coordinates + Coordinates.CreateRandom(30, 100);
                Dictionary<string, object> extraSettings = new() { { "CarrierGroupId", carrier.GroupInfo.GroupID } };
                GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, coordinates, coordinates, ref extraSettings);

                AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);

            }
        }

        private static void ForEachFob(IBriefingRoom briefingRoom, ref DCSMission mission, string featureID, DBEntryFeatureMission featureDB)
        {
            var fobs = mission.CarrierDictionary
                .Where(x => x.Value.GroupInfo.UnitDB.Families.Contains(UnitFamily.FOB))
                .Select(x => x.Value)
                .ToList();
            foreach (var fob in fobs)
            {

                var coordinates = fob.GroupInfo.Coordinates + Coordinates.CreateRandom(150, 400);
                Dictionary<string, object> extraSettings = new() { { "TACAN_NAME", fob.GroupInfo.Name.Replace("FOB ", "") } };
                GroupInfo? groupInfo = AddMissionFeature(briefingRoom, featureDB, ref mission, coordinates, coordinates, ref extraSettings);

                AddBriefingRemarkFromFeature(featureDB, ref mission, false, groupInfo, extraSettings);
                if (featureID == "TacanFOBs")
                    AppendTacanToBriefing(ref mission, fob.GroupInfo.Name, extraSettings);
            }
        }

        private static void AppendTacanToBriefing(ref DCSMission mission, string name, Dictionary<string, object> extraSettings)
        {
            var airbaseBriefingItems = mission.Briefing.GetItems(DCSMissionBriefingItemType.Airbase);
            var airbaseIdx = airbaseBriefingItems.FindIndex(x => x.StartsWith(name));
            if (airbaseIdx == -1)
                return;
            var airbaseStr = airbaseBriefingItems[airbaseIdx];
            airbaseStr += $"{(!airbaseStr.EndsWith("\t") ? "/" : "")}{extraSettings.GetValueOrDefault("TACANChannel", "")}X";
            mission.Briefing.UpdateItem(DCSMissionBriefingItemType.Airbase, airbaseIdx, airbaseStr);
        }
    }

}
