briefingRoom.reactive = briefingRoom.reactive or {}
briefingRoom.reactive.scripts = briefingRoom.reactive.scripts or {}
briefingRoom.reactive.intensity = briefingRoom.reactive.intensity or 50
briefingRoom.reactive.fired = briefingRoom.reactive.fired or {}
briefingRoom.reactive.moose = briefingRoom.reactive.moose or {}
briefingRoom.reactive.moose.suppression = briefingRoom.reactive.moose.suppression or {}
briefingRoom.reactive.moose.sead = briefingRoom.reactive.moose.sead or {}
briefingRoom.reactive.moose.opsGroups = briefingRoom.reactive.moose.opsGroups or {}
briefingRoom.reactive.moose.zones = briefingRoom.reactive.moose.zones or {}
briefingRoom.reactive.specialTargets = briefingRoom.reactive.specialTargets or {}
briefingRoom.reactive.specialTargets.byGroupName = briefingRoom.reactive.specialTargets.byGroupName or {}
briefingRoom.reactive.specialTargets.byUnitName = briefingRoom.reactive.specialTargets.byUnitName or {}
briefingRoom.reactive.specialTargets.penalizedById = briefingRoom.reactive.specialTargets.penalizedById or {}
briefingRoom.reactive.specialTargets.markerIndex = briefingRoom.reactive.specialTargets.markerIndex or 91000
briefingRoom.reactive.started = false

function briefingRoom.reactive.debug(message)
  briefingRoom.debugPrint("Reactive scripting: " .. tostring(message))
end

function briefingRoom.reactive.roll(entry)
  local chance = math.floor(((entry.chance or 100) * briefingRoom.reactive.intensity) / 100)
  return math.random(1, 100) <= chance
end

function briefingRoom.reactive.schedule(callback, args, delay)
  if SCHEDULER ~= nil then
    SCHEDULER:New(nil, function() callback(args, timer.getTime()) end, {}, delay)
    return
  end

  timer.scheduleFunction(callback, args, timer.getTime() + delay)
end

function briefingRoom.reactive.getActiveObjective()
  for index, objective in pairs(briefingRoom.mission.objectives) do
    if objective ~= nil and not objective.complete and objective.waypoint ~= nil and objective.startMinutes > -1 then
      return index, objective
    end
  end

  return nil, nil
end

function briefingRoom.reactive.getPlayerUnits()
  local players = {}

  if dcsExtensions ~= nil and dcsExtensions.getAllPlayers ~= nil then
    players = dcsExtensions.getAllPlayers()
  elseif dcsExtensions ~= nil and dcsExtensions.getPlayerUnit ~= nil then
    local player = dcsExtensions.getPlayerUnit()
    if player ~= nil then table.insert(players, player) end
  end

  return players
end

function briefingRoom.reactive.getNearestPlayerToObjective(objective)
  local nearestPlayer = nil
  local nearestDistance = nil
  local players = briefingRoom.reactive.getPlayerUnits()

  for _, player in pairs(players) do
    if player ~= nil and player.getPoint ~= nil and (player.getCoalition == nil or player:getCoalition() == briefingRoom.playerCoalition) then
      local point = player:getPoint()
      if point ~= nil then
        local distance = nil
        if objective ~= nil and objective.waypoint ~= nil then
          distance = dcsExtensions.getDistance(dcsExtensions.toVec2(point), objective.waypoint)
        else
          distance = 0
        end

        if nearestDistance == nil or distance < nearestDistance then
          nearestPlayer = player
          nearestDistance = distance
        end
      end
    end
  end

  return nearestPlayer, nearestDistance
end

function briefingRoom.reactive.getPlayerUnit()
  local _, objective = briefingRoom.reactive.getActiveObjective()
  local player = briefingRoom.reactive.getNearestPlayerToObjective(objective)
  return player
end

function briefingRoom.reactive.isPlayerNearObjective(entry)
  local _, objective = briefingRoom.reactive.getActiveObjective()
  if objective == nil or objective.waypoint == nil then return false end

  local _, distance = briefingRoom.reactive.getNearestPlayerToObjective(objective)
  if distance == nil then return false end

  return distance <= (entry.distance or 40000)
end

function briefingRoom.reactive.playerMatchesObjectiveRange(entry)
  if entry.distance == nil then return true end
  return briefingRoom.reactive.isPlayerNearObjective(entry)
end

function briefingRoom.reactive.isPlayerBelowAltitude(entry)
  local player = briefingRoom.reactive.getPlayerUnit()
  if player == nil or player.getPoint == nil then return false end

  local point = player:getPoint()
  return point ~= nil and point.y <= (entry.altitude or 1000) and briefingRoom.reactive.playerMatchesObjectiveRange(entry)
end

function briefingRoom.reactive.isPlayerAboveSpeed(entry)
  local player = briefingRoom.reactive.getPlayerUnit()
  if player == nil or player.getVelocity == nil then return false end

  local velocity = player:getVelocity()
  if velocity == nil then return false end

  local speed = math.sqrt((velocity.x or 0) * (velocity.x or 0) + (velocity.y or 0) * (velocity.y or 0) + (velocity.z or 0) * (velocity.z or 0))
  return speed >= (entry.speed or 250) and briefingRoom.reactive.playerMatchesObjectiveRange(entry)
end

function briefingRoom.reactive.isPlayerBelowFuel(entry)
  local player = briefingRoom.reactive.getPlayerUnit()
  if player == nil or player.getFuel == nil then return false end

  return player:getFuel() <= (entry.fuel or 0.2)
