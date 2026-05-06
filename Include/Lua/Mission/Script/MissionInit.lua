-- ===================================================================================
-- 3.1 - MAIN BRIEFINGROOM TABLE AND CORE FUNCTIONS
-- ===================================================================================

briefingRoom.mission = {} -- Main BriefingRoom mission table
briefingRoom.mission.complete = false -- Is the mission complete?
briefingRoom.mission.coreFunctions = { }
briefingRoom.mission.hasStarted = false -- has at least one player taken off?
briefingRoom.mission.autoEnd = $ENDMISSIONAUTOMATICALLY$
briefingRoom.mission.commandEnd = $ENDMISSIONONCOMMAND$
briefingRoom.mission.MapMarkers = $SHOWMAPMARKERS$
briefingRoom.mission.objectiveDropDistanceMeters = $DROPOFFDISTANCEMETERS$
briefingRoom.mission.objectiveFollowUps = {}
briefingRoom.mission.state = {}

function briefingRoom.mission.coreFunctions.runObjectiveFollowUp(args, time)
  if args == nil or args.followUp == nil then return nil end
  local followUp = args.followUp

  if followUp.radioMessage ~= nil then
    briefingRoom.radioManager.play(followUp.radioMessage, followUp.radioSound or "Radio0", followUp.radioDelay or 0, nil, nil)
  end

  if followUp.activateGroupName ~= nil then
    local group = Group.getByName(followUp.activateGroupName)
    if group ~= nil then
      group:activate()
      briefingRoom.debugPrint("Activated follow-up group " .. followUp.activateGroupName)
    else
      briefingRoom.debugPrint("Failed to activate follow-up group " .. followUp.activateGroupName)
    end
  end

  if followUp.revealObjectiveIndex ~= nil then
    local objectiveIndex = followUp.revealObjectiveIndex
    local objective = briefingRoom.mission.objectives[objectiveIndex]
    if objective ~= nil and objective.progressionHiddenBrief then
      objective.progressionHiddenBrief = false
      briefingRoom.f10MenuCommands.activateObjective(objectiveIndex)
    end
  end

  return nil
end

function briefingRoom.mission.coreFunctions.scheduleObjectiveFollowUps(index, failed)
  local followUps = briefingRoom.mission.objectiveFollowUps[index]
  if followUps == nil then return end

  for k,followUp in pairs(followUps) do
    if not followUp.fired and (followUp.failed == nil or followUp.failed == failed) then
      followUp.fired = true
      local delay = followUp.delay
      if delay == nil then
        delay = math.random(followUp.delayMin or 60, followUp.delayMax or 180)
      end
      timer.scheduleFunction(
        briefingRoom.mission.coreFunctions.runObjectiveFollowUp,
        { objectiveIndex = index, followUp = followUp },
        timer.getTime() + delay)
    end
  end
end

function briefingRoom.mission.coreFunctions.calculateScore()
  local primaryTotal = 0
  local primaryComplete = 0
  local secondaryTotal = 0
  local secondaryComplete = 0

  for k,v in pairs(briefingRoom.mission.objectives) do
    if v.isSecondary then
      secondaryTotal = secondaryTotal + 1
      if v.complete and not v.failed then
        secondaryComplete = secondaryComplete + 1
      end
    else
      primaryTotal = primaryTotal + 1
      if v.complete and not v.failed then
        primaryComplete = primaryComplete + 1
      end
    end
  end

  local primaryScore = primaryTotal > 0 and math.floor((primaryComplete / primaryTotal) * 70) or 70
  local secondaryScore = secondaryTotal > 0 and math.floor((secondaryComplete / secondaryTotal) * 30) or 30
  return primaryScore + secondaryScore, primaryComplete, primaryTotal, secondaryComplete, secondaryTotal
end

