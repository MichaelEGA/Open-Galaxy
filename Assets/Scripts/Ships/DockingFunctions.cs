using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class DockingFunctions
{
    //This finds and adds the docking points to the smallship
    public static void AddDockingPointsSmallShip(SmallShip smallShip)
    {
        Transform dockingPoint = GameObjectUtils.FindFirstChildTransformContaining(smallShip.transform, "docking");
            
        if (dockingPoint != null)
        {
            smallShip.dockingPoint = dockingPoint.gameObject.AddComponent<DockingPoint>();
        }
        else
        {
            GameObject dockingPointGO = new GameObject();
            dockingPointGO.name = "dockingpoint";

            dockingPoint = dockingPointGO.transform;
            dockingPoint.SetParent(smallShip.transform);

            dockingPoint.localPosition = new Vector3(0, -(smallShip.shipLength/2), 0);

            smallShip.dockingPoint = dockingPointGO.AddComponent<DockingPoint>();
        }

    }

    //This finds and adds the docking points to the large ship
    public static void AddDockingPointsLargeShip(LargeShip largeShip)
    {
        Transform[] dockingPointTransforms = GameObjectUtils.FindAllChildTransformsContaining(largeShip.transform, "docking");

        List<DockingPoint> dockingPointGameObjects = new List<DockingPoint>();

        foreach (Transform dockingPointTransform in dockingPointTransforms)
        {
            DockingPoint dockPoint = dockingPointTransform.gameObject.AddComponent<DockingPoint>();
            dockingPointGameObjects.Add(dockPoint);

            if (dockingPointTransform.name.Contains("down"))
            {
                dockPoint.releaseDown = true;
            }
            
        }

        if (dockingPointGameObjects.Count < 1)
        {
            //This adds a small ship docking point
            GameObject dockingPointGO = new GameObject();
            dockingPointGO.name = "dockingpoint";

            Transform dockingPoint = dockingPointGO.transform;
            dockingPoint.SetParent(largeShip.transform);

            dockingPoint.localPosition = new Vector3(0, -(largeShip.shipLength/2), 0);

            DockingPoint dockPoint = dockingPointGO.AddComponent<DockingPoint>();
            dockingPointGameObjects.Add(dockPoint);

            //This adds a largeship docking point
            GameObject dockingPointlsGO = new GameObject();
            dockingPointlsGO.name = "dockingpoint_ls";

            Transform dockingPointls = dockingPointlsGO.transform;
            dockingPointls.SetParent(largeShip.transform);

            dockingPointls.localPosition = new Vector3(0, -(largeShip.shipLength / 2), 0);

            DockingPoint dockPointls = dockingPointlsGO.AddComponent<DockingPoint>();
            dockingPointGameObjects.Add(dockPointls);
        }

        largeShip.dockingPoints = dockingPointGameObjects.ToArray();
    }

    //This gets the docking point on the designated ship
    public static DockingPoint GetDockingPoint(Transform ship, Transform target = null, bool includeActive = false)
    {
        DockingPoint dockingPoint = null;

        SmallShip smallShip = ship.GetComponent<SmallShip>();
        LargeShip largeShip = ship.GetComponent<LargeShip>();

        if (smallShip != null)
        {
            smallShip.docking = true;
        }

        if (largeShip != null)
        {
            largeShip.docking = true;
        }

        if (smallShip != null)
        {
            if (smallShip.dockingPoint.isActive == false || smallShip.dockingPoint.isActive == true & includeActive == true)
            {
                dockingPoint = smallShip.dockingPoint;
            }
        }

        if (largeShip != null & target != null)
        {
            float distance = Mathf.Infinity;

            foreach (DockingPoint tempDockingPoint in largeShip.dockingPoints)
            {
                if (tempDockingPoint.isActive == false || tempDockingPoint.isActive == true & includeActive == true)
                {
                    float tempDistance = Vector3.Distance(target.transform.position, tempDockingPoint.transform.position);

                    if (tempDistance < distance)
                    {
                        dockingPoint = tempDockingPoint;
                        distance = tempDistance;
                    }
                }
            }
        }

        return dockingPoint;
    }
    
    //This gets the target docking point on the designated ship
    public static DockingPoint GetTargetDockingPoint(Transform ship, string targetShipName, bool includeActive = false)
    {
        DockingPoint dockingPoint = null;
        Scene scene = SceneFunctions.GetScene();
        bool dockingPointFound = false;

        LargeShip largeShip = ship.GetComponent<LargeShip>();

        //This searches for the docking point on a smallship
        if (largeShip == null)
        {
            foreach (SmallShip tempSmallShip in scene.smallShips)
            {
                if (tempSmallShip != null)
                {
                    if (tempSmallShip.name.Contains(targetShipName) & tempSmallShip.dockingPoint != null)
                    {
                        if (tempSmallShip.dockingPoint.isActive == false || tempSmallShip.dockingPoint.isActive == true & includeActive == true)
                        {
                            dockingPoint = tempSmallShip.dockingPoint;
                            dockingPointFound = true;
                            break;
                        }
                    }
                }
            }
        }

        //This searches for a docking point on a large ship
        if (dockingPointFound == false)
        {
            foreach (LargeShip tempLargeShip in scene.largeShips)
            {
                if (tempLargeShip != null)
                {
                    if (tempLargeShip.name.Contains(targetShipName))
                    {
                        float distance = Mathf.Infinity;

                        foreach (DockingPoint tempDockingPoint in tempLargeShip.dockingPoints)
                        {
         
                            if (tempDockingPoint != null)
                            {

                                if (tempDockingPoint.isActive == false || tempDockingPoint.isActive == true & includeActive == true)
                                {
                                    //This gets the closest docking point on the large ship
                                    float tempDistance = Vector3.Distance(tempDockingPoint.transform.position, ship.position);

                                    if (tempDistance < distance)
                                    {

                                        if (largeShip == null & !tempDockingPoint.name.Contains("ls")) //if the ship is smallship and the docking point is not a largeship docking point
                                        {
                                            distance = tempDistance;
                                            dockingPoint = tempDockingPoint;
                                        }
                                        else if (largeShip != null & tempDockingPoint.name.Contains("ls"))
                                        {
                                            distance = tempDistance;
                                            dockingPoint = tempDockingPoint;
                                        }
                                    }
                                }
                            }
                        }

                        dockingPointFound = true;
                        break;
                    }
                }
            }
        }

        return (dockingPoint);
    }

    //This intiates the docking sequence
    public static IEnumerator StartDocking(Transform ship, DockingPoint shipDockingPoint, DockingPoint targetDockingPoint, Quaternion flip, float rotationSpeed, float movementSpeed)
    {
        shipDockingPoint.isActive = true;
        targetDockingPoint.isActive = true;
        bool largeshipDockingOnly = false;
        
        SmallShip smallShip = ship.GetComponent<SmallShip>();
        LargeShip largeShip = ship.GetComponent<LargeShip>();

        SmallShip targetSmallShip = targetDockingPoint.GetComponentInParent<SmallShip>();
        LargeShip targetLargeShip = targetDockingPoint.GetComponentInParent<LargeShip>();

        if (largeShip != null & targetLargeShip != null)
        {
            largeshipDockingOnly = true;
        }

        Hud hud = GameObject.FindFirstObjectByType<Hud>();

        if (hud != null)
        {
            hud.criticalMessage = ship.name.ToUpper() + " commencing docking sequence with " + targetDockingPoint.transform.parent.name.ToUpper();
        }

        if (smallShip != null)
        {
            smallShip.docking = true;
            smallShip.thrustSpeed = 0;
            SmallShipFunctions.CloseWings(smallShip);
            smallShip.targetDockingPoint = targetDockingPoint.gameObject;
        }

        if (largeShip != null)
        {
            largeShip.docking = true;
            largeShip.thrustSpeed = 0;
            largeShip.targetDockingPoint = targetDockingPoint.gameObject;
        }

        if (targetSmallShip != null)
        {
            targetSmallShip.docking = true;
            targetSmallShip.thrustSpeed = 0;

            //This stops spinning on disabled ships so that the docking happens correctly
            if (targetSmallShip.isDisabled == true)
            {
                targetSmallShip.shipRigidbody.linearVelocity = new Vector3(0f, 0f, 0f);
                targetSmallShip.shipRigidbody.angularVelocity = new Vector3(0f, 0f, 0f);
                targetSmallShip.shipRigidbody.linearDamping = 9;
                targetSmallShip.shipRigidbody.angularDamping = 7.5f;
            }
        }

        if (targetLargeShip != null)
        {
            targetLargeShip.docking = true;
            targetLargeShip.thrustSpeed = 0;
        }

        if (ship != null & shipDockingPoint != null & shipDockingPoint.transform.IsChildOf(ship) & targetDockingPoint != null)
        {
            Scene scene = SceneFunctions.GetScene();

            Quaternion startRotation = ship.transform.localRotation;
            Quaternion endRotation = targetDockingPoint.transform.rotation * Quaternion.Inverse(Quaternion.Inverse(ship.rotation) * shipDockingPoint.transform.rotation) * flip;
            
            if (largeshipDockingOnly == true)
            {
                endRotation = targetLargeShip.transform.rotation; //This makes sure largeships are always rotated the same way as ship they are docking with
            }
            
            float timeElapsed = 0;
            float lerpDuration = rotationSpeed;

            while (timeElapsed < lerpDuration)
            {
                if (ship != null)
                {
                    ship.transform.rotation = Quaternion.Lerp(startRotation, endRotation, timeElapsed / lerpDuration);
                    timeElapsed += Time.deltaTime;
                    yield return null;
                }
                else
                {
                    break;
                }
            }

            if (ship != null)
            {
                ship.transform.rotation = endRotation;

                Vector3 startPosition = ship.localPosition;
                Vector3 tdockingPoint = scene.transform.InverseTransformPoint(targetDockingPoint.transform.position);
                Vector3 sDockingPoint = scene.transform.InverseTransformPoint(shipDockingPoint.transform.position);
                Vector3 endPosition = tdockingPoint + (ship.localPosition - sDockingPoint);

                timeElapsed = 0;
                lerpDuration = movementSpeed;

                while (timeElapsed < lerpDuration)
                {
                    if (ship != null)
                    {
                        ship.transform.localPosition = Vector3.Lerp(startPosition, endPosition, timeElapsed / lerpDuration);
                        timeElapsed += Time.deltaTime;
                        yield return new WaitForFixedUpdate();
                    }
                    else
                    {
                        break;
                    }
                }

                if (ship != null)
                {
                    ship.transform.localPosition = endPosition;

                    if (smallShip != null)
                    {
                        if (smallShip.isAI == false & smallShip.ogInput.keyboardAndMouse == false)
                        {
                            AudioFunctions.PlayAudioClip(smallShip.audioManager, "clank01", "Cockpit", smallShip.gameObject.transform.position, 0, 1, 500, 1, 100);
                            Task a = new Task(OGInputFunctions.ShakeControllerForSetTime(0.25f, 0.6f, 0.6f));
                        }
                    }

                    hud = GameObject.FindFirstObjectByType<Hud>();

                    if (hud != null)
                    {
                        hud.criticalMessage = ship.name.ToUpper() + " docked with " + targetDockingPoint.transform.parent.name.ToUpper();
                    }
                }
            }
        }
    }

    //This ends the docking sequence
    public static IEnumerator EndDocking(Transform ship, DockingPoint shipDockingPoint, DockingPoint targetDockingPoint, float speed)
    {
        SmallShip smallShip = ship.GetComponent<SmallShip>();
        LargeShip largeShip = ship.GetComponent<LargeShip>();

        SmallShip targetSmallShip = targetDockingPoint.GetComponentInParent<SmallShip>();
        LargeShip targetLargeShip = targetDockingPoint.GetComponentInParent<LargeShip>();

        Hud hud = GameObject.FindFirstObjectByType<Hud>();

        if (hud != null)
        {
            hud.criticalMessage = ship.name.ToUpper() + " commencing exit dock sequence with " + targetDockingPoint.transform.parent.name.ToUpper();
        }

        if (smallShip != null)
        {
            if (smallShip.isAI == false & smallShip.ogInput.keyboardAndMouse == false)
            {
                AudioFunctions.PlayAudioClip(smallShip.audioManager, "clank01", "Cockpit", smallShip.gameObject.transform.position, 0, 1, 500, 1, 100);
                Task a = new Task(OGInputFunctions.ShakeControllerForSetTime(0.25f, 0.6f, 0.6f));
            }
        }

        Scene scene = SceneFunctions.GetScene();
        ship.transform.SetParent(scene.transform);

        //This sets the default position to launch up
        Vector3 startPosition = ship.transform.localPosition;
        Vector3 endPosition = scene.transform.InverseTransformPoint(targetDockingPoint.transform.position) + (targetDockingPoint.transform.up * 20);

        //This modifies the positions to launch down
        if (targetDockingPoint.releaseDown == true)
        {
            startPosition = ship.transform.localPosition;
            endPosition = scene.transform.InverseTransformPoint(targetDockingPoint.transform.position) + (targetDockingPoint.transform.up * -20);
        }

        if (largeShip != null)
        {
            endPosition = scene.transform.InverseTransformPoint(targetDockingPoint.transform.position) + (targetDockingPoint.transform.right * 100);
        }

        float timeElapsed = 0;
        float lerpDuration = speed;

        while (timeElapsed < lerpDuration)
        {
            if (ship != null)
            {
                ship.localPosition = Vector3.Lerp(startPosition, endPosition, timeElapsed / lerpDuration);
                timeElapsed += Time.deltaTime;
                yield return new WaitForFixedUpdate();
            }
            else
            {
                break;
            }
        }

        if (ship != null)
        {
            ship.localPosition = endPosition;

            shipDockingPoint.isActive = false;
            targetDockingPoint.isActive = false;

            hud = GameObject.FindFirstObjectByType<Hud>();

            if (hud != null)
            {
                hud.criticalMessage = ship.name.ToUpper() + " released from dock ";
            }

            if (smallShip != null)
            {
                smallShip.docking = false;
                smallShip.thrustSpeed = 0;
                SmallShipFunctions.OpenWings(smallShip);
            }

            if (largeShip != null)
            {
                largeShip.docking = false;
                largeShip.thrustSpeed = 0;
            }

            if (targetSmallShip != null)
            {
                targetSmallShip.docking = false;
                targetSmallShip.thrustSpeed = 0;
            }

            if (targetLargeShip != null)
            {
                targetLargeShip.docking = false;
                targetLargeShip.thrustSpeed = 0;
            }
        }
    }

    //This cancels the docking if the ship has been deactivated or destroyed
    public static void CancelDocking (SmallShip smallShip = null, LargeShip largeShip = null)
    {
        if (smallShip != null)
        {
            if (smallShip.targetDockingPoint != null)
            {
                LargeShip otherLargeShip = smallShip.targetDockingPoint.GetComponentInParent<LargeShip>();

                if (otherLargeShip != null)
                {
                    otherLargeShip.docking = false;
                }

                SmallShip otherSmallShip = smallShip.targetDockingPoint.GetComponentInParent<SmallShip>();

                if (otherSmallShip  != null)
                {
                    otherSmallShip.docking = false;
                }

                DockingPoint targetDockingPoint = smallShip.targetDockingPoint.GetComponent<DockingPoint>();

                if (targetDockingPoint != null)
                {
                    targetDockingPoint.isActive = false;
                }
            }
        }
        else if (largeShip != null)
        {
            if (largeShip.targetDockingPoint != null)
            {
                LargeShip otherLargeShip = largeShip.targetDockingPoint.GetComponentInParent<LargeShip>();

                if (otherLargeShip != null)
                {
                    otherLargeShip.docking = false;
                }

                SmallShip otherSmallShip = largeShip.targetDockingPoint.GetComponentInParent<SmallShip>();

                if (otherSmallShip != null)
                {
                    otherSmallShip.docking = false;
                }

                DockingPoint targetDockingPoint = largeShip.targetDockingPoint.GetComponent<DockingPoint>();

                if (targetDockingPoint != null)
                {
                    targetDockingPoint.isActive = false;
                }
            }
        }
    }
}