end

function briefingRoom.reactive.play(entry)
  if entry.chain ~= nil then
    briefingRoom.radioManager.playChain("reactive_" .. tostring(entry.id), entry.chain, entry.radioDelay or 0)
  elseif entry.message ~= nil then
    briefingRoom.radioManager.play(entry.message, entry.radioSound or "RadioHQNewObjective", entry.radioDelay or 0)
  end
end

function briefingRoom.reactive.activateGroup(groupName)
  if groupName == nil then return false end

  if SPAWN ~= nil then
    local spawn = SPAWN:New(groupName)
    if spawn ~= nil then
      spawn:Spawn()
      briefingRoom.reactive.debug("Spawned " .. groupName .. " with MOOSE SPAWN")
      return true
    end
  end

  local group = Group.getByName(groupName)
  if group ~= nil then
    group:activate()
    briefingRoom.reactive.debug("Activated " .. groupName)
    return true
  end

  return false
end

function briefingRoom.reactive.setFlag(flagName, value)
  if flagName ~= nil then
    trigger.action.setUserFlag(flagName, value or true)
  end
end

function briefingRoom.reactive.addScoreAdjustment(delta, flagName)
  if briefingRoom.mission == nil then return end
  briefingRoom.mission.state = briefingRoom.mission.state or {}
  local current = briefingRoom.mission.state.storyScoreAdjustment or 0
  briefingRoom.mission.state.storyScoreAdjustment = current + (delta or 0)
  trigger.action.setUserFlag("BR_STORY_SCORE_ADJUSTMENT", briefingRoom.mission.state.storyScoreAdjustment)
  if flagName ~= nil then trigger.action.setUserFlag(flagName, true) end
end

function briefingRoom.reactive.pushReserveAir()
  if briefingRoom.aircraftActivator ~= nil then
    briefingRoom.aircraftActivator.pushFromReserveQueue()
  end
end

function briefingRoom.reactive.addGroup(groups, group)
  if group == nil or group.getName == nil then return end
  groups[group:getName()] = group
end

function briefingRoom.reactive.getObjectiveGroups(objective)
  local groups = {}
  if objective == nil then return groups end

  if objective.groupName ~= nil then
    briefingRoom.reactive.addGroup(groups, Group.getByName(objective.groupName))
  end

  if objective.unitNames ~= nil then
    for _, unitName in pairs(objective.unitNames) do
      local unit = dcsExtensions.getUnitOrStatic(unitName)
      if unit ~= nil and unit.getGroup ~= nil then
        briefingRoom.reactive.addGroup(groups, unit:getGroup())
      end
    end
  end

  return groups
end

function briefingRoom.reactive.registerSpecialTargetName(tableRef, name, entry, objective)
  if name == nil then return end
  tableRef[name] = {
    id = entry.id,
    message = entry.violationMessage or "$LANG_REACTIVEROEPENALTY$",
    penalty = entry.roePenalty or -8,
    flag = entry.violationFlag or "BR_REACTIVE_ROE_VIOLATION",
    objectiveName = objective ~= nil and objective.name or nil,
  }
end

function briefingRoom.reactive.registerSpecialTarget(entry, objective)
  if entry == nil or objective == nil then return end
  local groups = briefingRoom.reactive.getObjectiveGroups(objective)

  for _, group in pairs(groups) do
    if group ~= nil and group.getName ~= nil then
      briefingRoom.reactive.registerSpecialTargetName(briefingRoom.reactive.specialTargets.byGroupName, group:getName(), entry, objective)
      if group.getUnits ~= nil then
        for _, unit in pairs(group:getUnits() or {}) do
          if unit ~= nil and unit.getName ~= nil then
            briefingRoom.reactive.registerSpecialTargetName(briefingRoom.reactive.specialTargets.byUnitName, unit:getName(), entry, objective)
          end
        end
      end
    end
  end

  if objective.unitNames ~= nil then
    for _, unitName in pairs(objective.unitNames) do
      briefingRoom.reactive.registerSpecialTargetName(briefingRoom.reactive.specialTargets.byUnitName, unitName, entry, objective)
    end
  end
end

function briefingRoom.reactive.markSpecialTargetArea(entry, objective)
  if entry == nil or objective == nil or objective.waypoint == nil or trigger == nil or trigger.action == nil then return end

  local point = dcsExtensions.toVec3(objective.waypoint)
  if point == nil then return end

  briefingRoom.reactive.specialTargets.markerIndex = briefingRoom.reactive.specialTargets.markerIndex + 1
  if trigger.action.markToCoalition ~= nil then
    pcall(function()
      trigger.action.markToCoalition(
        briefingRoom.reactive.specialTargets.markerIndex,
        entry.markerText or "$LANG_REACTIVEVISUALIDMARKER$",
        point,
        briefingRoom.playerCoalition,
        true,
        entry.markerText or "$LANG_REACTIVEVISUALIDMARKER$")
    end)
  end

  if trigger.action.smoke ~= nil and trigger.smokeColor ~= nil then
    local smokeColor = trigger.smokeColor.White
    if entry.smokeColor == "green" then smokeColor = trigger.smokeColor.Green end
    if entry.smokeColor == "red" then smokeColor = trigger.smokeColor.Red end
    if entry.smokeColor == "orange" then smokeColor = trigger.smokeColor.Orange end
    if entry.smokeColor == "blue" then smokeColor = trigger.smokeColor.Blue end
    pcall(function() trigger.action.smoke(point, smokeColor) end)
  end

  if trigger.action.signalFlare ~= nil and trigger.flareColor ~= nil then
    pcall(function() trigger.action.signalFlare(point, trigger.flareColor.White, 0) end)
  end
