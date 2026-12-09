using Cinemachine.Utility;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public static class FlightControlSystem_LargeFunctions
{
    #region start functions

    //This prepares the ship by loading lod and colliders (if not already loaded)
    public static void PrepareShip(FlightControlSystem_Large flightControl)
    {
        if (flightControl.ship.loaded == false)
        {
            flightControl.shipRigidbody = GameObjectUtils.AddRigidbody(flightControl.gameObject, 100f, 9f, 7.5f);
            flightControl.shipRigidbody.isKinematic = true;
            GameObjectUtils.AddMeshColliders(flightControl.gameObject, false);
            flightControl.colliders = flightControl.GetComponentsInChildren<MeshCollider>();
            flightControl.castPoint = flightControl.gameObject.transform.Find("castPoint");

            //This generates a cast point if none exists on the ship prefab
            if (flightControl.castPoint == null)
            {
                GameObject castPoint = new GameObject();
                castPoint.transform.SetParent(flightControl.transform);
                castPoint.name = "castPoint";
                castPoint.transform.localPosition = new Vector3(0, 0, flightControl.ship.shipLength);
            }

            flightControl.explosionPoints = GameObjectUtils.FindAllChildTransformsContaining(flightControl.gameObject.transform, "explosionPoint");
            CreateWaypoint(flightControl);
            DockingFunctions.AddDockingPointsLargeShip(flightControl.ship);

            flightControl.ship.loaded = true;
        }
    }

    //This creates the ship waypoint
    public static void CreateWaypoint(FlightControlSystem_Large flightControl)
    {
        if (flightControl.waypoint == null)
        {
            Scene scene = SceneFunctions.GetScene();
            flightControl.waypoint = new GameObject();
            flightControl.waypoint.name = "waypoint_" + flightControl.name;
            flightControl.waypoint.transform.SetParent(scene.transform);
        }
    }

    #endregion

    #region ship movement

    //This calculates the thrust speed of the ship
    public static void CalculateThrustSpeed(FlightControlSystem_Large flightControl)
    {
        //This calculates the normal accleration and speed rating
        float acclerationAmount = (0.5f / 100f) * flightControl.ship.accelerationRating;

        //This controls the throttle of the ship, and prevents it going above the speed rating or below zero
        if (flightControl.ship.speedRating != 0)
        {
            if (flightControl.thrustInput > 0 & flightControl.thrustSpeed < flightControl.ship.speedRating)
            {
                flightControl.thrustSpeed = flightControl.thrustSpeed + acclerationAmount;
            }
            if (flightControl.thrustInput < 0 & flightControl.thrustSpeed > 0)
            {
                flightControl.thrustSpeed = flightControl.thrustSpeed - acclerationAmount;
            }

            if (flightControl.thrustSpeed < 0)
            {
                flightControl.thrustSpeed = 0;
            }
        }
        else
        {
            flightControl.thrustSpeed = 0;
        }
    }

    //This calculates pitch, turn, and roll according to the speed of the vehicle
    public static void CalculatePitchTurnRollSpeeds(FlightControlSystem_Large flightControl)
    {
        flightControl.maneuvarabilityActual = flightControl.ship.maneuverabilityRating;
        
        if (flightControl.spinShip == true)
        {
            flightControl.maneuvarabilityActual = 2.5f;
        }
    }

    //This makes the ship move
    public static void MoveShip(FlightControlSystem_Large flightControl)
    {
        if (flightControl.shipRigidbody == null)
        {
            flightControl.shipRigidbody = flightControl.gameObject.GetComponent<Rigidbody>();
        }

        if (flightControl.ship.jumpingToHyperspace == false & flightControl.ship.exitingHyperspace == false & flightControl.docking == false & flightControl.systemsLevel > 0)
        {
            if (flightControl.thrustSpeed > 0f)
            {
                flightControl.gameObject.transform.Translate(Vector3.forward * flightControl.thrustSpeed * Time.deltaTime, Space.Self);
            }

            flightControl.dampener = Mathf.Clamp(flightControl.dampener * 10, 0, 1); //multiplies and clamps the dampener to make the movement both smooth and fast

            Vector3 eulerRates = new Vector3(flightControl.pitchInput, flightControl.turnInput, flightControl.rollInput);
            Vector3 eulerDelta = eulerRates * (Time.deltaTime * flightControl.maneuvarabilityActual * flightControl.dampener);
            flightControl.gameObject.transform.Rotate(eulerDelta, Space.Self);
        }
    }

    //Jump to Hyperspace
    public static IEnumerator JumpToHyperspace(FlightControlSystem_Large flightControl)
    {
        flightControl.ship.jumpingToHyperspace = true;

        Vector3 startPosition = flightControl.gameObject.transform.localPosition;
        Vector3 endPosition = flightControl.transform.localPosition + flightControl.gameObject.transform.forward * 30000;

        AudioFunctions.PlayAudioClip(flightControl.ship.audioManager, "hyperspace03_exit", "Explosions", flightControl.transform.position, 1, 1, 10000, 1f);

        float timeElapsed = 0;
        float lerpDuration = 1;

        while (timeElapsed < lerpDuration)
        {
            flightControl.gameObject.transform.localPosition = Vector3.Lerp(startPosition, endPosition, timeElapsed / lerpDuration);
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }

        HudFunctions.AddToMissionLog(flightControl.name.ToUpper() + " jumped to hyperspace");

        flightControl.ship.jumpingToHyperspace = false;

        DamageSystemFunctions.DeactivateShip_LargeShip(flightControl);
    }

    //Exit Hyperspace
    public static IEnumerator ExitHyperspace(FlightControlSystem_Large largeShip)
    {
        largeShip.ship.exitingHyperspace = true;

        Vector3 endPosition = largeShip.transform.localPosition + largeShip.gameObject.transform.forward * 30000;
        Vector3 startPosition = largeShip.gameObject.transform.localPosition;

        float timeElapsed = 0;
        float lerpDuration = 1;

        while (timeElapsed < lerpDuration)
        {
            largeShip.gameObject.transform.localPosition = Vector3.Lerp(startPosition, endPosition, timeElapsed / lerpDuration);
            timeElapsed += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }

        largeShip.gameObject.transform.localPosition = endPosition;

        AudioFunctions.PlayAudioClip(largeShip.ship.audioManager, "hyperspace03_exit", "Explosions", largeShip.transform.position, 1, 1, 10000, 1f);

        HudFunctions.AddToMissionLog(largeShip.name.ToUpper() + " just exited hyperspace");

        largeShip.ship.exitingHyperspace = false;
    }

    #endregion

    #region largeship task manager

    //This adds a task to the pool
    public static void AddTaskToPool(FlightControlSystem_Large flightControl, Task task)
    {
        if (flightControl.tasks == null)
        {
            flightControl.tasks = new List<Task>();
        }

        flightControl.tasks.Add(task);
    }

    //This ends all task in the ppol
    public static void EndAllTasks(FlightControlSystem_Large flightControl)
    {
        if (flightControl.tasks != null)
        {
            foreach (Task task in flightControl.tasks)
            {
                if (task != null)
                {
                    task.Stop();
                }
            }
        }
    }

    #endregion
}
