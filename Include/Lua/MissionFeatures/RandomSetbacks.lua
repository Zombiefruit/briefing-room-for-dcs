briefingRoom.mission.missionFeatures.randomSetbacks = briefingRoom.mission.missionFeatures.randomSetbacks or {}
briefingRoom.mission.missionFeatures.randomSetbacks.events = briefingRoom.mission.missionFeatures.randomSetbacks.events or {}
briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin = briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin or 180
briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax = briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax or 300

function briefingRoom.mission.missionFeatures.randomSetbacks.getNextCheckTime(time)
  return time + math.random(
    briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin,
    briefingRoom.mission.missionFeatures.randomSetbacks.intervalMax)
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

function briefingRoom.mission.missionFeatures.randomSetbacks.update(args, time)
  if briefingRoom.mission.complete then return nil end
  if not briefingRoom.mission.hasStarted then
    return briefingRoom.mission.missionFeatures.randomSetbacks.getNextCheckTime(time)
  end

  for _,event in pairs(briefingRoom.mission.missionFeatures.randomSetbacks.events) do
    if not event.fired then
      local chance = event.chance or 100
      if math.random(1, 100) <= chance then
        briefingRoom.mission.missionFeatures.randomSetbacks.fireEvent(event)
        if event.fireOnlyOnePerCheck ~= false then
          return briefingRoom.mission.missionFeatures.randomSetbacks.getNextCheckTime(time)
        end
      end
    end
  end

  return briefingRoom.mission.missionFeatures.randomSetbacks.getNextCheckTime(time)
end

timer.scheduleFunction(
  briefingRoom.mission.missionFeatures.randomSetbacks.update,
  {},
  timer.getTime() + briefingRoom.mission.missionFeatures.randomSetbacks.intervalMin)