end

function briefingRoom.reactive.applyIdentifyBeforeRelease(entry)
  briefingRoom.reactive.setFlag("BR_REACTIVE_IDENTIFY_BEFORE_RELEASE", true)
  if entry.specialFlag ~= nil then briefingRoom.reactive.setFlag(entry.specialFlag, true) end

  local _, objective = briefingRoom.reactive.getActiveObjective()
  if objective == nil then return end

  briefingRoom.reactive.registerSpecialTarget(entry, objective)
  briefingRoom.reactive.markSpecialTargetArea(entry, objective)

  if entry.specialTargetMessage ~= nil then
    briefingRoom.radioManager.play(entry.specialTargetMessage, "RadioHQNewObjective", entry.specialTargetDelay or 4)
  end
end

function briefingRoom.reactive.getRegisteredSpecialTarget(target)
  if target == nil then return nil end
  if target.getName ~= nil then
    local unitName = target:getName()
    if briefingRoom.reactive.specialTargets.byUnitName[unitName] ~= nil then
      return briefingRoom.reactive.specialTargets.byUnitName[unitName]
    end
  end

  if target.getGroup ~= nil then
    local group = target:getGroup()
    if group ~= nil and group.getName ~= nil then
      return briefingRoom.reactive.specialTargets.byGroupName[group:getName()]
    end
  end

  return nil
end

function briefingRoom.reactive.isPlayerCoalitionInitiator(initiator)
  if initiator == nil or initiator.getCoalition == nil then return false end
  return initiator:getCoalition() == briefingRoom.playerCoalition
end

function briefingRoom.reactive.handleSpecialTargetHit(event)
  if event == nil or not briefingRoom.reactive.isPlayerCoalitionInitiator(event.initiator) then return end

  local specialTarget = briefingRoom.reactive.getRegisteredSpecialTarget(event.target)
  if specialTarget == nil or briefingRoom.reactive.specialTargets.penalizedById[specialTarget.id] then return end

  briefingRoom.reactive.specialTargets.penalizedById[specialTarget.id] = true
  briefingRoom.reactive.addScoreAdjustment(specialTarget.penalty, specialTarget.flag)
  briefingRoom.radioManager.play(specialTarget.message, "RadioHQObjectiveFailed", 1)
end

function briefingRoom.reactive.getGroupPoint(group)
  if group == nil or group.getUnits == nil then return nil end

  local units = group:getUnits()
  if units == nil then return nil end

  for _, unit in pairs(units) do
    if unit ~= nil and unit.getPoint ~= nil and (unit.getLife == nil or unit:getLife() > 0) then
      return dcsExtensions.toVec2(unit:getPoint())
    end
  end

  return nil
end

function briefingRoom.reactive.getPointOffset(origin, distance, angle)
  return {
    x = origin.x + (math.cos(angle) * distance),
    y = origin.y + (math.sin(angle) * distance)
  }
end

function briefingRoom.reactive.getPointAwayFrom(origin, threat, distance)
  if origin == nil then return nil end
  if threat == nil then
    return briefingRoom.reactive.getPointOffset(origin, distance, math.random() * math.pi * 2)
  end

  local dx = origin.x - threat.x
  local dy = origin.y - threat.y
  local length = math.sqrt((dx * dx) + (dy * dy))
  if length < 1 then
    return briefingRoom.reactive.getPointOffset(origin, distance, math.random() * math.pi * 2)
  end

  return {
    x = origin.x + (dx / length * distance),
    y = origin.y + (dy / length * distance)
  }
end

function briefingRoom.reactive.getPointToward(origin, target, distance)
  if origin == nil then return nil end
  if target == nil then return origin end

  local dx = target.x - origin.x
  local dy = target.y - origin.y
  local length = math.sqrt((dx * dx) + (dy * dy))
  if length < 1 then return origin end

  return {
    x = origin.x + (dx / length * distance),
    y = origin.y + (dy / length * distance)
  }
end

function briefingRoom.reactive.getMooseCoordinate(point)
  if point == nil or COORDINATE == nil or COORDINATE.NewFromVec2 == nil then return nil end

  local coordinate = nil
  local ok = pcall(function() coordinate = COORDINATE:NewFromVec2(point) end)
  if ok then return coordinate end

  return nil
end

function briefingRoom.reactive.getMooseZone(name, point, radius)
  if name == nil or point == nil or ZONE_RADIUS == nil or ZONE_RADIUS.New == nil then return nil end

  local zoneKey = name .. "_" .. tostring(math.floor(point.x or 0)) .. "_" .. tostring(math.floor(point.y or 0)) .. "_" .. tostring(radius or 3000)
  if briefingRoom.reactive.moose.zones[zoneKey] ~= nil then return briefingRoom.reactive.moose.zones[zoneKey] end

  local zone = nil
  local ok = pcall(function()
    zone = ZONE_RADIUS:New(zoneKey, point, radius or 3000, true)
  end)

  if ok then
    briefingRoom.reactive.moose.zones[zoneKey] = zone
    return zone
  end

  return nil
end

