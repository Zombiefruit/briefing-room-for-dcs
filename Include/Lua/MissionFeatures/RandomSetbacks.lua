briefingRoom.mission = briefingRoom.mission or {}
briefingRoom.mission.missionFeatures = briefingRoom.mission.missionFeatures or {}
briefingRoom.mission.missionFeatures.randomSetbacks = briefingRoom.mission.missionFeatures.randomSetbacks or {}
briefingRoom.mission.missionFeatures.randomSetbacks.events = briefingRoom.mission.missionFeatures.randomSetbacks.events or {}
briefingRoom.mission.missionFeatures.randomSetbacks.chance = briefingRoom.mission.missionFeatures.randomSetbacks.chance or 100
briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin = briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin or 180
briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax = briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax or 300
briefingRoom.mission.missionFeatures.randomSetbacks.fallbackDistance = briefingRoom.mission.missionFeatures.randomSetbacks.fallbackDistance or 25000
briefingRoom.mission.missionFeatures.randomSetbacks.fallbackCheckInterval = briefingRoom.mission.missionFeatures.randomSetbacks.fallbackCheckInterval or 15
briefingRoom.mission.missionFeatures.randomSetbacks.foreshadowChance = briefingRoom.mission.missionFeatures.randomSetbacks.foreshadowChance or 65
briefingRoom.mission.missionFeatures.randomSetbacks.antiForeshadowChance = briefingRoom.mission.missionFeatures.randomSetbacks.antiForeshadowChance or 35

function briefingRoom.mission.missionFeatures.randomSetbacks.getNextCheckTime(time)
  return time + math.random(
    briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin,
    briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax)
end

function briefingRoom.mission.missionFeatures.randomSetbacks.hasAnyEventFired()
  for _,event in pairs(briefingRoom.mission.missionFeatures.randomSetbacks.events) do
    if event.fired then return true end
  end

  return false
end

function briefingRoom.mission.missionFeatures.randomSetbacks.activateGroup(groupName)
  if groupName == nil then return end
  local group = Group.getByName(groupName)
  if group ~= nil then
    group:activate()
    briefingRoom.debugPrint("Random setback activated group " .. groupName)
  else
    briefingRoom.debugPrint("Random setback failed to activate group " .. groupName)
  end
end

function briefingRoom.mission.missionFeatures.randomSetbacks.taskTypeMatches(taskTypes, taskType)
  if taskTypes == nil then return true end
  if taskType == nil then return false end

  for _,candidateTaskType in pairs(taskTypes) do
    if candidateTaskType == taskType then return true end
  end

  return false
end

function briefingRoom.mission.missionFeatures.randomSetbacks.eventMatchesObjective(event, objective)
  if event == nil or objective == nil then return false end
  return briefingRoom.mission.missionFeatures.randomSetbacks.taskTypeMatches(event.taskTypes, objective.taskType)
end

function briefingRoom.mission.missionFeatures.randomSetbacks.eventMatchesActiveObjective(event)
  return briefingRoom.mission.missionFeatures.randomSetbacks.getActiveObjective(function(index, objective)
    return briefingRoom.mission.missionFeatures.randomSetbacks.eventMatchesObjective(event, objective)
  end) ~= nil
end

function briefingRoom.mission.missionFeatures.randomSetbacks.getCandidateEvents()
  local candidates = {}
  for _,event in pairs(briefingRoom.mission.missionFeatures.randomSetbacks.events) do
    if not event.fired and briefingRoom.mission.missionFeatures.randomSetbacks.eventMatchesActiveObjective(event) then
      table.insert(candidates, event)
    end
  end

  return candidates
end

function briefingRoom.mission.missionFeatures.randomSetbacks.playForeshadowing(delay)
  if briefingRoom.mission.missionFeatures.randomSetbacks.foreshadowed then return end
  briefingRoom.mission.missionFeatures.randomSetbacks.foreshadowed = true

  local candidates = briefingRoom.mission.missionFeatures.randomSetbacks.getCandidateEvents()
  if table.count(candidates) == 0 then return end

  local message = nil
  local event = candidates[math.random(1, table.count(candidates))]
  if math.random(1, 100) <= briefingRoom.mission.missionFeatures.randomSetbacks.foreshadowChance then
    message = event.foreshadowMessage or "$LANG_RANDOMSETBACKFORESHADOWGENERIC$"
  elseif math.random(1, 100) <= briefingRoom.mission.missionFeatures.randomSetbacks.antiForeshadowChance then
    message = event.antiForeshadowMessage or "$LANG_RANDOMSETBACKANTIFORESHADOWGENERIC$"
  end

  if message ~= nil then
    briefingRoom.radioManager.play("$LANG_COMMAND$: "..message, "RadioHQNewObjective", delay or 15)
  end
