using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AvoidCollisionsFunctions
{
    //Starts avoid collision running
    public static void RunAvoidCollision()
    {
        Scene scene = SceneFunctions.GetScene();
        scene.runAvoidCollision = true;
    }

    //Stops avoid collision running
    public static void StopAvoidCollision()
    {
        Scene scene = SceneFunctions.GetScene();
        scene.runAvoidCollision = false;
    }

    //The main function that calls the other two functions
    public static void AvoidCollision(Scene scene)
    {
        if (scene != null & Time.time > scene.loadTime + 10 & scene.runAvoidCollision == true)
        {
            if (scene.objectPool != null)
            {
                if (scene.avoidSmallObjectsRunning == false)
                {
                    Task a = new Task(AvoidSmallObjects(scene));
                }

                if (scene.avoidLargeObjectsRunning == false)
                {
                    Task a = new Task(AvoidLargeObjects(scene));
                }

            }
        }      
    }

    //This avoids collisions between small ships and also checks whether the ship need to evade b/c of laser damage
    public static IEnumerator AvoidSmallObjects(Scene scene)
    {
        scene.avoidSmallObjectsRunning = true;

        foreach (GameObject shipA in scene.objectPool.ToArray())
        {
            if (shipA != null)
            {
                if (shipA.activeSelf == true & shipA.GetComponent<FlightControlSystem_Small>() != null)
                {
                    foreach (GameObject shipB in scene.objectPool.ToArray())
                    {
                        if (shipA != null & shipB != null)
                        {
                            if (shipB.activeSelf == true & shipB.GetComponent<FlightControlSystem_Small>() != null & shipB != shipA)
                            {
                                //This checks if two ships need to avoid a collision
                                FlightControlSystem_Small smallShipA = shipA.GetComponent<FlightControlSystem_Small>();
                                FlightControlSystem_Small smallShipB = shipB.GetComponent<FlightControlSystem_Small>();

                                Vector3 shipATargetPosition = shipB.transform.position - shipA.transform.position;
                                float shipAForward = Vector3.Dot(shipA.transform.forward, shipATargetPosition.normalized);
                                float shipARight = Vector3.Dot(shipA.transform.right, shipATargetPosition.normalized);
                                float shipAUp = Vector3.Dot(shipA.transform.up, shipATargetPosition.normalized);

                                Vector3 shipBTargetPosition = shipA.transform.position - shipB.transform.position;
                                float shipBForward = Vector3.Dot(shipB.transform.forward, shipBTargetPosition.normalized);
                                float shipBRight = Vector3.Dot(shipB.transform.right, shipBTargetPosition.normalized);
                                float shipBUp = Vector3.Dot(shipB.transform.up, shipBTargetPosition.normalized);

                                float distance = Vector3.Distance(shipB.transform.position, shipA.transform.position);

                                int direction = 0;
                                bool avoidCollisionA = false;
                                bool avoidCollisionB = false;

                                if (distance < 500 & shipAForward > 0.8f & shipBForward > 0.8f || distance < 200 & shipAForward > 0.5f & shipBForward > 0.5f || shipAForward > 0.25f & shipBForward > 0.25f & distance < 100)
                                {
                                    avoidCollisionA = true;
                                    avoidCollisionB = true;
                                }

                                if (distance < 15 & shipAForward > 0.8f)
                                {
                                    avoidCollisionA = true;
                                }

                                if (distance < 15 & shipBForward > 0.8f)
                                {
                                    avoidCollisionB = true;
                                }

                                if (avoidCollisionA == true & smallShipA.ship.flightControlAI_Small.aiEvade == false)
                                {
                                    direction = 0; //Right = 0, Left = 1, Up = 2, Down, 3, RollRight 4, RollLeft 5, Fly Forward = 6 
                                    if (shipARight > 0) { direction = 1; } else { direction = 0; }
                                    if (shipAUp > 0) { direction = 3; } else { direction = 2; }

                                    if (smallShipA.ship.isAI == true)
                                    {
                                        Task a = new Task(FlightControlAI_SmallFunctions.Evade(smallShipA.ship, 2, "avoidCollision", direction));
                                    }
                                }

                                if (avoidCollisionB == true & smallShipB.ship.flightControlAI_Small.aiEvade == false)
                                {
                                    direction = 0; //Right = 0, Left = 1, Up = 2, Down, 3, RollRight 4, RollLeft 5, Fly Forward = 6 
                                    if (shipBRight > 0) { direction = 1; } else { direction = 0; }
                                    if (shipBUp > 0) { direction = 3; } else { direction = 2; }

                                    if (smallShipB.ship.flightControlAI_Small.aiEvade == false & smallShipB.ship.isAI == true)
                                    {
                                        Task b = new Task(FlightControlAI_SmallFunctions.Evade(smallShipB.ship, 2, "avoidCollision", direction));
                                    }
                                }

                                //This checks if the ship needs to evade enemy fire
                                float healthTotalA = smallShipA.ship.energyManagementSystem.shieldLevel + smallShipA.ship.energyManagementSystem.hullLevel;
                                float healthTotalB = smallShipB.ship.energyManagementSystem.shieldLevel + smallShipB.ship.energyManagementSystem.hullLevel;
                                direction = Random.Range(0, 6);

                                if (smallShipA.ship.flightControlAI_Small.healthSave > healthTotalA + 10)
                                {
                                    smallShipA.ship.flightControlAI_Small.healthSave = healthTotalA;

                                    if (avoidCollisionA == false & smallShipA.ship.isAI == true)
                                    {
                                        Task a = new Task(FlightControlAI_SmallFunctions.Evade(smallShipA.ship, 2, "evadeAttack", direction));
                                    }

                                }

                                if (smallShipB.ship.flightControlAI_Small.healthSave > healthTotalB + 10)
                                {
                                    smallShipB.ship.flightControlAI_Small.healthSave = healthTotalB;

                                    if (avoidCollisionB == false & smallShipB.ship.isAI == true)
                                    {
                                        Task a = new Task(FlightControlAI_SmallFunctions.Evade(smallShipB.ship, 2, "evadeAttack", direction));
                                    }

                                }

                            }
                        }
                    }
                }

                if (scene.runAvoidCollision == false)
                {
                    break;
                }

                yield return null;
            }
        }

        scene.avoidSmallObjectsRunning = false;
    }

    //This avoids collisions between small and large and large and large
    public static IEnumerator AvoidLargeObjects(Scene scene)
    {
        scene.avoidLargeObjectsRunning = true;

        foreach (GameObject shipGO in scene.objectPool.ToArray())
        {
            if (shipGO != null)
            {
                if (shipGO.activeSelf == true)
                {
                    Vector3 forwardRaycast = shipGO.transform.position + (shipGO.transform.forward * 10);
                    Vector3 backwardRaycast = shipGO.transform.position + (shipGO.transform.forward * -10);
                    Ship ship = shipGO.GetComponent<Ship>();

                    RaycastHit hit;
                    RaycastHit hitSave;

                    int direction = 0;

                    if (Physics.SphereCast(forwardRaycast, 50, shipGO.transform.TransformDirection(Vector3.forward), out hit, 500))
                    {
                        direction = 0;
                        hitSave = hit;

                        if (Physics.SphereCast(forwardRaycast, 50, shipGO.transform.TransformDirection(Vector3.right), out hit, 500))
                        {
                            direction = 1;
                            hitSave = hit;

                            if (Physics.SphereCast(forwardRaycast, 50, shipGO.transform.TransformDirection(Vector3.left), out hit, 500))
                            {
                                direction = 2;
                                hitSave = hit;

                                if (Physics.SphereCast(forwardRaycast, 50, shipGO.transform.TransformDirection(Vector3.up), out hit, 500))
                                {
                                    direction = 3;
                                    hitSave = hit;

                                    if (Physics.SphereCast(forwardRaycast, 50, shipGO.transform.TransformDirection(Vector3.down), out hit, 500))
                                    {
                                        direction = 1;
                                        hitSave = hit;
                                    }
                                }
                            }
                        }

                        if (hitSave.transform.GetComponentInParent<FlightControlSystem_Small>() != true & !hitSave.transform.name.Contains("planet"))
                        {
                            if (ship != null)
                            {
                                if (ship.isAI == true)
                                {
                                    Task a = new Task(FlightControlAI_SmallFunctions.Evade(ship, 2, "avoidCollision", direction));
                                }
                            }
                        }
                    }
                    else if (Physics.SphereCast(backwardRaycast, 50, shipGO.transform.TransformDirection(Vector3.back), out hit, 500) & ship != null)
                    {
                        direction = 6;

                        if (ship != null)
                        {
                            if (ship.isAI == true & hit.transform.GetComponentInParent<FlightControlSystem_Small>() != true & !hit.transform.name.Contains("planet"))
                            {
                                Task a = new Task(FlightControlAI_SmallFunctions.Evade(ship, 6, "avoidCollision", direction));
                            }
                        }
                    }

                    yield return null;
                }

                if (scene.runAvoidCollision == false)
                {
                    break;
                }
            }
        }

        yield return null;

        scene.avoidLargeObjectsRunning = false;

    }
}