function briefingRoom.reactive.setGroupCombatPosture(group, alert)
  if group == nil or group.getController == nil or AI == nil or AI.Option == nil then return false end

  local controller = group:getController()
  if controller == nil then return false end

  if AI.Option.Ground ~= nil and AI.Option.Ground.id ~= nil and AI.Option.Ground.val ~= nil then
    if AI.Option.Ground.id.ALARM_STATE ~= nil and AI.Option.Ground.val.ALARM_STATE ~= nil then
      local alarmState = alert and AI.Option.Ground.val.ALARM_STATE.RED or AI.Option.Ground.val.ALARM_STATE.GREEN
      pcall(function() controller:setOption(AI.Option.Ground.id.ALARM_STATE, alarmState) end)
    end
    if AI.Option.Ground.id.ROE ~= nil and AI.Option.Ground.val.ROE ~= nil and AI.Option.Ground.val.ROE.OPEN_FIRE ~= nil then
      pcall(function() controller:setOption(AI.Option.Ground.id.ROE, AI.Option.Ground.val.ROE.OPEN_FIRE) end)
    end
  end

  return true
end

function briefingRoom.reactive.getMooseGroup(group)
  if group == nil or GROUP == nil or GROUP.FindByName == nil or group.getName == nil then return nil end

  local mooseGroup = nil
  local ok = pcall(function() mooseGroup = GROUP:FindByName(group:getName()) end)
  if ok then return mooseGroup end

  return nil
end

function briefingRoom.reactive.getMooseOpsGroup(group)
  if group == nil or group.getName == nil or Group == nil or Group.Category == nil then return nil end

  local groupName = group:getName()
  if briefingRoom.reactive.moose.opsGroups[groupName] ~= nil then
    return briefingRoom.reactive.moose.opsGroups[groupName]
  end

  local opsGroup = nil
  local ok = pcall(function()
    local category = group:getCategory()
    if (category == Group.Category.GROUND or category == Group.Category.TRAIN) and ARMYGROUP ~= nil then
      opsGroup = ARMYGROUP:New(groupName)
    elseif category == Group.Category.SHIP and NAVYGROUP ~= nil then
      opsGroup = NAVYGROUP:New(groupName)
    elseif (category == Group.Category.AIRPLANE or category == Group.Category.HELICOPTER) and FLIGHTGROUP ~= nil then
      opsGroup = FLIGHTGROUP:New(groupName)
    end
  end)

  if ok and opsGroup ~= nil then
    briefingRoom.reactive.moose.opsGroups[groupName] = opsGroup
    return opsGroup
  end

  return nil
end

function briefingRoom.reactive.assignMooseMission(group, mission, immediate)
  if group == nil or mission == nil then return false end

  local opsGroup = briefingRoom.reactive.getMooseOpsGroup(group)
  if opsGroup == nil or opsGroup.AddMission == nil then return false end

  local ok = pcall(function()
    if immediate and opsGroup.CancelAllMissions ~= nil then opsGroup:CancelAllMissions() end
    opsGroup:AddMission(mission)
    if immediate and opsGroup.RouteToMission ~= nil then opsGroup:RouteToMission(mission, 1) end
  end)

  if ok then briefingRoom.reactive.debug("MOOSE mission assigned to " .. group:getName()) end
  return ok
end

function briefingRoom.reactive.applyMooseSuppression(group, effect)
  if group == nil or SUPPRESSION == nil then return false end

  local mooseGroup = briefingRoom.reactive.getMooseGroup(group)
  if mooseGroup == nil then return false end

  local groupName = group:getName()
  local suppression = briefingRoom.reactive.moose.suppression[groupName]
  if suppression == nil then
    local ok = pcall(function()
      suppression = SUPPRESSION:New(mooseGroup)
      suppression:SetSuppressionTime(35, 12, 90)
      suppression:SetFallbackDistance(1400)
      suppression:SetTakecoverRange(900)
      suppression:SetSpeed(28)
      suppression:Fallback(true)
    end)

    if not ok then return false end
    briefingRoom.reactive.moose.suppression[groupName] = suppression
  end

  if effect == "ground_withdraw" or effect == "support_retreat_cover" then
    pcall(function() suppression:FallBack() end)
  elseif effect == "ground_fortify" then
    pcall(function() suppression:FightBack() end)
  end

  return true
end

function briefingRoom.reactive.relocateMooseGroup(group, radius)
  local mooseGroup = briefingRoom.reactive.getMooseGroup(group)
  if mooseGroup == nil or mooseGroup.RelocateGroundRandomInRadius == nil then return false end

  local ok = pcall(function()
    mooseGroup:RelocateGroundRandomInRadius(20, radius or 2200, false, false, "Diamond", true)
  end)

  return ok
end

function briefingRoom.reactive.routeMooseGroupToPoint(group, point, speed)
  local mooseGroup = briefingRoom.reactive.getMooseGroup(group)
  if mooseGroup == nil or mooseGroup.RouteToVec2 == nil then return false end

  local ok = pcall(function()
    mooseGroup:RouteToVec2(point, speed or 8)
  end)

  if ok then briefingRoom.reactive.debug("MOOSE routed group " .. group:getName()) end
  return ok
end

function briefingRoom.reactive.assignMooseGroundAttack(group, point)
  if group == nil or point == nil or AUFTRAG == nil or AUFTRAG.NewGROUNDATTACK == nil then return false end

  local coordinate = briefingRoom.reactive.getMooseCoordinate(point)
  if coordinate == nil then return false end

  local mission = nil
  local ok = pcall(function()
    mission = AUFTRAG:NewGROUNDATTACK(coordinate, 22, "Vee")
    mission:SetMissionRange(35)
  end)

  if not ok or mission == nil then return false end
  return briefingRoom.reactive.assignMooseMission(group, mission, true)