end

function briefingRoom.mission.missionFeatures.randomSetbacks.getActiveObjective(predicate)
  local candidates = {}
  for index,objective in pairs(briefingRoom.mission.objectives) do
    if objective ~= nil and
      not objective.complete and
      not objective.progressionHidden and
      (predicate == nil or predicate(index, objective)) then
      table.insert(candidates, { index = index, objective = objective })
    end
  end

  if table.count(candidates) == 0 then return nil end
  return candidates[math.random(1, table.count(candidates))]
end

function briefingRoom.mission.missionFeatures.randomSetbacks.refreshObjectiveWaypointCommand(index, objective)
  if objective == nil or objective.waypoint == nil or objective.waypointRadioCommandIndex == nil then return end
  if briefingRoom.f10Menu.objectives[index] == nil then return end

  local idx = objective.waypointRadioCommandIndex
  local command = objective.f10Commands[idx]
  if command == nil or command.commandPath == nil then return end

  local cooMessage = dcsExtensions.vec2ToStringCoordinates(objective.waypoint)
  missionCommands.removeItemForCoalition(briefingRoom.playerCoalition, command.commandPath)
  command.commandPath = missionCommands.addCommandForCoalition(
    briefingRoom.playerCoalition,
    "$LANG_WAYPOINTCOORDINATES$:\n"..cooMessage,
    briefingRoom.f10Menu.objectives[index],
    briefingRoom.f10MenuCommands.getWaypointCoordinates,
    index)
end

function briefingRoom.mission.missionFeatures.randomSetbacks.relocateObjective(event, minDistance, maxDistance)
  local candidate = briefingRoom.mission.missionFeatures.randomSetbacks.getActiveObjective(function(index, objective)
    return objective.waypoint ~= nil and briefingRoom.mission.missionFeatures.randomSetbacks.eventMatchesObjective(event, objective)
  end)
  if candidate == nil then return end

  minDistance = minDistance or 5000
  maxDistance = maxDistance or 15000
  local objective = candidate.objective
  local angle = math.random() * math.pi * 2
  local distance = math.random(minDistance, maxDistance)
  objective.waypoint = {
    x = objective.waypoint.x + math.cos(angle) * distance,
    y = objective.waypoint.y + math.sin(angle) * distance
  }
  briefingRoom.mission.state.random_setback_relocated_objective = objective.name

  briefingRoom.mission.missionFeatures.randomSetbacks.refreshObjectiveWaypointCommand(candidate.index, objective)

  if briefingRoom.mission.MapMarkers then
    trigger.action.textToAll(
      briefingRoom.playerCoalition,
      candidate.index * 100 + 50,
      dcsExtensions.toVec3(objective.waypoint),
      {0, 0, 0, .53},
      {1, 1, 1, .53},
      15,
      true,
      objective.name)
  end
end

function briefingRoom.mission.missionFeatures.randomSetbacks.increaseTargetCount(event, minAdditional, maxAdditional)
  local candidate = briefingRoom.mission.missionFeatures.randomSetbacks.getActiveObjective(function(index, objective)
    return objective.unitsCount ~= nil and objective.unitsCount > 0 and objective.hideTargetCount ~= true and briefingRoom.mission.missionFeatures.randomSetbacks.eventMatchesObjective(event, objective)
  end)
  if candidate == nil then return end

  minAdditional = minAdditional or 1
  maxAdditional = maxAdditional or math.max(1, candidate.objective.unitsCount)
  local additionalTargets = math.random(minAdditional, maxAdditional)
  candidate.objective.unitsCount = candidate.objective.unitsCount + additionalTargets
  briefingRoom.mission.state.random_setback_extra_targets = additionalTargets
  briefingRoom.mission.state.random_setback_extra_targets_objective = candidate.objective.name
