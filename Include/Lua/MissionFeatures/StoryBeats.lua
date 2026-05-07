briefingRoom.storyBeats = briefingRoom.storyBeats or {}
briefingRoom.storyBeats.beats = briefingRoom.storyBeats.beats or {}
briefingRoom.storyBeats.commonChains = briefingRoom.storyBeats.commonChains or {}
briefingRoom.storyBeats.density = briefingRoom.storyBeats.density or 50
briefingRoom.storyBeats.fired = briefingRoom.storyBeats.fired or {}
briefingRoom.storyBeats.started = false

function briefingRoom.storyBeats.applyScore(score)
  if score == nil then return end

  briefingRoom.mission = briefingRoom.mission or {}
  briefingRoom.mission.state = briefingRoom.mission.state or {}
  local current = briefingRoom.mission.state.storyScoreAdjustment or 0
  briefingRoom.mission.state.storyScoreAdjustment = current + score
  trigger.action.setUserFlag("BR_STORY_SCORE_ADJUSTMENT", briefingRoom.mission.state.storyScoreAdjustment)
end

function briefingRoom.storyBeats.roll(beat)
  local chance = math.floor(((beat.chance or 100) * briefingRoom.storyBeats.density) / 100)
  return math.random(1, 100) <= chance
end

function briefingRoom.storyBeats.selectVariant(variants)
  if variants == nil or #variants == 0 then return nil end

  local total = 0
  for _, variant in ipairs(variants) do
    total = total + (variant.weight or 1)
  end

  local roll = math.random(1, math.max(1, total))
  local cursor = 0
  for _, variant in ipairs(variants) do
    cursor = cursor + (variant.weight or 1)
    if roll <= cursor then return variant end
  end

  return variants[#variants]
end

function briefingRoom.storyBeats.resolveChain(beat)
  if beat == nil then return nil end
  if beat.chainTemplate ~= nil then
    local template = briefingRoom.storyBeats.commonChains[beat.chainTemplate]
    if template ~= nil then
      local variant = briefingRoom.storyBeats.selectVariant(template.variants)
      if variant ~= nil then
        if variant.flagName ~= nil then trigger.action.setUserFlag(variant.flagName, true) end
        if variant.score ~= nil then briefingRoom.storyBeats.applyScore(variant.score) end
        return variant.steps
      end

      return template.steps
    end
  end

  return beat.chain
end

function briefingRoom.storyBeats.play(beat)
  local chain = briefingRoom.storyBeats.resolveChain(beat)
  if chain ~= nil then
    briefingRoom.radioManager.playChain("storyBeat_" .. tostring(beat.id), chain, beat.radioDelay or 0)
  elseif beat.message ~= nil then
    briefingRoom.radioManager.play(beat.message, beat.radioSound or "Radio0", beat.radioDelay or 0)
  end
  if beat.wingmanMessage ~= nil and briefingRoom.wingmanSupport ~= nil then
    briefingRoom.wingmanSupport.react(
      beat.wingmanMessage,
      beat.wingmanPosture or "defend",
      beat.wingmanDelay,
      beat.wingmanFlag or ("BR_WINGMAN_STORY_" .. string.upper(tostring(beat.id))))
  end
  if beat.flag ~= nil then
    trigger.action.setUserFlag(beat.flag, true)
  end
  briefingRoom.storyBeats.applyScore(beat.score)
  if beat.effect == "push_reserve_air" and briefingRoom.aircraftActivator ~= nil then
    briefingRoom.aircraftActivator.pushFromReserveQueue()
  elseif beat.effect == "identify_before_release" then
    trigger.action.setUserFlag("BR_STORY_IDENTIFY_BEFORE_RELEASE", true)
    if briefingRoom.reactive ~= nil and briefingRoom.reactive.applyIdentifyBeforeRelease ~= nil then
      briefingRoom.reactive.applyIdentifyBeforeRelease(beat)
    end
  elseif beat.effectFlag ~= nil then
    trigger.action.setUserFlag(beat.effectFlag, true)
  end
end

function briefingRoom.storyBeats.fire(beat, triggerName)
  if beat == nil or briefingRoom.storyBeats.fired[beat.id] then return false end
  if beat.trigger ~= triggerName then return false end
  if not briefingRoom.storyBeats.roll(beat) then return false end

  briefingRoom.storyBeats.fired[beat.id] = true
  briefingRoom.storyBeats.play(beat)
  return true
end

function briefingRoom.storyBeats.fireTrigger(triggerName)
  for _, beat in pairs(briefingRoom.storyBeats.beats) do
    briefingRoom.storyBeats.fire(beat, triggerName)
  end
end

function briefingRoom.storyBeats.getPlayerUnits()
  local players = {}

  if dcsExtensions ~= nil and dcsExtensions.getAllPlayers ~= nil then
    players = dcsExtensions.getAllPlayers()
  elseif dcsExtensions ~= nil and dcsExtensions.getPlayerUnit ~= nil then
    local player = dcsExtensions.getPlayerUnit()
    if player ~= nil then table.insert(players, player) end
  end

  return players
end

function briefingRoom.storyBeats.getNearestPlayerToObjective(objective)
  local nearestPlayer = nil
  local nearestDistance = nil
  local players = briefingRoom.storyBeats.getPlayerUnits()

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

function briefingRoom.storyBeats.getPlayerUnit()
  local bestObjective = nil
  for _, objective in pairs(briefingRoom.mission.objectives) do
    if objective ~= nil and objective.waypoint ~= nil and not objective.complete then
      bestObjective = objective
      break
    end
  end

  local player = briefingRoom.storyBeats.getNearestPlayerToObjective(bestObjective)
  return player
end

function briefingRoom.storyBeats.isNearObjective(beat)
  for _, objective in pairs(briefingRoom.mission.objectives) do
    if objective ~= nil and objective.waypoint ~= nil and not objective.complete then
      local _, distance = briefingRoom.storyBeats.getNearestPlayerToObjective(objective)
      if distance ~= nil and distance <= (beat.distance or 50000) then
        return true
      end
    end
  end

  return false
end

function briefingRoom.storyBeats.isPlayerBelowFuel(beat)
  local player = briefingRoom.storyBeats.getPlayerUnit()
  if player == nil or player.getFuel == nil then return false end

  return player:getFuel() <= (beat.fuel or 0.2)
end

function briefingRoom.storyBeats.isPlayerBelowAltitude(beat)
  local player = briefingRoom.storyBeats.getPlayerUnit()
  if player == nil or player.getPoint == nil then return false end

  local point = player:getPoint()
  if point == nil then return false end

  return point.y <= (beat.altitude or 1000) and briefingRoom.storyBeats.isNearObjective(beat)
end

function briefingRoom.storyBeats.update(args, time)
  if briefingRoom.mission.hasStarted then
    briefingRoom.storyBeats.fireTrigger("mission_start")
  end

  for _, beat in pairs(briefingRoom.storyBeats.beats) do
    if not briefingRoom.storyBeats.fired[beat.id] then
      if beat.trigger == "time_elapsed" and timer.getTime() >= (beat.after or 600) then
        briefingRoom.storyBeats.fire(beat, "time_elapsed")
      elseif beat.trigger == "objective_proximity" and briefingRoom.storyBeats.isNearObjective(beat) then
        briefingRoom.storyBeats.fire(beat, "objective_proximity")
      elseif beat.trigger == "fuel_below" and briefingRoom.storyBeats.isPlayerBelowFuel(beat) then
        briefingRoom.storyBeats.fire(beat, "fuel_below")
      elseif beat.trigger == "altitude_below" and briefingRoom.storyBeats.isPlayerBelowAltitude(beat) then
        briefingRoom.storyBeats.fire(beat, "altitude_below")
      end
    end
  end

  return time + 20
end

function briefingRoom.storyBeats.onEvent(event)
  if event == nil then return end

  if event.id == world.event.S_EVENT_SHOT then
    briefingRoom.storyBeats.fireTrigger("weapon_release")
    local weapon = event.weapon
    if weapon ~= nil and weapon.getDesc ~= nil then
      local desc = weapon:getDesc()
      if desc ~= nil and desc.missileCategory ~= nil then
        briefingRoom.storyBeats.fireTrigger("sam_launch")
      end
    end
  elseif event.id == world.event.S_EVENT_HIT then
    briefingRoom.storyBeats.fireTrigger("hit")
    briefingRoom.storyBeats.fireTrigger("support_damage")
    briefingRoom.storyBeats.fireTrigger("player_damage")
  elseif event.id == world.event.S_EVENT_EJECTION then
    briefingRoom.storyBeats.fireTrigger("ejection")
  elseif event.id == world.event.S_EVENT_DEAD or event.id == world.event.S_EVENT_KILL then
    briefingRoom.storyBeats.fireTrigger("kill")
  end
end

function briefingRoom.storyBeats.start()
  if briefingRoom.storyBeats.started then return end
  briefingRoom.storyBeats.started = true
  world.addEventHandler({ onEvent = briefingRoom.storyBeats.onEvent })
  timer.scheduleFunction(briefingRoom.storyBeats.update, nil, timer.getTime() + 10)
end