end

function briefingRoom.reactive.assignMoosePatrol(group, point, radius)
  if group == nil or point == nil or AUFTRAG == nil or AUFTRAG.NewPATROLZONE == nil then return false end

  local zone = briefingRoom.reactive.getMooseZone("BR_REACTIVE_PATROL_" .. group:getName(), point, radius or 4500)
  if zone == nil then return false end

  local mission = nil
  local ok = pcall(function()
    mission = AUFTRAG:NewPATROLZONE(zone, 18, 0, "Off Road")
    mission:SetMissionRange(20)
  end)

  if not ok or mission == nil then return false end
  return briefingRoom.reactive.assignMooseMission(group, mission, true)
end

function briefingRoom.reactive.assignMooseCaptureZone(group, point)
  if group == nil or point == nil or AUFTRAG == nil or AUFTRAG.NewCAPTUREZONE == nil or OPSZONE == nil or OPSZONE.New == nil then return false end

  local zone = briefingRoom.reactive.getMooseZone("BR_REACTIVE_CAPTURE_" .. group:getName(), point, 3500)
  if zone == nil then return false end

  local opsZone = nil
  local mission = nil
  local ok = pcall(function()
    opsZone = OPSZONE:New(zone, briefingRoom.playerCoalition)
    mission = AUFTRAG:NewCAPTUREZONE(opsZone, briefingRoom.playerCoalition, 16, 0, "Off Road", 180)
    mission:SetMissionRange(25)
  end)

  if not ok or mission == nil then return false end
  return briefingRoom.reactive.assignMooseMission(group, mission, true)
end

function briefingRoom.reactive.assignMooseNavalEngagement(group, point)
  if group == nil or point == nil or AUFTRAG == nil or AUFTRAG.NewNAVALENGAGEMENT == nil then return false end

  local coordinate = briefingRoom.reactive.getMooseCoordinate(point)
  if coordinate == nil then return false end

  local mission = nil
  local ok = pcall(function()
    mission = AUFTRAG:NewNAVALENGAGEMENT(coordinate, 20, 0)
    mission:SetMissionRange(70)
  end)

  if not ok or mission == nil then return false end
  return briefingRoom.reactive.assignMooseMission(group, mission, true)
end

function briefingRoom.reactive.getNearestEnemyAirGroup(objective, maxDistance)
  if objective == nil or objective.waypoint == nil or coalition == nil or coalition.getGroups == nil then return nil end

  local enemyCoalition = nil
  if briefingRoom.playerCoalition == coalition.side.BLUE then
    enemyCoalition = coalition.side.RED
  elseif briefingRoom.playerCoalition == coalition.side.RED then
    enemyCoalition = coalition.side.BLUE
  end
  if enemyCoalition == nil then return nil end

  local nearestGroup = nil
  local nearestDistance = nil
  local categories = { Group.Category.AIRPLANE, Group.Category.HELICOPTER }
  for _, category in pairs(categories) do
    local groups = coalition.getGroups(enemyCoalition, category) or {}
    for _, group in pairs(groups) do
      if group ~= nil and group.getUnits ~= nil then
        local point = briefingRoom.reactive.getGroupPoint(group)
        if point ~= nil then
          local distance = dcsExtensions.getDistance(point, objective.waypoint)
          if distance <= (maxDistance or 140000) and (nearestDistance == nil or distance < nearestDistance) then
            nearestGroup = group
            nearestDistance = distance
          end
        end
      end
    end
  end

  return nearestGroup
end

function briefingRoom.reactive.assignMooseAirIntercept()
  if AUFTRAG == nil or AUFTRAG.NewINTERCEPT == nil then return false end

  local _, objective = briefingRoom.reactive.getActiveObjective()
  if objective == nil then return false end

  local player = briefingRoom.reactive.getNearestPlayerToObjective(objective)
  if player == nil or player.getGroup == nil then return false end
  local playerGroup = player:getGroup()
  if playerGroup == nil or playerGroup.getName == nil then return false end

  local enemyGroup = briefingRoom.reactive.getNearestEnemyAirGroup(objective, 150000)
  if enemyGroup == nil then return false end

  local target = briefingRoom.reactive.getMooseGroup(playerGroup)
  if target == nil then return false end

  local mission = nil
  local ok = pcall(function()
    mission = AUFTRAG:NewINTERCEPT(target)
    mission:SetMissionRange(150)
  end)

  if not ok or mission == nil then return false end
  return briefingRoom.reactive.assignMooseMission(enemyGroup, mission, true)
end

function briefingRoom.reactive.commandGroupToPoint(group, point, speed)
  if group == nil or point == nil or group.getController == nil then return false end
  if group.getCategory ~= nil and Group ~= nil and Group.Category ~= nil then
    local category = group:getCategory()
    if category == Group.Category.AIRPLANE or category == Group.Category.HELICOPTER then return false end
  end

  if briefingRoom.reactive.routeMooseGroupToPoint(group, point, speed) then return true end

  local controller = group:getController()
  if controller == nil then return false end

  local action = "Off Road"
  if group.getCategory ~= nil and Group ~= nil and Group.Category ~= nil and group:getCategory() == Group.Category.SHIP then
    action = "Turning Point"
  end

  local task = {
    id = "Mission",
    params = {
      route = {
        points = {
          {
            x = point.x,
            y = point.y,
            speed = speed or 8,
            action = action,
            type = "Turning Point",
            task = { id = "ComboTask", params = { tasks = {} } }
          }
        }
      }
    }
  }

  local ok = pcall(function() controller:setTask(task) end)
  if ok then briefingRoom.reactive.debug("Routed group " .. group:getName()) end
  return ok
