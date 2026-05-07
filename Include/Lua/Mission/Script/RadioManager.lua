-- ===================================================================================
-- 2.1 - RADIO MANAGER : plays radio messages (text and audio)
-- ===================================================================================
briefingRoom.radioManager = { } -- Main radio manager table
briefingRoom.radioManager.ANSWER_DELAY = { 4, 6 } -- Min/max time to get a answer to a radio message, in seconds
briefingRoom.radioManager.enableAudioMessages = $ENABLEAUDIORADIOMESSAGES$ -- Should audio radio messages be played?
briefingRoom.radioManager.tokens = {}
briefingRoom.radioManager.chains = {}
briefingRoom.radioManager.acknowledgements = {}
briefingRoom.radioManager.ackMenu = nil
briefingRoom.wingmanSupport = briefingRoom.wingmanSupport or {}
briefingRoom.wingmanSupport.lastMessageTime = briefingRoom.wingmanSupport.lastMessageTime or 0
briefingRoom.wingmanSupport.MESSAGE_COOLDOWN = 35

function briefingRoom.radioManager.getAnswerDelay()
  return math.randomFloat(briefingRoom.radioManager.ANSWER_DELAY[1], briefingRoom.radioManager.ANSWER_DELAY[2])
end

-- Estimates the time (in seconds) required for the player to read a message
function briefingRoom.radioManager.getReadingTime(message)
  message = message or ""
  messsage = tostring(message)

  return math.max(5.0, #message / 8.7) -- 10.7 letters per second, minimum length 3.0 seconds
end

function briefingRoom.radioManager.setToken(token, value)
  if token == nil then return end
  briefingRoom.radioManager.tokens[tostring(token)] = value
end

function briefingRoom.radioManager.getToken(token)
  if token == nil then return nil end
  local tokenName = tostring(token)

  if briefingRoom.radioManager.tokens[tokenName] ~= nil then
    return briefingRoom.radioManager.tokens[tokenName]
  end

  if briefingRoom.mission ~= nil and briefingRoom.mission.state ~= nil then
    return briefingRoom.mission.state[tokenName]
  end

  return nil
end

function briefingRoom.radioManager.interpolate(message, tokens)
  if message == nil then return nil end
  local tokenSource = tokens or {}

  return tostring(message):gsub("{([%w_]+)}", function(token)
    local value = tokenSource[token]
    if value == nil then
      value = briefingRoom.radioManager.getToken(token)
    end
    if value == nil then
      return "{" .. token .. "}"
    end
    return tostring(value)
  end)
end

function briefingRoom.radioManager.play(message, oggFile, delay, functionToRun, functionParameters)
  delay = delay or 0
  local argsTable = { ["message"] = message, ["oggFile"] = oggFile, ["functionToRun"] = functionToRun, ["functionParameters"] = functionParameters }

  if delay > 0 then -- a delay was provided, schedule the radio message
    timer.scheduleFunction(briefingRoom.radioManager.doRadioMessage, argsTable, timer.getTime() + delay)
  else -- no delay, play the message at once
    briefingRoom.radioManager.doRadioMessage(argsTable, nil)
  end
end

function briefingRoom.radioManager.doRadioMessage(args, time)
  if args.message ~= nil then -- a message was provided, print it
    args.message = briefingRoom.radioManager.interpolate(args.message, args.tokens)
    local duration = briefingRoom.radioManager.getReadingTime(args.message)
    trigger.action.outTextForCoalition(briefingRoom.playerCoalition, args.message, duration, false)
  end

  if args.oggFile ~= nil and briefingRoom.radioManager.enableAudioMessages then -- a sound was provided and radio sounds are enabled, play it
    trigger.action.outSoundForCoalition(briefingRoom.playerCoalition, "resources/ogg/"..args.oggFile..".ogg")
  else -- else play the default sound
    trigger.action.outSoundForCoalition(briefingRoom.playerCoalition, "resources/ogg/Radio0.ogg")
  end

  if args.functionToRun ~= nil then -- a function was provided, run it
    args.functionToRun(args.functionParameters)
  end

  return nil -- disable scheduling, if any
end

function briefingRoom.radioManager.ensureAcknowledgementMenu()
  if briefingRoom.radioManager.ackMenu ~= nil then return briefingRoom.radioManager.ackMenu end
  if missionCommands == nil or briefingRoom.f10Menu == nil or briefingRoom.f10Menu.missionMenu == nil then return nil end

  briefingRoom.radioManager.ackMenu = missionCommands.addSubMenuForCoalition(
    briefingRoom.playerCoalition,
    "$LANG_RADIOACKNOWLEDGEMENTS$",
    briefingRoom.f10Menu.missionMenu)

  return briefingRoom.radioManager.ackMenu
end

function briefingRoom.radioManager.removeAcknowledgementCommand(pending)
  if pending ~= nil and pending.commandPath ~= nil and missionCommands ~= nil then
    missionCommands.removeItemForCoalition(briefingRoom.playerCoalition, pending.commandPath)
    pending.commandPath = nil
  end
end

function briefingRoom.radioManager.acknowledge(id, source)
  local pending = briefingRoom.radioManager.acknowledgements[id]
  if pending == nil then return end

  briefingRoom.radioManager.removeAcknowledgementCommand(pending)
  briefingRoom.radioManager.acknowledgements[id] = nil

  if pending.flagName ~= nil then
    trigger.action.setUserFlag(pending.flagName, true)
  end

  if pending.response ~= nil then
    briefingRoom.radioManager.play(pending.response, pending.responseSound or "RadioPilotMissionStatus", 0)
  end

  local state = briefingRoom.radioManager.chains[id]
  if state ~= nil then
    state.index = pending.nextIndex or (state.index + 1)
    briefingRoom.radioManager.scheduleChainStep(id, pending.nextDelay or 1)
  end
end

function briefingRoom.radioManager.checkAcknowledgement(args, time)
  local pending = briefingRoom.radioManager.acknowledgements[args.id]
  if pending == nil then return nil end

  if pending.userFlag ~= nil and trigger.misc.getUserFlag(pending.userFlag) == 1 then
    briefingRoom.radioManager.acknowledge(args.id, "flag")
    return nil
  end

  if pending.expiresAt ~= nil and timer.getTime() >= pending.expiresAt then
    briefingRoom.radioManager.acknowledge(args.id, "timeout")
    return nil
  end

  return time + 2
end

function briefingRoom.radioManager.scheduleChainStep(id, delay)
  timer.scheduleFunction(
    briefingRoom.radioManager.playChainStep,
    { id = id },
    timer.getTime() + (delay or 0))
end

function briefingRoom.radioManager.playChainStep(args, time)
  local state = briefingRoom.radioManager.chains[args.id]
  if state == nil then return nil end

  local step = state.steps[state.index]
  if step == nil then
    briefingRoom.radioManager.chains[args.id] = nil
    return nil
  end

  if step.acknowledge then
    local menu = briefingRoom.radioManager.ensureAcknowledgementMenu()
    local pending = {
      flagName = step.flagName,
      response = step.response or "$LANG_RADIOACKNOWLEDGED$",
      responseSound = step.responseSound,
      userFlag = step.userFlag,
      nextDelay = step.nextDelay,
      nextIndex = state.index + 1,
      expiresAt = step.timeout ~= nil and (timer.getTime() + step.timeout) or nil
    }

    briefingRoom.radioManager.acknowledgements[args.id] = pending
    if step.prompt ~= nil then
      briefingRoom.radioManager.play(step.prompt, step.sound or "RadioHQNewObjective", step.delay or 0)
    end

    if menu ~= nil then
      pending.commandPath = missionCommands.addCommandForCoalition(
        briefingRoom.playerCoalition,
        step.commandText or "$LANG_RADIOACKNOWLEDGE$",
        menu,
        briefingRoom.radioManager.acknowledge,
        args.id)
    end

    timer.scheduleFunction(briefingRoom.radioManager.checkAcknowledgement, { id = args.id }, timer.getTime() + 2)
    return nil
  end

  if step.flagName ~= nil then
    trigger.action.setUserFlag(step.flagName, step.flagValue or true)
  end

  if step.score ~= nil then
    briefingRoom.mission = briefingRoom.mission or {}
    briefingRoom.mission.state = briefingRoom.mission.state or {}
    local current = briefingRoom.mission.state.storyScoreAdjustment or 0
    briefingRoom.mission.state.storyScoreAdjustment = current + step.score
    trigger.action.setUserFlag("BR_STORY_SCORE_ADJUSTMENT", briefingRoom.mission.state.storyScoreAdjustment)
  end

  if step.message ~= nil then
    local delay = step.delay or 0
    briefingRoom.radioManager.play(step.message, step.sound or "Radio0", delay)
    local readingTime = briefingRoom.radioManager.getReadingTime(step.message)
    state.index = state.index + 1
    briefingRoom.radioManager.scheduleChainStep(args.id, delay + readingTime + (step.nextDelay or 1))
    return nil
  end

  state.index = state.index + 1
  briefingRoom.radioManager.scheduleChainStep(args.id, step.nextDelay or 1)
  return nil
end

function briefingRoom.radioManager.playChain(id, steps, delay)
  if id == nil or steps == nil then return end

  briefingRoom.radioManager.chains[id] = {
    steps = steps,
    index = 1
  }
  briefingRoom.radioManager.scheduleChainStep(id, delay or 0)
end

function briefingRoom.wingmanSupport.debug(message)
  if briefingRoom.debugPrint ~= nil then
    briefingRoom.debugPrint("Wingman support: " .. tostring(message))
  end
end

function briefingRoom.wingmanSupport.getPlayerUnits()
  if dcsExtensions ~= nil and dcsExtensions.getAllPlayers ~= nil then
    return dcsExtensions.getAllPlayers()
  end

  if dcsExtensions ~= nil and dcsExtensions.getPlayerUnit ~= nil then
    local player = dcsExtensions.getPlayerUnit()
    if player ~= nil then return { player } end
  end

  return {}
end

function briefingRoom.wingmanSupport.addGroup(groups, group)
  if group == nil or group.getName == nil then return end
  groups[group:getName()] = group
end

function briefingRoom.wingmanSupport.getPlayerGroups()
  local groups = {}
  for _, player in pairs(briefingRoom.wingmanSupport.getPlayerUnits()) do
    if player ~= nil and player.getGroup ~= nil then
      briefingRoom.wingmanSupport.addGroup(groups, player:getGroup())
    end
  end

  return groups
end

function briefingRoom.wingmanSupport.groupHasAiWingmen(group)
  if group == nil or group.getUnits == nil then return false end

  local hasPlayer = false
  local hasAiWingman = false
  for _, unit in pairs(group:getUnits() or {}) do
    if unit ~= nil and (unit.getLife == nil or unit:getLife() > 0) then
      if unit.getPlayerName ~= nil and unit:getPlayerName() ~= nil then
        hasPlayer = true
      else
        hasAiWingman = true
      end
    end
  end

  return hasPlayer and hasAiWingman
end

function briefingRoom.wingmanSupport.hasAiWingmen()
  for _, group in pairs(briefingRoom.wingmanSupport.getPlayerGroups()) do
    if briefingRoom.wingmanSupport.groupHasAiWingmen(group) then return true end
  end

  return false
end

function briefingRoom.wingmanSupport.getAirOptionValue(optionValues, names, fallback)
  if optionValues ~= nil then
    for _, name in pairs(names) do
      if optionValues[name] ~= nil then return optionValues[name] end
    end
  end

  return fallback
end

function briefingRoom.wingmanSupport.setAirOption(controller, optionId, value)
  if controller == nil or optionId == nil or value == nil then return false end

  local ok = pcall(function() controller:setOption(optionId, value) end)
  return ok
end

function briefingRoom.wingmanSupport.applyGroupPosture(group, posture)
  if group == nil or group.getController == nil then return false end
  if AI == nil or AI.Option == nil or AI.Option.Air == nil then return false end
  if not briefingRoom.wingmanSupport.groupHasAiWingmen(group) then return false end

  local controller = group:getController()
  if controller == nil then return false end

  local ids = AI.Option.Air.id or {}
  local values = AI.Option.Air.val or {}
  local roeValues = values.ROE or {}
  local reactionValues = values.REACTION_ON_THREAT or {}
  local radarValues = values.RADAR_USING or {}
  local ecmValues = values.ECM_USING or {}

  local openFire = briefingRoom.wingmanSupport.getAirOptionValue(roeValues, { "OPEN_FIRE", "WEAPON_FREE" }, 2)
  local returnFire = briefingRoom.wingmanSupport.getAirOptionValue(roeValues, { "RETURN_FIRE", "OPEN_FIRE_WEAPON_FREE" }, 3)
  local holdFire = briefingRoom.wingmanSupport.getAirOptionValue(roeValues, { "WEAPON_HOLD" }, 4)
  local engageThreat = briefingRoom.wingmanSupport.getAirOptionValue(reactionValues, { "EVADE_FIRE_AND_ATTACK", "EVADE_FIRE", "PASSIVE_DEFENCE" }, 2)
  local evade = briefingRoom.wingmanSupport.getAirOptionValue(reactionValues, { "EVADE_FIRE", "PASSIVE_DEFENCE" }, 2)
  local radarForAttack = briefingRoom.wingmanSupport.getAirOptionValue(radarValues, { "FOR_ATTACK_ONLY", "FOR_CONTINUOUS_SEARCH" }, 1)
  local radarNever = briefingRoom.wingmanSupport.getAirOptionValue(radarValues, { "NEVER" }, 0)
  local ecmAlways = briefingRoom.wingmanSupport.getAirOptionValue(ecmValues, { "ALWAYS_USE", "USE_IF_DETECTED_LOCK_BY_RADAR" }, 2)

  if posture == "cover" or posture == "engage" then
    briefingRoom.wingmanSupport.setAirOption(controller, ids.ROE or 0, openFire)
    briefingRoom.wingmanSupport.setAirOption(controller, ids.REACTION_ON_THREAT or 1, engageThreat)
    briefingRoom.wingmanSupport.setAirOption(controller, ids.RADAR_USING or 3, radarForAttack)
  elseif posture == "defend" or posture == "escort" then
    briefingRoom.wingmanSupport.setAirOption(controller, ids.ROE or 0, returnFire)
    briefingRoom.wingmanSupport.setAirOption(controller, ids.REACTION_ON_THREAT or 1, evade)
    briefingRoom.wingmanSupport.setAirOption(controller, ids.ECM_USING, ecmAlways)
  elseif posture == "hold" or posture == "identify" then
    briefingRoom.wingmanSupport.setAirOption(controller, ids.ROE or 0, holdFire)
    briefingRoom.wingmanSupport.setAirOption(controller, ids.REACTION_ON_THREAT or 1, evade)
    briefingRoom.wingmanSupport.setAirOption(controller, ids.RADAR_USING or 3, radarNever)
  else
    briefingRoom.wingmanSupport.setAirOption(controller, ids.REACTION_ON_THREAT or 1, evade)
  end

  briefingRoom.wingmanSupport.debug("Applied " .. tostring(posture) .. " posture to " .. group:getName())
  return true
end

function briefingRoom.wingmanSupport.applyPosture(posture)
  local applied = false
  for _, group in pairs(briefingRoom.wingmanSupport.getPlayerGroups()) do
    if briefingRoom.wingmanSupport.applyGroupPosture(group, posture) then
      applied = true
    end
  end

  return applied
end

function briefingRoom.wingmanSupport.react(message, posture, delay, flagName)
  if not briefingRoom.wingmanSupport.hasAiWingmen() then return false end

  briefingRoom.wingmanSupport.applyPosture(posture or "defend")
  if flagName ~= nil then
    trigger.action.setUserFlag(flagName, true)
  end

  local now = timer.getTime()
  if message ~= nil and now - briefingRoom.wingmanSupport.lastMessageTime >= briefingRoom.wingmanSupport.MESSAGE_COOLDOWN then
    briefingRoom.wingmanSupport.lastMessageTime = now
    briefingRoom.radioManager.play(message, "RadioPilotMissionStatus", delay or briefingRoom.radioManager.getAnswerDelay())
  end

  return true
end
