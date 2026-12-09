using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class FlightControlAI_LargeFunctions
{
    #region Base AI Functions

    public static void GetAIInput(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI.ship.flightControlSystem_Large.spinShip == false & flightControlAI.ship.flightControlSystem_Large.controlLock == false)
        {
            //This adds all the default ai tags when the ship is first run
            if (flightControlAI.aiStarted == false)
            {
                AddDefaultTags(flightControlAI);
                flightControlAI.aiStarted = true;
            }

            //This clears old targets and requests new targets
            ClearTarget(flightControlAI);
            RequestTarget(flightControlAI);

            //This runs all the ai functions
            RunTags(flightControlAI);
        }
        else if (flightControlAI.ship.flightControlSystem_Large.spinShip == false & flightControlAI.ship.flightControlSystem_Large.controlLock == true)
        {
            flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
            flightControlAI.ship.flightControlSystem_Large.turnInput = 0;
            flightControlAI.ship.flightControlSystem_Large.rollInput = 0;
        }
        else
        {
            flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
            flightControlAI.ship.flightControlSystem_Large.turnInput = 0;
            flightControlAI.ship.flightControlSystem_Large.rollInput = 1;
        }
    }

    #endregion

    #region AI Tagging System

    //This adds the default ai tags
    public static void AddDefaultTags(FlightControlAI_Large flightControlAI)
    {
        AddTag(flightControlAI, "nospeed");
        AddTag(flightControlAI, "norotation");
        AddTag(flightControlAI, "large_singletarget_largeship");
        AddTag(flightControlAI, "small_multipletargets_smallship");
        AddTag(flightControlAI, "large_low");
        AddTag(flightControlAI, "small_low");
    }

    //This adds an ai tag and removes conflicting tags using the two functions below
    public static void AddTag(FlightControlAI_Large flightControlAI, string tag)
    {
        if (flightControlAI != null)
        {
            if (tag == "matchspeed" || tag == "fullspeed" || tag == "threequarterspeed" || tag == "halfspeed" || tag == "quarterspeed" || tag == "dynamicspeed" || tag == "nospeed")
            {
                RemoveSingleTag(flightControlAI, "fullspeed");
                RemoveSingleTag(flightControlAI, "threequarterspeed");
                RemoveSingleTag(flightControlAI, "halfspeed");
                RemoveSingleTag(flightControlAI, "quarterspeed");
                RemoveSingleTag(flightControlAI, "dynamicspeed");
                RemoveSingleTag(flightControlAI, "nospeed");
            }
            else if (tag == "circletarget" || tag == "movetowaypoint" || tag == "stayinrangeoftarget" || tag == "norotation")
            {
                RemoveSingleTag(flightControlAI, "movetowaypoint");
                RemoveSingleTag(flightControlAI, "stayinrangeoftarget");
                RemoveSingleTag(flightControlAI, "circletarget");
                RemoveSingleTag(flightControlAI, "norotation");
            }
            else if (tag == "small_singletarget_largeship" || tag == "small_singletarget_smallship" || tag == "small_singletarget_all" || tag == "small_multipletargets_largeship" || tag == "small_multipletargets_smallship" || tag == "small_multipletargets_all" || tag == "small_shiptarget" || tag == "small_noweapons")
            {
                RemoveSingleTag(flightControlAI, "small_singletarget_largeship");
                RemoveSingleTag(flightControlAI, "small_singletarget_smallship");
                RemoveSingleTag(flightControlAI, "small_singletarget_all");
                RemoveSingleTag(flightControlAI, "small_multipletargets_largeship");
                RemoveSingleTag(flightControlAI, "small_multipletargets_smallship");
                RemoveSingleTag(flightControlAI, "small_multipletargets_all");
                RemoveSingleTag(flightControlAI, "small_shiptarget");
                RemoveSingleTag(flightControlAI, "small_noweapons");
            }
            else if (tag == "large_singletarget_largeship" || tag == "large_singletarget_smallship" || tag == "large_singletarget_all" || tag == "large_multipletargets_largeship" || tag == "large_multipletargets_smallship" || tag == "large_multipletargets_all" || tag == "large_shiptarget" || tag == "large_noweapons")
            {
                RemoveSingleTag(flightControlAI, "large_singletarget_largeship");
                RemoveSingleTag(flightControlAI, "large_singletarget_smallship");
                RemoveSingleTag(flightControlAI, "large_singletarget_all");
                RemoveSingleTag(flightControlAI, "large_multipletargets_largeship");
                RemoveSingleTag(flightControlAI, "large_multipletargets_smallship");
                RemoveSingleTag(flightControlAI, "large_multipletargets_all");
                RemoveSingleTag(flightControlAI, "large_shiptarget");
                RemoveSingleTag(flightControlAI, "large_noweapons");
            }
            else if (tag == "small_low" || tag == "small_medium" || tag == "small_high" || tag == "small_veryhigh")
            {
                RemoveSingleTag(flightControlAI, "small_low");
                RemoveSingleTag(flightControlAI, "small_medium");
                RemoveSingleTag(flightControlAI, "small_high");
                RemoveSingleTag(flightControlAI, "small_veryhigh");
            }
            else if (tag == "large_low" || tag == "large_medium" || tag == "large_high" || tag == "large_veryhigh")
            {
                RemoveSingleTag(flightControlAI, "large_low");
                RemoveSingleTag(flightControlAI, "large_medium");
                RemoveSingleTag(flightControlAI, "large_high");
                RemoveSingleTag(flightControlAI, "large_veryhigh");
            }

            AddSingleTag(flightControlAI, tag);
        }
    }

    //This adds an ai tag
    public static void AddSingleTag(FlightControlAI_Large flightControlAI, string tag)
    {
        if (flightControlAI != null)
        {
            //This checks the tag list exists
            if (flightControlAI.aiTags == null)
            {
                flightControlAI.aiTags = new List<string>();
            }

            //This adds the new tag
            if (flightControlAI.aiTags != null)
            {
                flightControlAI.aiTags.Add(tag);
            }
        }
    }

    //This removes an ai tag
    public static void RemoveSingleTag(FlightControlAI_Large flightControlAI, string tag)
    {
        if (flightControlAI != null)
        {
            //This checks the tag list exists
            if (flightControlAI.aiTags == null)
            {
                flightControlAI.aiTags = new List<string>();
            }

            //This removes the designated tag
            if (flightControlAI.aiTags != null)
            {
                //This removes the tag
                for (int i = 0; i < flightControlAI.aiTags.Count; i++)
                {
                    if (flightControlAI.aiTags[i] == tag)
                    {
                        flightControlAI.aiTags.RemoveAt(i);
                        break;
                    }
                }
            }
        }
    }

    //This runs the ai tags
    public static void RunTags(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI != null)
        {
            //This checks the tag list exists
            if (flightControlAI.aiTags == null)
            {
                flightControlAI.aiTags = new List<string>();
            }

            //This runs through the ship tags and runs the appropriate functions
            if (flightControlAI.aiTags != null)
            {
                foreach (string tag in flightControlAI.aiTags.ToArray())
                {
                    if (tag == "fullspeed") //Speed control
                    {
                        FullSpeed(flightControlAI);
                    }
                    else if (tag == "threequarterspeed")
                    {
                        ThreeQuarterSpeed(flightControlAI);
                    }
                    else if (tag == "halfspeed")
                    {
                        HalfSpeed(flightControlAI);
                    }
                    else if (tag == "quarterspeed")
                    {
                        QuarterSpeed(flightControlAI);
                    }
                    else if (tag == "dynamicspeed")
                    {
                        DynamicSpeed(flightControlAI);
                    }
                    else if (tag == "nospeed")
                    {
                        NoSpeed(flightControlAI);
                    }
                    else if (tag == "movetotargetrange") //Flight patterns
                    {
                        MoveToTargetRange(flightControlAI);
                    }
                    else if (tag == "circletarget")
                    {
                        CircleTarget(flightControlAI);
                    }
                    else if (tag == "movetowaypoint")
                    {
                        MoveToWayPoint(flightControlAI);
                    }
                    else if (tag == "norotation")
                    {
                        NoRotation(flightControlAI);
                    }
                    else if (tag == "large_singletarget_largeship") //Turret control
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "large_singletarget_smallship")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "large_singletarget_all")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "large_multipletargets_largeship")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "large_multipletargets_smallship")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "large_multipletargets_all")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "large_shiptarget")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "large_noweapons")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_singletarget_largeship")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_singletarget_smallship")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_singletarget_all")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_multipletargets_largeship")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_multipletargets_smallship")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_multipletargets_all")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_shiptarget")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_noweapons")
                    {
                        TurretTargetModeSelection(flightControlAI, tag);
                    }
                    else if (tag == "small_low") //Turret accuracy
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                    else if (tag == "small_medium")
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                    else if (tag == "small_high")
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                    else if (tag == "small_veryhigh")
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                    else if (tag == "large_low")
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                    else if (tag == "large_medium")
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                    else if (tag == "large_high")
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                    else if (tag == "large_veryhigh")
                    {
                        TurretAccuracySelection(flightControlAI, tag);
                    }
                }
            }
        }
    }

    //This checks if an ai tag exists
    public static bool TagExists(FlightControlAI_Large flightControlAI, string tag)
    {
        bool exists = false;

        foreach (string tempTag in flightControlAI.aiTags.ToArray())
        {
            if (tempTag == tag)
            {
                exists = true;
                break;
            }
        }

        return exists;
    }

    #endregion

    #region AI Speed Functions

    //This sets the ship to half speed (typically used when no enemies are detected)
    public static void FullSpeed(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.thrustInput = 1;
    }

    //This sets the ship to half speed (typically used when no enemies are detected)
    public static void ThreeQuarterSpeed(FlightControlAI_Large flightControlAI)
    {
        float threeQuarterSpeed = (flightControlAI.ship.speedRating / 4f) * 3;

        if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed > threeQuarterSpeed)
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
        }
        else
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = 1;
        }
    }

    //This sets the ship to half speed (typically used when no enemies are detected)
    public static void HalfSpeed(FlightControlAI_Large flightControlAI)
    {
        float halfSpeed = (flightControlAI.ship.speedRating / 2f);

        if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed > halfSpeed)
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
        }
        else
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = 1;
        }
    }

    //This sets the ship to half speed (typically used when no enemies are detected)
    public static void QuarterSpeed(FlightControlAI_Large flightControlAI)
    {
        float quarterSpeed = (flightControlAI.ship.speedRating / 4f);

        if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed > quarterSpeed)
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
        }
        else
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = 1;
        }
    }

    //This changes the speed of the ship dynamically to allow for a fast speed and sharp turns
    public static void DynamicSpeed(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI != null)
        {
            if (TagExists(flightControlAI, "movetowaypoint"))
            {
                if (flightControlAI.ship.flightControlSystem_Large.waypointForward < 0.8f)
                {
                    if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed > 0)
                    {
                        flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
                    }
                }
                else if (flightControlAI.ship.flightControlSystem_Large.waypointForward > 0.95f)
                {
                    if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed < flightControlAI.ship.speedRating)
                    {
                        flightControlAI.ship.flightControlSystem_Large.thrustInput = 1;
                    }
                    else
                    {
                        flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
                    }
                }
                else
                {
                    flightControlAI.ship.flightControlSystem_Large.thrustInput = 0;
                }
            }
            else if (flightControlAI.ship.flightControlSystem_Large.target != null)
            {
                if (flightControlAI.ship.flightControlSystem_Large.targetDistance > 1000)
                {
                    if (flightControlAI.ship.flightControlSystem_Large.targetForward < 0.5f)
                    {
                        float halfSpeed = (flightControlAI.ship.speedRating / 2f);

                        if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed > halfSpeed)
                        {
                            flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
                        }
                        else
                        {
                            flightControlAI.ship.flightControlSystem_Large.thrustInput = 1;
                        }
                    }
                    else
                    {
                        FullSpeed(flightControlAI);
                    }
                }
                else
                {
                    MatchSpeed(flightControlAI);
                }
            }
            else
            {
                NoSpeed(flightControlAI);
            }
        }
    }

    //This sets the ship to half speed (typically used when no enemies are detected)
    public static void NoSpeed(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed > 0)
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
        }
        else
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = 0;
        }
    }

    //This sets the ship to half speed (typically used when no enemies are detected)
    public static void MatchSpeed(FlightControlAI_Large flightControlAI)
    {
        float oneThird = (flightControlAI.ship.speedRating / 3f);

        if (flightControlAI.ship.flightControlSystem_Large.thrustSpeed > flightControlAI.ship.flightControlSystem_Large.targetSpeed & flightControlAI.ship.flightControlSystem_Large.thrustSpeed > oneThird)
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = -1;
        }
        else
        {
            flightControlAI.ship.flightControlSystem_Large.thrustInput = 1;
        }
    }


    #endregion

    #region AI Weapon Control

    //This sets the targeting mode of the turret
    public static void TurretTargetModeSelection(FlightControlAI_Large flightControlAI, string tag)
    {
        LaserTurret laserTurret = flightControlAI.gameObject.GetComponent<LaserTurret>();

        if (laserTurret != null)
        {
            if (tag.Contains("large_"))
            {
                if (tag != laserTurret.largeTargetingMode)
                {
                    LaserTurretFunctions.NullifyLargeTurretTarget(laserTurret);
                    laserTurret.largeTargetingMode = tag;
                }
            }
            else if (tag.Contains("small_"))
            {
                if (tag != laserTurret.smallTargetingMode)
                {
                    LaserTurretFunctions.NullifySmallTurretTarget(laserTurret);
                    laserTurret.smallTargetingMode = tag;
                }
            }
        }
    }

    //This sets the accuracy of the turrets
    public static void TurretAccuracySelection(FlightControlAI_Large flightControlAI, string tag)
    {
        LaserTurret laserTurret = flightControlAI.gameObject.GetComponent<LaserTurret>();

        if (laserTurret != null)
        {
            if (tag.Contains("large_"))
            {
                laserTurret.largeTurretAccuracy = tag;
            }
            else if (tag.Contains("small_"))
            {
                laserTurret.smallTurretAccuracy = tag;
            }
        }
    }


    #endregion

    #region AI Flight Patterns

    //This is the basic flight pattern for attack
    public static void MoveToTargetRange(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI.ship.flightControlSystem_Large.targetDistance > 1000)
        {
            AngleTowardsTarget(flightControlAI);
        }
        else
        {
            KeepTargetOnRight(flightControlAI);
        }
    }

    //This causes the ship to fly towards it's target and then commence to circle around it
    public static void CircleTarget(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI.ship.flightControlSystem_Large.targetLargeShip != null)
        {
            //This chooses the appropriate action to take: fly toward other ship or start circling it
            if (flightControlAI.circleTargetRangeReached == false)
            {
                AngleTowardsTarget(flightControlAI);
            }
            else
            {
                KeepTargetOnRight(flightControlAI);
            }

            //This makes ship the ship circles at the right distance
            float baseDistance = flightControlAI.ship.shipLength;

            if (flightControlAI.ship.flightControlSystem_Large.targetLargeShip.shipLength > baseDistance)
            {
                baseDistance = flightControlAI.ship.flightControlSystem_Large.targetLargeShip.shipLength;
            }

            //This checks if the ship is in the range to circle the target or not
            if (flightControlAI.ship.flightControlSystem_Large.targetDistance > baseDistance * 3)
            {
                flightControlAI.circleTargetRangeReached = false;
            }
            else if (flightControlAI.ship.flightControlSystem_Large.targetDistance < baseDistance * 1.5)
            {
                flightControlAI.circleTargetRangeReached = true;
            }
        }
    }

    //This angles towards the ships waypoint
    public static void MoveToWayPoint(FlightControlAI_Large flightControlAI)
    {
        AngleTowardsWaypoint(flightControlAI);
    }

    //This prevents the ship from rotating and locks the direction forward
    public static void NoRotation(FlightControlAI_Large flightControlAI)
    {
        ResetSteeringInputs(flightControlAI);
    }

    #endregion

    #region AI Targetting

    //This checks if the ship needs to request a new target - this function is run automatically
    public static void RequestTarget(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI.ship.flightControlSystem_Large.target == null)
        {
            flightControlAI.requestingTarget = true;
        }
        else
        {
            flightControlAI.requestingTarget = false;
        }
    }

    //This clears the target if it doesn't meet certain conditions i.e. was destroyed or disabled  - this function is run automatically
    public static void ClearTarget(FlightControlAI_Large flightControlAI)
    {
        if (flightControlAI.ship.flightControlSystem_Large.target != null)
        {
            if (flightControlAI.ship.flightControlSystem_Large.target.activeSelf == false)
            {
                flightControlAI.ship.flightControlSystem_Large.target = null;
            }
            else if (flightControlAI.ship.flightControlSystem_Large.targetSmallShip != null)
            {
                if (flightControlAI.ship.flightControlSystem_Large.targetSmallShip.damageSystem != null)
                {
                    if (flightControlAI.ship.flightControlSystem_Large.targetSmallShip.damageSystem.isDisabled == true)
                    {
                        flightControlAI.ship.flightControlSystem_Large.target = null;
                    }
                } 
            }
            else if (flightControlAI.ship.flightControlSystem_Large.targetLargeShip != null)
            {
                if (flightControlAI.ship.flightControlSystem_Large.targetLargeShip.flightControlSystem_Large.isDisabled == true)
                {
                    flightControlAI.ship.flightControlSystem_Large.target = null;
                }
            }
        }
    }

    #endregion

    #region AI Steering Control

    //This angles the ship towards the target vector
    public static void AngleTowardsTarget(FlightControlAI_Large flightControlAI)
    {
        AvoidGimbalLock(flightControlAI, flightControlAI.ship.flightControlSystem_Large.targetForward);

        flightControlAI.ship.flightControlSystem_Large.dampener = 1 - Mathf.Clamp01(flightControlAI.ship.flightControlSystem_Large.targetForward);

        if (flightControlAI.ship.flightControlSystem_Large.avoidGimbalLock == false)
        {
            if (Vector3.Dot(flightControlAI.transform.up, Vector3.down) < 0)
            {
                flightControlAI.ship.flightControlSystem_Large.turnInput = flightControlAI.ship.flightControlSystem_Large.targetRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.targetUp;
            }
            else
            {
                flightControlAI.ship.flightControlSystem_Large.turnInput = -flightControlAI.ship.flightControlSystem_Large.targetRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.targetUp;
            }
        }

    }

    //This angles the ship away from the target vector
    public static void AngleAwayFromTarget(FlightControlAI_Large flightControlAI)
    {
        AvoidGimbalLock(flightControlAI, flightControlAI.ship.flightControlSystem_Large.targetForward, true);

        flightControlAI.ship.flightControlSystem_Large.dampener = (Mathf.Clamp01(flightControlAI.ship.flightControlSystem_Large.targetForward) * -1) + 1;

        if (flightControlAI.ship.flightControlSystem_Large.avoidGimbalLock == false)
        {
            if (Vector3.Dot(flightControlAI.transform.up, Vector3.down) < 0)
            {
                flightControlAI.ship.flightControlSystem_Large.turnInput = -flightControlAI.ship.flightControlSystem_Large.targetRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = flightControlAI.ship.flightControlSystem_Large.targetUp;
            }
            else
            {
                flightControlAI.ship.flightControlSystem_Large.turnInput = flightControlAI.ship.flightControlSystem_Large.targetRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.targetUp;
            }
        }
    }

    //This angles the ship towards the target vector
    public static void AngleTowardsWaypoint(FlightControlAI_Large flightControlAI)
    {
        AvoidGimbalLock(flightControlAI, flightControlAI.ship.flightControlSystem_Large.waypointForward);

        flightControlAI.ship.flightControlSystem_Large.dampener = 1 - Mathf.Clamp01(flightControlAI.ship.flightControlSystem_Large.waypointForward);

        if (flightControlAI.ship.flightControlSystem_Large.avoidGimbalLock == false)
        {
            if (Vector3.Dot(flightControlAI.transform.up, Vector3.down) < 0)
            {
                flightControlAI.ship.flightControlSystem_Large.turnInput = flightControlAI.ship.flightControlSystem_Large.waypointRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.waypointUp;
            }
            else
            {
                flightControlAI.ship.flightControlSystem_Large.turnInput = -flightControlAI.ship.flightControlSystem_Large.waypointRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.waypointUp;
            }
        }
    }

    //This angles the ship away from the target vector
    public static void AngleAwayFromWaypoint(FlightControlAI_Large flightControlAI)
    {
        AvoidGimbalLock(flightControlAI, flightControlAI.ship.flightControlSystem_Large.waypointForward, true);

        flightControlAI.ship.flightControlSystem_Large.dampener = (Mathf.Clamp01(flightControlAI.ship.flightControlSystem_Large.waypointForward) * -1) + 1;

        if (flightControlAI.ship.flightControlSystem_Large.avoidGimbalLock == false)
        {
            if (Vector3.Dot(flightControlAI.transform.up, Vector3.down) < 0)
            {
                //Right way up
                flightControlAI.ship.flightControlSystem_Large.turnInput = -flightControlAI.ship.flightControlSystem_Large.waypointRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = flightControlAI.ship.flightControlSystem_Large.waypointUp;
            }
            else
            {
                //upside down
                flightControlAI.ship.flightControlSystem_Large.turnInput = flightControlAI.ship.flightControlSystem_Large.waypointRight;
                flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.waypointUp;
            }
        }
    }

    //This angles the ship towards the target vector
    public static void KeepTargetOnRight(FlightControlAI_Large flightControlAI)
    {
        AvoidGimbalLock(flightControlAI, flightControlAI.ship.flightControlSystem_Large.targetRight);

        flightControlAI.ship.flightControlSystem_Large.dampener = 1 - Mathf.Clamp01(flightControlAI.ship.flightControlSystem_Large.targetRight);

        //Right way up
        if (Vector3.Dot(flightControlAI.transform.up, Vector3.down) < 0)
        {
            flightControlAI.ship.flightControlSystem_Large.turnInput = flightControlAI.ship.flightControlSystem_Large.targetForward;
            flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.targetUp;
        }
        else
        {
            flightControlAI.ship.flightControlSystem_Large.turnInput = -flightControlAI.ship.flightControlSystem_Large.targetForward;
            flightControlAI.ship.flightControlSystem_Large.pitchInput = -flightControlAI.ship.flightControlSystem_Large.targetUp;
        }
    }

    //This pitches the ship up
    public static void PitchUp(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.pitchInput = 1;
    }

    //This pitches the ship down
    public static void PitchDown(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.pitchInput = -1;
    }

    //This turns the ship right
    public static void TurnRight(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.turnInput = 1;
    }

    //This turns the ship Left
    public static void TurnLeft(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.turnInput = -1;
    }

    //This causes the ship to roll Right
    public static void RollRight(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.rollInput = 1;
    }

    //This causes the ship to roll left
    public static void RollLeft(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.rollInput = -1;
    }

    //This causes the ship to fly forward
    public static void FlyFoward(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
        flightControlAI.ship.flightControlSystem_Large.turnInput = 0;
    }

    //This prevents gimbal lock when the ships turn
    public static void AvoidGimbalLock(FlightControlAI_Large flightControlAI, float forward, bool reverse = false)
    {
        flightControlAI.ship.flightControlSystem_Large.avoidGimbalLock = false;

        flightControlAI.ship.flightControlSystem_Large.dampener = 1;

        if (reverse == false)
        {
            if (forward < -0.9)
            {
                flightControlAI.ship.flightControlSystem_Large.avoidGimbalLock = true;

                if (Vector3.Dot(flightControlAI.transform.up, Vector3.down) < 0)
                {
                    //Steering when ship is the right way up
                    flightControlAI.ship.flightControlSystem_Large.turnInput = 1;
                    flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
                }
                else
                {
                    //Steering when the ship is upside down
                    flightControlAI.ship.flightControlSystem_Large.turnInput = -1;
                    flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
                }
            }
        }
        else
        {
            if (forward > 0.9)
            {
                flightControlAI.ship.flightControlSystem_Large.avoidGimbalLock = true;

                if (Vector3.Dot(flightControlAI.transform.up, Vector3.down) < 0)
                {
                    //Right way up
                    flightControlAI.ship.flightControlSystem_Large.turnInput = -1;
                    flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
                }
                else
                {
                    //upside down
                    flightControlAI.ship.flightControlSystem_Large.turnInput = 1;
                    flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
                }
            }
        }
    }

    //This resets all the inputs
    public static void ResetSteeringInputs(FlightControlAI_Large flightControlAI)
    {
        flightControlAI.ship.flightControlSystem_Large.dampener = 1;
        flightControlAI.ship.flightControlSystem_Large.pitchInput = 0;
        flightControlAI.ship.flightControlSystem_Large.turnInput = 0;
        flightControlAI.ship.flightControlSystem_Large.rollInput = 0;
    }

    #endregion
}