end

function briefingRoom.reactive.routeObjectiveGroups(effect, objective)
  if objective == nil then return false end
  local groups = briefingRoom.reactive.getObjectiveGroups(objective)
  local player, _ = briefingRoom.reactive.getNearestPlayerToObjective(objective)
  local playerPoint = nil
  if player ~= nil and player.getPoint ~= nil then playerPoint = dcsExtensions.toVec2(player:getPoint()) end

  local moved = false
  local count = 0
  for _, group in pairs(groups) do
    local origin = briefingRoom.reactive.getGroupPoint(group) or objective.waypoint
    if origin ~= nil then
      count = count + 1
      briefingRoom.reactive.setGroupCombatPosture(group, true)
      briefingRoom.reactive.applyMooseSuppression(group, effect)

      local point = nil
      if effect == "ground_disperse" then
        if briefingRoom.reactive.relocateMooseGroup(group, math.random(1200, 3200)) then moved = true end
        point = briefingRoom.reactive.getPointOffset(origin, math.random(800, 2800), (math.random() * math.pi * 2) + count)
      elseif effect == "ground_withdraw" then
        point = briefingRoom.reactive.getPointAwayFrom(origin, playerPoint or objective.waypoint, math.random(3500, 8000))
      elseif effect == "ground_counterattack" then
        point = briefingRoom.reactive.getPointToward(origin, playerPoint or objective.waypoint, math.random(2500, 6500))
        if briefingRoom.reactive.assignMooseGroundAttack(group, playerPoint or objective.waypoint) then moved = true end
      elseif effect == "naval_defense" then
        point = briefingRoom.reactive.getPointOffset(origin, math.random(4000, 9000), (math.random() * math.pi * 2) + count)
        if briefingRoom.reactive.assignMooseNavalEngagement(group, playerPoint or objective.waypoint) then moved = true end
      end

      if point ~= nil and briefingRoom.reactive.commandGroupToPoint(group, point, 8 + math.random(0, 6)) then
        moved = true
      end
    end
  end

  return moved
end

function briefingRoom.reactive.getFriendlyGroundGroupsNearObjective(objective, maxDistance, limit)
  local groups = {}
  if objective == nil or objective.waypoint == nil or coalition == nil or coalition.getGroups == nil then return groups end

  local candidates = coalition.getGroups(briefingRoom.playerCoalition)
  local count = 0
  for _, group in pairs(candidates) do
    if group ~= nil and group.getUnits ~= nil then
      local include = true
      if group.getCategory ~= nil and Group ~= nil and Group.Category ~= nil then
        include = group:getCategory() == Group.Category.GROUND
      end

      if include then
        local point = briefingRoom.reactive.getGroupPoint(group)
        if point ~= nil and dcsExtensions.getDistance(point, objective.waypoint) <= (maxDistance or 35000) then
          local hasPlayer = false
          for _, unit in pairs(group:getUnits()) do
            if unit ~= nil and unit.getPlayerName ~= nil and unit:getPlayerName() ~= nil then hasPlayer = true end
          end

          if not hasPlayer then
            table.insert(groups, group)
            count = count + 1
            if limit ~= nil and count >= limit then return groups end
          end
        end
      end
    end
  end

  return groups
end

function briefingRoom.reactive.applySupportRetreat()
  local _, objective = briefingRoom.reactive.getActiveObjective()
  if objective == nil then return end

  local player, _ = briefingRoom.reactive.getNearestPlayerToObjective(objective)
  local playerPoint = nil
  if player ~= nil and player.getPoint ~= nil then playerPoint = dcsExtensions.toVec2(player:getPoint()) end

  local groups = briefingRoom.reactive.getFriendlyGroundGroupsNearObjective(objective, 40000, 3)
  for _, group in pairs(groups) do
    local origin = briefingRoom.reactive.getGroupPoint(group)
    if origin ~= nil then
      briefingRoom.reactive.setGroupCombatPosture(group, true)
      briefingRoom.reactive.applyMooseSuppression(group, "support_retreat_cover")
      briefingRoom.reactive.assignMoosePatrol(group, origin, 2500)
      briefingRoom.reactive.commandGroupToPoint(group, briefingRoom.reactive.getPointAwayFrom(origin, playerPoint or objective.waypoint, math.random(3000, 7000)), 8)
    end
  end
end

function briefingRoom.reactive.applyFriendlyGroundCover()
  local _, objective = briefingRoom.reactive.getActiveObjective()
  if objective == nil then return end

  local groups = briefingRoom.reactive.getFriendlyGroundGroupsNearObjective(objective, 45000, 3)
  for _, group in pairs(groups) do
    local origin = briefingRoom.reactive.getGroupPoint(group)
    if origin ~= nil then
      briefingRoom.reactive.setGroupCombatPosture(group, true)
      briefingRoom.reactive.applyMooseSuppression(group, "ground_fortify")
      briefingRoom.reactive.assignMooseCaptureZone(group, objective.waypoint)
      briefingRoom.reactive.commandGroupToPoint(group, briefingRoom.reactive.getPointToward(origin, objective.waypoint, math.random(1500, 4000)), 7)
    end
  end
end