-- Marks objective with index index as complete, and completes the mission itself if all objectives are complete
function briefingRoom.mission.coreFunctions.completeObjective(index, failed)
  failed = failed or false
  local revealObjective = 0
  if briefingRoom.mission.complete then return end -- mission already complete
  if briefingRoom.mission.objectives[index].complete and briefingRoom.mission.objectives[index].failed == failed then return end -- objective already complete with same fail state

  local objName = briefingRoom.mission.objectives[index].name
  briefingRoom.debugPrint("Objective "..objName.." marked as "..(failed and "failed" or"complete"))
  briefingRoom.mission.objectives[index].complete = true
  briefingRoom.mission.objectives[index].failed = failed
  briefingRoom.mission.state.last_completed_objective = objName
  briefingRoom.mission.state.last_completed_objective_index = index
  briefingRoom.mission.coreFunctions.scheduleObjectiveFollowUps(index, failed)
  briefingRoom.aircraftActivator.pushFromReserveQueue() -- activate next batch of aircraft (so more CAP will pop up)
  for k,objective in pairs(briefingRoom.mission.objectives) do
    if objective ~= nil and objective.progressionHidden and briefingRoom.mission.coreFunctions.assesCondition(objective.progressionCondition) then
      local acGroup = Group.getByName(objective.groupName) -- get the group
      if acGroup ~= nil then -- activate the group, if it exists
        acGroup:activate()
        local Start = {
          id = 'Start',
          params = {
          }
        }
        acGroup:getController():setCommand(Start)
        briefingRoom.debugPrint("Activating objective group "..acGroup:getName())
        objective.progressionHidden = false
      else
        briefingRoom.debugPrint("Failed to activate objective group "..objective.name)
      end
      if objective ~= nil and objective.progressionHiddenBrief then
        objective.progressionHiddenBrief = false
        briefingRoom.f10MenuCommands.activateObjective(k)
        if objective.waypoint ~= nil and briefingRoom.mission.MapMarkers then
          local vec3pos = dcsExtensions.toVec3(objective.waypoint)
          trigger.action.textToAll(briefingRoom.playerCoalition, k * 100 , vec3pos,{0, 0, 0, .53} , {1, 1, 1, .53} , 15, true , objective.name)
        end
        revealObjective = revealObjective + 1
      end
    end
  end
  

  -- Remove objective menu from the F10 menu
  if briefingRoom.f10Menu.objectives[index] ~= nil then
    missionCommands.removeItemForCoalition(briefingRoom.playerCoalition, briefingRoom.f10Menu.objectives[index])
    briefingRoom.f10Menu.objectives[index] = nil
  end

  -- Add a little delay before playing the "mission/objective complete" sounds to make sure all "target destroyed", "target photographed", etc. sounds are done playing
  local primaryCompleteCount = 0
  local primaryCount = 0
  local victoryAnyComplete = false
  for k,v in pairs(briefingRoom.mission.objectives) do
    if not v.isSecondary then
      primaryCount = primaryCount + 1
      if v.complete then
        primaryCompleteCount = primaryCompleteCount + 1
      end
    end
    if not v.isSecondary and v.complete and not v.failed and v.victoryAny then
      victoryAnyComplete = true
    end
  end
  local missionOver = victoryAnyComplete or primaryCompleteCount >= primaryCount
  -- Debug missions called complete early
  if briefingRoom.printDebugMessages then
    briefingRoom.debugPrint("Primary Objective Completion state: "..tostring(primaryCompleteCount).."/"..tostring(primaryCount).."=".. tostring(missionOver))
  end
  -- End Debug
  if missionOver then
    briefingRoom.debugPrint("Mission marked as complete")
    briefingRoom.mission.complete = true
    local hasFailed = false

    for k,v in pairs(briefingRoom.mission.objectives) do
      if not v.isSecondary and v.failed then
        hasFailed = true
      end
    end

    local score, primaryComplete, primaryTotal, secondaryComplete, secondaryTotal = briefingRoom.mission.coreFunctions.calculateScore()
    briefingRoom.mission.state.score = score
    trigger.action.setUserFlag("BR_MISSION_SCORE", score)
    briefingRoom.radioManager.play("$LANG_COMMAND$: "..(hasFailed and "$LANG_MISSIONCOMPLETEWITHFAILURES$" or "$LANG_MISSIONCOMPLETE$"), (hasFailed and  "RadioHQMissionFailed" or "RadioHQMissionComplete"), math.random(6, 8))
    briefingRoom.radioManager.play("$LANG_COMMAND$: $LANG_MISSIONSCORE$: "..tostring(score).."/100 ($LANG_PRIMARYOBJECTIVES$: "..tostring(primaryComplete).."/"..tostring(primaryTotal)..", $LANG_SECONDARYOBJECTIVES$: "..tostring(secondaryComplete).."/"..tostring(secondaryTotal)..")", "Radio0", math.random(10, 12))
    trigger.action.setUserFlag("BR_MISSION_COMPLETE", true) -- Mark the mission complete internally, so campaigns can move to the next mission
    if briefingRoom.mission.autoEnd then
      trigger.action.setUserFlag("BR_END_MISSION", true) -- Set off end mission trigger
    end
    if briefingRoom.mission.commandEnd then
      missionCommands.addCommandForCoalition(briefingRoom.playerCoalition, "$LANG_ENDMISSION$", nil, briefingRoom.f10MenuCommands.endMission, nil)
    end
  elseif not briefingRoom.mission.hasStarted then
    briefingRoom.radioManager.play("$LANG_AUTOCOMPLETEOBJECTIVE$", "Radio0", math.random(6, 8))
  else
    briefingRoom.radioManager.play("$LANG_COMMAND$: "..(failed and "$LANG_FAILEDOBJECTIVE$" or "$LANG_COMPLETEOBJECTIVE$"), (failed and "RadioHQObjectiveFailed" or "RadioHQObjectiveComplete"), math.random(6, 8))
    if revealObjective > 0 then 
      local time =  math.random(12, 15)
      for j = 1, revealObjective, 1 do
        if j > 1 then
          time = time + 4
        end
        briefingRoom.radioManager.play("$LANG_COMMAND$: $LANG_NEWOBJECTIVE$: "..briefingRoom.mission.objectives[index + j].task, "RadioHQNewObjective", time)
      end
    end
  end
end

function briefingRoom.mission.coreFunctions.assesCondition(condition)
    if condition == nil then return true end -- better to have a objective activate than not
    briefingRoom.debugPrint("Assessing raw condition: "..condition)
    local parsedCondition = string.gsub(condition, "(%d+)", "briefingRoom.mission.objectives[%1].complete == true")
    briefingRoom.debugPrint("Assessing parsed condition: "..parsedCondition)
    local f,err=loadstring("return "..parsedCondition)
    if f then
        return f()
    else
        briefingRoom.debugPrint("Condition Parsing Error: "..err)
        return true -- better to have a objective activate than not
    end
end

-- Begins the mission (called when the first player takes off)
function briefingRoom.mission.coreFunctions.beginMission()
  if briefingRoom.mission.hasStarted then return end -- mission has already started, do nothing

  briefingRoom.debugPrint("Mission has started")

  -- enable the aircraft activator and start spawning aircraft
  briefingRoom.mission.hasStarted = true
  timer.scheduleFunction(briefingRoom.aircraftActivator.update, nil, timer.getTime() + briefingRoom.aircraftActivator.getRandomInterval())
end