end

function briefingRoom.mission.missionFeatures.randomSetbacks.stallFriendlyPush()
  briefingRoom.mission.state.random_setback_friendly_push_stalled = true
  trigger.action.setUserFlag("BR_RANDOMSETBACK_FRIENDLY_PUSH_STALLED", true)
end

function briefingRoom.mission.missionFeatures.randomSetbacks.fireEvent(event)
  if event == nil then return end

  event.fired = true

  if event.tokens ~= nil then
    for token,value in pairs(event.tokens) do
      briefingRoom.radioManager.setToken(token, value)
    end
  end

  if event.radioMessage ~= nil then
    briefingRoom.radioManager.play(event.radioMessage, event.radioSound or "Radio0", event.radioDelay or 0)
  end

  if event.activateGroupName ~= nil then
    briefingRoom.mission.missionFeatures.randomSetbacks.activateGroup(event.activateGroupName)
  end

  if event.flagName ~= nil then
    trigger.action.setUserFlag(event.flagName, event.flagValue or true)
  end

  if event.callback ~= nil then
    event.callback(event)
  end
end

function briefingRoom.mission.missionFeatures.randomSetbacks.fireRandomUnfiredEvent(ignoreChance)
  local candidates = briefingRoom.mission.missionFeatures.randomSetbacks.getCandidateEvents()
  local filteredCandidates = {}
  for _,event in pairs(candidates) do
    local chance = math.floor(((event.chance or 100) * briefingRoom.mission.missionFeatures.randomSetbacks.chance) / 100)
    if ignoreChance or math.random(1, 100) <= chance then
      table.insert(filteredCandidates, event)
    end
  end

  if table.count(filteredCandidates) == 0 then return false end

  briefingRoom.mission.missionFeatures.randomSetbacks.fireEvent(filteredCandidates[math.random(1, table.count(filteredCandidates))])
  return true
end

function briefingRoom.mission.missionFeatures.randomSetbacks.isPlayerNearActiveObjective()
  local players = dcsExtensions.getAllPlayers()
  if table.count(players) == 0 then return false end

  for _,objective in pairs(briefingRoom.mission.objectives) do
    if objective ~= nil and
      objective.waypoint ~= nil and
      not objective.complete and
      not objective.progressionHidden then
      for _,player in pairs(players) do
        if dcsExtensions.getDistance(dcsExtensions.toVec2(player:getPoint()), objective.waypoint) <= briefingRoom.mission.missionFeatures.randomSetbacks.fallbackDistance then
          return true
        end
      end
    end
  end

  return false
end

function briefingRoom.mission.missionFeatures.randomSetbacks.fallbackUpdate(args, time)
  if briefingRoom.mission.complete then return nil end
  if briefingRoom.mission.hasStarted and
    not briefingRoom.mission.missionFeatures.randomSetbacks.hasAnyEventFired() and
    briefingRoom.mission.missionFeatures.randomSetbacks.isPlayerNearActiveObjective() then
    if math.random(1, 100) <= briefingRoom.mission.missionFeatures.randomSetbacks.chance then
      briefingRoom.mission.missionFeatures.randomSetbacks.fireRandomUnfiredEvent(true)
    end
    return nil
  end

  return time + briefingRoom.mission.missionFeatures.randomSetbacks.fallbackCheckInterval
end

function briefingRoom.mission.missionFeatures.randomSetbacks.update(args, time)
  if briefingRoom.mission.complete then return nil end
  if not briefingRoom.mission.hasStarted then
    return briefingRoom.mission.missionFeatures.randomSetbacks.getNextCheckTime(time)
  end

  briefingRoom.mission.missionFeatures.randomSetbacks.fireRandomUnfiredEvent(false)

  return briefingRoom.mission.missionFeatures.randomSetbacks.getNextCheckTime(time)
end

timer.scheduleFunction(
  briefingRoom.mission.missionFeatures.randomSetbacks.update,
  {},
  timer.getTime() + briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin)

timer.scheduleFunction(
  briefingRoom.mission.missionFeatures.randomSetbacks.fallbackUpdate,
  {},
  timer.getTime() + briefingRoom.mission.missionFeatures.randomSetbacks.fallbackCheckInterval)