function briefingRoom.reactive.applyGroundBehavior(effect)
  briefingRoom.reactive.setFlag("BR_REACTIVE_" .. string.upper(effect or "GROUND"), true)
  local _, objective = briefingRoom.reactive.getActiveObjective()
  if effect == "ground_fortify" then
    local groups = briefingRoom.reactive.getObjectiveGroups(objective)
    for _, group in pairs(groups) do
      briefingRoom.reactive.setGroupCombatPosture(group, true)
    end
  else
    briefingRoom.reactive.routeObjectiveGroups(effect, objective)
  end
end

function briefingRoom.reactive.applySamBehavior(effect)
  briefingRoom.reactive.setFlag("BR_REACTIVE_" .. string.upper(effect or "SAM"), true)
  local _, objective = briefingRoom.reactive.getActiveObjective()
  if objective ~= nil and objective.groupName ~= nil and SEAD ~= nil and briefingRoom.reactive.moose.sead[objective.groupName] == nil then
    local ok = pcall(function()
      local sead = SEAD:New({ objective.groupName }, 15)
      sead:SetEngagementRange(65)
      briefingRoom.reactive.moose.sead[objective.groupName] = sead
    end)
    if ok then briefingRoom.reactive.debug("MOOSE SEAD enabled for " .. objective.groupName) end
  end

  if effect == "sam_relocate" then
    briefingRoom.reactive.routeObjectiveGroups("ground_withdraw", objective)
  elseif effect == "sam_alert" or effect == "sam_emcon" then
    local groups = briefingRoom.reactive.getObjectiveGroups(objective)
    for _, group in pairs(groups) do
      briefingRoom.reactive.setGroupCombatPosture(group, effect == "sam_alert")
      briefingRoom.reactive.applyMooseSuppression(group, "ground_fortify")
    end
  end
end

function briefingRoom.reactive.applyEffect(entry)
  if entry.effect == "push_reserve_air" then
    briefingRoom.reactive.pushReserveAir()
    briefingRoom.reactive.assignMooseAirIntercept()
  elseif entry.effect == "air_intercept" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_AIR_INTERCEPT", true)
    briefingRoom.reactive.pushReserveAir()
    briefingRoom.reactive.assignMooseAirIntercept()
  elseif entry.effect == "airfield_scramble" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_AIRFIELD_SCRAMBLE", true)
    briefingRoom.reactive.pushReserveAir()
    briefingRoom.reactive.assignMooseAirIntercept()
  elseif entry.effect == "ground_disperse" or entry.effect == "ground_withdraw" or entry.effect == "ground_counterattack" or entry.effect == "ground_fortify" then
    briefingRoom.reactive.applyGroundBehavior(entry.effect)
  elseif entry.effect == "ground_patrol" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_GROUND_PATROL", true)
    local _, objective = briefingRoom.reactive.getActiveObjective()
    local groups = briefingRoom.reactive.getObjectiveGroups(objective)
    for _, group in pairs(groups) do
      briefingRoom.reactive.assignMoosePatrol(group, objective.waypoint, 5000)
    end
  elseif entry.effect == "marshalling_yard_disperse" then
    briefingRoom.reactive.applyGroundBehavior("ground_disperse")
  elseif entry.effect == "sam_relocate" or entry.effect == "sam_alert" or entry.effect == "sam_emcon" then
    briefingRoom.reactive.applySamBehavior(entry.effect)
  elseif entry.effect == "fighter_adapt" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_FIGHTER_ADAPT", true)
    briefingRoom.reactive.pushReserveAir()
    briefingRoom.reactive.assignMooseAirIntercept()
  elseif entry.effect == "friendly_support" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_FRIENDLY_SUPPORT", true)
    briefingRoom.reactive.pushReserveAir()
  elseif entry.effect == "support_retreat_cover" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_SUPPORT_RETREAT", true)
    briefingRoom.reactive.setFlag("BR_REACTIVE_COVER_SUPPORTING_UNITS", true)
    briefingRoom.reactive.applySupportRetreat()
  elseif entry.effect == "friendly_ground_cover" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_COVER_SUPPORTING_UNITS", true)
    briefingRoom.reactive.applyFriendlyGroundCover()
  elseif entry.effect == "support_capture_push" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_SUPPORT_CAPTURE_PUSH", true)
    briefingRoom.reactive.applyFriendlyGroundCover()
  elseif entry.effect == "naval_defense" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_NAVAL_DEFENSE", true)
    local _, objective = briefingRoom.reactive.getActiveObjective()
    briefingRoom.reactive.routeObjectiveGroups("naval_defense", objective)
  elseif entry.effect == "target_relocate_flag" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_TARGET_RELOCATE", true)
  elseif entry.effect == "time_pressure" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_TIME_PRESSURE", true)
  elseif entry.effect == "search_pattern" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_SEARCH_PATTERN", true)
  elseif entry.effect == "tanker_reposition" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_TANKER_REPOSITION", true)
  elseif entry.effect == "sar_dispatch" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_SAR_DISPATCH", true)
  elseif entry.effect == "roe_hold" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_ROE_HOLD", true)
  elseif entry.effect == "identify_before_release" then
    briefingRoom.reactive.applyIdentifyBeforeRelease(entry)
  elseif entry.effect == "comms_degraded" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_COMMS_DEGRADED", true)
  elseif entry.effect == "jamming_corridor" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_JAMMING_CORRIDOR", true)
  elseif entry.effect == "divert_field" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_DIVERT_FIELD", true)
  elseif entry.effect == "runway_denial" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_RUNWAY_DENIAL", true)
  elseif entry.effect == "border_violation" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_BORDER_VIOLATION", true)
    briefingRoom.reactive.pushReserveAir()
    briefingRoom.reactive.assignMooseAirIntercept()
  elseif entry.effect == "weather_window" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_WEATHER_WINDOW", true)
  elseif entry.effect == "carrier_recovery_pressure" then
    briefingRoom.reactive.setFlag("BR_REACTIVE_CARRIER_RECOVERY_PRESSURE", true)
  elseif entry.effect ~= nil then
    briefingRoom.reactive.setFlag("BR_REACTIVE_" .. string.upper(entry.effect), true)
  end
end

function briefingRoom.reactive.getWingmanPosture(entry)
  if entry == nil then return "defend" end
  if entry.wingmanPosture ~= nil then return entry.wingmanPosture end

  if entry.effect == "roe_hold" or entry.effect == "identify_before_release" then
    return "identify"
  elseif entry.effect == "support_retreat_cover" or entry.effect == "friendly_ground_cover" or entry.effect == "support_capture_push" then
    return "cover"
  elseif entry.effect == "push_reserve_air" or entry.effect == "air_intercept" or entry.effect == "fighter_adapt" or entry.effect == "border_violation" then
    return "engage"
  elseif entry.effect == "comms_degraded" or entry.effect == "jamming_corridor" or entry.effect == "weather_window" then
    return "defend"
  end

  return "defend"
end

function briefingRoom.reactive.applyWingmanReaction(entry)
  if briefingRoom.wingmanSupport == nil or entry == nil then return false end
  if entry.wingmanMessage == nil and entry.wingmanPosture == nil then return false end

  return briefingRoom.wingmanSupport.react(
    entry.wingmanMessage,
    briefingRoom.reactive.getWingmanPosture(entry),
    entry.wingmanDelay,
    entry.wingmanFlag or ("BR_WINGMAN_REACTIVE_" .. string.upper(tostring(entry.id))))
end

function briefingRoom.reactive.fire(entry, triggerName)
  if entry == nil or briefingRoom.reactive.fired[entry.id] then return false end
  if entry.trigger ~= triggerName then return false end
  if not briefingRoom.reactive.roll(entry) then return false end

  briefingRoom.reactive.fired[entry.id] = true
  briefingRoom.reactive.play(entry)
  briefingRoom.reactive.applyEffect(entry)
  briefingRoom.reactive.applyWingmanReaction(entry)
  briefingRoom.reactive.debug("Fired " .. tostring(entry.id))
  return true
end

function briefingRoom.reactive.fireTrigger(triggerName)
  for _, entry in pairs(briefingRoom.reactive.scripts) do
    briefingRoom.reactive.fire(entry, triggerName)
  end
end

function briefingRoom.reactive.update(args, time)
  for _, entry in pairs(briefingRoom.reactive.scripts) do
    if not briefingRoom.reactive.fired[entry.id] then
      if entry.trigger == "objective_proximity" and briefingRoom.reactive.isPlayerNearObjective(entry) then
        briefingRoom.reactive.fire(entry, "objective_proximity")
      elseif entry.trigger == "time_elapsed" and timer.getTime() >= (entry.after or 600) then
        briefingRoom.reactive.fire(entry, "time_elapsed")
      elseif entry.trigger == "altitude_below" and briefingRoom.reactive.isPlayerBelowAltitude(entry) then
        briefingRoom.reactive.fire(entry, "altitude_below")
      elseif entry.trigger == "speed_above" and briefingRoom.reactive.isPlayerAboveSpeed(entry) then
        briefingRoom.reactive.fire(entry, "speed_above")
      elseif entry.trigger == "fuel_below" and briefingRoom.reactive.isPlayerBelowFuel(entry) then
        briefingRoom.reactive.fire(entry, "fuel_below")
      end
    end
  end

  return time + 15
end

function briefingRoom.reactive.onEvent(event)
  if event == nil then return end

  if event.id == world.event.S_EVENT_SHOT then
    briefingRoom.reactive.fireTrigger("weapon_release")
    local weapon = event.weapon
    if weapon ~= nil and weapon.getDesc ~= nil then
      local desc = weapon:getDesc()
      if desc ~= nil and desc.missileCategory ~= nil then
        briefingRoom.reactive.fireTrigger("sam_launch")
      end
    end
  elseif event.id == world.event.S_EVENT_HIT then
    briefingRoom.reactive.handleSpecialTargetHit(event)
    briefingRoom.reactive.fireTrigger("hit")
    local target = event.target
    if target ~= nil and target.getCoalition ~= nil and target:getCoalition() == briefingRoom.playerCoalition then
      briefingRoom.reactive.fireTrigger("support_damage")
      briefingRoom.reactive.fireTrigger("player_damage")
    end
  elseif event.id == world.event.S_EVENT_EJECTION then
    briefingRoom.reactive.fireTrigger("ejection")
  elseif event.id == world.event.S_EVENT_DEAD or event.id == world.event.S_EVENT_KILL then
    briefingRoom.reactive.fireTrigger("kill")
  end
end

function briefingRoom.reactive.start()
  if briefingRoom.reactive.started then return end
  briefingRoom.reactive.started = true
  world.addEventHandler({ onEvent = briefingRoom.reactive.onEvent })
  briefingRoom.reactive.schedule(briefingRoom.reactive.update, nil, 15)
end
