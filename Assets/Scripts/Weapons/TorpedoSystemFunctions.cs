using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class TorpedoSystemFunctions
{
    #region start functions

    //This finds all torpedo launchers on the ship
    public static void GetTorpedoTubes(TorpedoSystem torpedoSystem)
    {
        Transform tube1 = torpedoSystem.gameObject.transform.Find("missilebank01/missilebank01-01");
        Transform tube2 = torpedoSystem.gameObject.transform.Find("missilebank01/missilebank01-02");
        Transform tube3 = torpedoSystem.gameObject.transform.Find("missilebank01/missilebank01-03");
        Transform tube4 = torpedoSystem.gameObject.transform.Find("missilebank01/missilebank01-04");

        if (tube1 != null)
        {
            torpedoSystem.torpedoTube1 = tube1.gameObject;
        }

        if (tube2 != null)
        {
            torpedoSystem.torpedoTube2 = tube2.gameObject;
        }

        if (tube3 != null)
        {
            torpedoSystem.torpedoTube3 = tube3.gameObject;
        }
        else
        {
            tube3 = torpedoSystem.gameObject.transform.Find("missilebank02/missilebank02-01");

            if (tube3 != null)
            {
                torpedoSystem.torpedoTube3 = tube3.gameObject;
            }
        }

        if (tube4 != null)
        {
            torpedoSystem.torpedoTube4 = tube4.gameObject;
        }
        else
        {
            tube4 = torpedoSystem.gameObject.transform.Find("missilebank02/missilebank02-02");

            if (tube4 != null)
            {
                torpedoSystem.torpedoTube4 = tube4.gameObject;
            }
        }

        if (tube1 == null & tube2 == null & tube3 == null & tube4 == null)
        {
            torpedoSystem.hasTorpedos = false;
        }
        else
        {
            torpedoSystem.hasTorpedos = true;
        }

    }

    #endregion

    #region fire torpedo

    //This locks onto the ship
    public static void EstablishLockOn(TorpedoSystem torpedoSystem)
    {
        TargetingSystem targetingSystem = torpedoSystem.ship.targetingSystem;

        if (targetingSystem.target != null & torpedoSystem.weaponManagement.weaponType == "torpedos" & torpedoSystem.torpedoNumber > 0)
        {
            if (targetingSystem.target.activeSelf == true)
            {
                if (targetingSystem.targetForward > 0.99f & targetingSystem.targetDistance < 4000)
                {

                    if (torpedoSystem.torpedoLockingOn != true)
                    {
                        torpedoSystem.torpedoLockOnTime = Time.time + 5;
                        torpedoSystem.torpedoLockingOn = true;
                    }

                    if (torpedoSystem.torpedoLockOnTime < Time.time)
                    {
                        torpedoSystem.torpedoLockedOn = true;
                    }

                }
                else
                {
                    torpedoSystem.torpedoLockingOn = false;
                    torpedoSystem.torpedoLockedOn = false;
                }
            }
            else
            {
                torpedoSystem.torpedoLockingOn = false;
                torpedoSystem.torpedoLockedOn = false;
            }
        }
        else
        {
            torpedoSystem.torpedoLockingOn = false;
            torpedoSystem.torpedoLockedOn = false;
        }
    }

    //This causes the player to fire a torpedo
    public static void FireTorpedoPlayer(TorpedoSystem torpedoSystem)
    {
        if (torpedoSystem.weaponManagement.fireWeapon == true & torpedoSystem.ship.isAI == false)
        {
            FireTorpedo(torpedoSystem);
        }
    }

    //This fires a torpedo
    public static void FireTorpedo(TorpedoSystem torpedoSystem)
    {
        if (torpedoSystem.hasTorpedos == true & torpedoSystem.torpedoNumber > 0 & torpedoSystem.weaponManagement.weaponType == "torpedos" & torpedoSystem.torpedoPressedTime < Time.time & torpedoSystem.weaponManagement.weaponsLock == false)
        {
            float spatialBlend = 1;
            string mixer = "External";

            if (torpedoSystem.ship.isAI == false)
            {
                spatialBlend = 0;
                mixer = "Cockpit";
            }

            if (torpedoSystem.ship.ogInput == null)
            {
                torpedoSystem.ship.ogInput = OGInputFunctions.GetOGInput();
            }

            List<GameObject> torpedoTubes = new List<GameObject>();

            if (torpedoSystem.torpedoTube1 != null)
            {
                torpedoTubes.Add(torpedoSystem.torpedoTube1);
            }

            if (torpedoSystem.torpedoTube2 != null)
            {
                torpedoTubes.Add(torpedoSystem.torpedoTube2);
            }

            if (torpedoSystem.torpedoTube3 != null)
            {
                torpedoTubes.Add(torpedoSystem.torpedoTube3);
            }

            if (torpedoSystem.torpedoTube4 != null)
            {
                torpedoTubes.Add(torpedoSystem.torpedoTube4);
            }

            if (torpedoSystem.weaponManagement.weaponMode == "single")
            {
                if (torpedoSystem.torpedoCycleNumber + 1 > torpedoTubes.Count) { torpedoSystem.torpedoCycleNumber = 0; }
                Torpedo torpedo = CreateTorpedo(torpedoSystem.ship, torpedoSystem.ship.targetingSystem.target, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position);

                if (torpedo != null)
                {
                    AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, torpedo.launchAudio, mixer, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position, spatialBlend, 1, 500, 0.9f);
                }

                if (torpedoSystem.ship.isAI == false & torpedoSystem.ship.ogInput.keyboardAndMouse == false)
                {
                    Task b = new Task(OGInputFunctions.ShakeControllerForSetTime(0.1f, 0.50f, 0.50f));
                }

                torpedoSystem.torpedoCycleNumber += 1;

                torpedoSystem.torpedoNumber -= 1;

            }
            else if (torpedoSystem.weaponManagement.weaponMode == "dual")
            {
                if (torpedoSystem.torpedoCycleNumber + 1 > torpedoTubes.Count) { torpedoSystem.torpedoCycleNumber = 0; }
                Torpedo torpedo01 = CreateTorpedo(torpedoSystem.ship, torpedoSystem.ship.targetingSystem.target, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position);

                if (torpedo01 != null)
                {
                    AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, torpedo01.launchAudio, mixer, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position, spatialBlend, 1, 500, 0.9f);
                }

                torpedoSystem.torpedoCycleNumber += 1;

                if (torpedoSystem.torpedoCycleNumber + 1 > torpedoTubes.Count) { torpedoSystem.torpedoCycleNumber = 0; }
                Torpedo torpedo02 = CreateTorpedo(torpedoSystem.ship, torpedoSystem.ship.targetingSystem.target, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position);

                if (torpedo02 != null)
                {
                    AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, torpedo02.launchAudio, mixer, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position, spatialBlend, 1, 500, 0.9f);
                }

                if (torpedoSystem.ship.isAI == false & torpedoSystem.ship.ogInput.keyboardAndMouse == false)
                {
                    Task b = new Task(OGInputFunctions.ShakeControllerForSetTime(0.1f, 0.55f, 0.55f));
                }

                torpedoSystem.torpedoCycleNumber += 1;

                torpedoSystem.torpedoNumber -= 2;

            }
            else if (torpedoSystem.weaponManagement.weaponMode == "all")
            {
                if (torpedoSystem.torpedoCycleNumber + 1 > torpedoTubes.Count) { torpedoSystem.torpedoCycleNumber = 0; }
                Torpedo torpedo01 = CreateTorpedo(torpedoSystem.ship, torpedoSystem.ship.targetingSystem.target, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position);

                if (torpedo01 != null)
                {
                    AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, torpedo01.launchAudio, mixer, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position, spatialBlend, 1, 500, 0.9f);
                }

                torpedoSystem.torpedoCycleNumber += 1;

                if (torpedoSystem.torpedoCycleNumber + 1 > torpedoTubes.Count) { torpedoSystem.torpedoCycleNumber = 0; }
                Torpedo torpedo02 = CreateTorpedo(torpedoSystem.ship, torpedoSystem.ship.targetingSystem.target, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position);

                if (torpedo02 != null)
                {
                    AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, torpedo02.launchAudio, mixer, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position, spatialBlend, 1, 500, 0.9f);
                }

                torpedoSystem.torpedoCycleNumber += 1;

                if (torpedoSystem.torpedoCycleNumber + 1 > torpedoTubes.Count) { torpedoSystem.torpedoCycleNumber = 0; }
                Torpedo torpedo03 = CreateTorpedo(torpedoSystem.ship, torpedoSystem.ship.targetingSystem.target, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position);

                if (torpedo03 != null)
                {
                    AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, torpedo03.launchAudio, mixer, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position, spatialBlend, 1, 500, 0.9f);
                }

                torpedoSystem.torpedoCycleNumber += 1;

                if (torpedoSystem.torpedoCycleNumber + 1 > torpedoTubes.Count) { torpedoSystem.torpedoCycleNumber = 0; }
                Torpedo torpedo04 = CreateTorpedo(torpedoSystem.ship, torpedoSystem.ship.targetingSystem.target, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position);

                if (torpedo04 != null)
                {
                    AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, torpedo04.launchAudio, mixer, torpedoTubes[torpedoSystem.torpedoCycleNumber].transform.position, spatialBlend, 1, 500, 0.9f);

                }

                if (torpedoSystem.ship.isAI == false & torpedoSystem.ship.ogInput.keyboardAndMouse == false)
                {
                    Task b = new Task(OGInputFunctions.ShakeControllerForSetTime(0.1f, 0.60f, 0.60f));
                }

                torpedoSystem.torpedoCycleNumber += 1;

                torpedoSystem.torpedoNumber -= 4;

            }

            //This shakes the cockpit camera
            if (torpedoSystem.ship.isAI == false)
            {
                torpedoSystem.ship.scene.ogCamera.shipHit = true;
            }

            torpedoSystem.torpedoPressedTime = Time.time + 2.5f;
        }
    }

    #endregion

    #region create torpedo

    //This creates a new torpedo either by grabbing an inactive torpedo from the pool of the same type or instantiating a new one if none are availilble in the pool
    public static Torpedo CreateTorpedo(Ship ship, GameObject target, Vector3 position)
    {
        Torpedo torpedoScript = null;
        Scene scene = ship.scene;

        if (scene != null)
        {
            if (scene.torpedosPool == null)
            {
                scene.torpedosPool = new List<GameObject>();
            }
        }

        //This grabs the torpedo from the torpedo pool if availible
        GameObject torpedo = null;

        if (torpedo != null)
        {
            torpedoScript = torpedo.GetComponent<Torpedo>();
            torpedoScript.attackingShip = ship;
            torpedoScript.destroyAfter = Time.time + 30;
            torpedoScript.fireTime = Time.time;
            torpedoScript.target = null;
            torpedoScript.target = ship.targetingSystem.target;
            torpedoScript.torpedoRigidbody.linearVelocity = new Vector3(0f, 0f, 0f);
            torpedoScript.torpedoRigidbody.angularVelocity = new Vector3(0f, 0f, 0f);
            torpedoScript.audioManager = ship.audioManager;
            torpedo.transform.position = position;
            torpedo.transform.rotation = ship.transform.rotation;
            torpedo.transform.SetParent(ship.scene.transform);
            torpedo.SetActive(true);
        }

        //This instantiates a brand new torpedo if there are none in the scene
        if (torpedo == null)
        {
            //This gets the Json torpedo data
            TextAsset torpedoTypesFile = Resources.Load(OGGetAddress.files + "TorpedoTypes") as TextAsset;
            TorpedoTypes torpedoTypes = JsonUtility.FromJson<TorpedoTypes>(torpedoTypesFile.text);

            TorpedoType torpedoType = null;

            foreach (TorpedoType tempTorpedoType in torpedoTypes.torpedoTypeData)
            {
                if (tempTorpedoType.name == ship.torpedoSystem.torpedoType)
                {
                    torpedoType = tempTorpedoType;
                    break;
                }
            }

            if (torpedoType != null)
            {
                torpedo = SceneFunctions.InstantiateShipPrefab(torpedoType.prefab);
                torpedo.name = torpedoType.name;
                torpedo.layer = ship.gameObject.layer;
                GameObjectUtils.SetLayerAllChildren(torpedo.transform, 25);

                torpedoScript = torpedo.AddComponent<Torpedo>();
                torpedoScript.type = torpedoType.name;

                torpedoScript.pitchSpeed = (120 / 100f) * torpedoType.maneuverabilityRating;
                torpedoScript.turnSpeed = (100 / 100f) * torpedoType.maneuverabilityRating;
                torpedoScript.rollSpeed = (160 / 100f) * torpedoType.maneuverabilityRating;
                torpedoScript.thrustSpeed = torpedoType.speedRating;
                torpedoScript.damagePower = torpedoType.damageRating;
                torpedoScript.explosionAudio = torpedoType.explosionAudio;
                torpedoScript.launchAudio = torpedoType.launchAudio;
                torpedoScript.audioManager = ship.audioManager;
                AttachParticleTrail(ship, torpedoScript, torpedoType.trailColor);

                if (ship.torpedoSystem.torpedoLockedOn == true)
                {
                    torpedoScript.target = target;

                    if (torpedoScript.targetSmallShip == null)
                    {
                        torpedoScript.targetSmallShip = target.GetComponent<Ship>();
                    }

                    if (torpedoScript.targetLargeShip == null)
                    {
                        torpedoScript.targetLargeShip = target.GetComponent<Ship>();
                    }
                }

                torpedoScript.attackingShip = ship;
                torpedoScript.destroyAfter = Time.time + 30;

                GameObjectUtils.AddMeshColliders(torpedo, true);
                torpedoScript.torpedoRigidbody = GameObjectUtils.AddRigidbody(torpedo, 100f, 9f, 7.5f);
                torpedoScript.torpedoRigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

                torpedo.transform.position = position;
                torpedo.transform.rotation = ship.transform.rotation;
                torpedo.transform.SetParent(ship.scene.transform);

                scene.torpedosPool.Add(torpedo);
            }
        }

        return torpedoScript;
    }

    //This attaches the particle trail to the torpedo
    public static void AttachParticleTrail(Ship ship, Torpedo torpedo, string color)
    {
        Object trailObject = PoolUtils.FindPrefabObjectInPool(ship.scene.particlePrefabPool, color);

        if (trailObject != null)
        {
            GameObject trail = GameObject.Instantiate(trailObject) as GameObject;
            trail.transform.SetParent(torpedo.gameObject.transform);
            trail.transform.localPosition = new Vector3(0, 0, 0.5f);
            trail.transform.localScale = new Vector3(50, 50, 50);
        }
    }

    //This causes the torpedo to ignore the firing ship collider and other torpedo colliders
    public static void IgnoreColliders(Torpedo torpedo)
    {
        Physics.IgnoreLayerCollision(25, 25, true);

        Collider torpedoCollider = torpedo.gameObject.GetComponentInChildren<Collider>();

        foreach (Collider collider in torpedo.attackingShip.flightControlSystem_Small.colliders)
        {
            Physics.IgnoreCollision(collider, torpedoCollider, true);
        }
    }

    #endregion

    #region toggle weapon mode

    //This toggles the ships weapon mode for torpedos
    public static void ToggleWeaponMode(TorpedoSystem torpedoSystem)
    {
        if (torpedoSystem.weaponManagement.toggleWeaponNumber == true & Time.time > torpedoSystem.torpedoModePressedTime & torpedoSystem.weaponManagement.weaponType == "torpedos")
        {
            if (torpedoSystem.weaponManagement.weaponMode == "single" & torpedoSystem.torpedoTube2 != null & torpedoSystem.torpedoNumber > 1)
            {
                torpedoSystem.weaponManagement.weaponMode = "dual";
            }
            else if (torpedoSystem.weaponManagement.weaponMode == "dual" & torpedoSystem.torpedoTube3 != null & torpedoSystem.torpedoTube4 != null & torpedoSystem.torpedoNumber > 3)
            {
                torpedoSystem.weaponManagement.weaponMode = "all";
            }
            else
            {
                torpedoSystem.weaponManagement.weaponMode = "single";
            }

            torpedoSystem.torpedoModePressedTime = Time.time + 0.2f;

            if (torpedoSystem.ship.isAI == false)
            {
                AudioFunctions.PlayAudioClip(torpedoSystem.ship.audioManager, "beep01_toggle", "Cockpit", torpedoSystem.gameObject.transform.position, 0, 1, 500, 1, 100);
            }

        }
    }

    #endregion

    #region torpedo input

    //This gets target information
    public static void GetTargetInfo(Torpedo torpedo)
    {
        if (torpedo.target != null)
        {
            if (torpedo.target.activeSelf != false & torpedo.fireTime + 2 < Time.time)
            {
                Transform torpedoTransform = torpedo.transform;
                Vector3 targetPosition = torpedo.target.transform.position;
                Vector3 targetRelativePosition = targetPosition - torpedoTransform.position;

                torpedo.targetForward = Vector3.Dot(torpedoTransform.forward, targetRelativePosition.normalized);
                torpedo.targetRight = Vector3.Dot(torpedoTransform.right, targetRelativePosition.normalized);
                torpedo.targetUp = Vector3.Dot(torpedoTransform.up, targetRelativePosition.normalized);
            }
        }
    }

    //This angles the torpedo toward the target if lock on was achieved
    public static void AngleTowardsTarget(Torpedo torpedo)
    {

        bool flyStraight = false;

        if (torpedo.target != null)
        {
            if (torpedo.target.activeSelf != false)
            {
                if (torpedo.targetForward < 0.8)
                {
                    SmoothTurnInput(torpedo, torpedo.targetRight);
                    SmoothPitchInput(torpedo, -torpedo.targetUp);
                }
                else
                {
                    SmoothTurnInput(torpedo, torpedo.targetRight * 5);
                    SmoothPitchInput(torpedo, -torpedo.targetUp * 5);
                }
            }
            else
            {
                flyStraight = true;
            }
        }
        else
        {
            flyStraight = true;
        }

        if (flyStraight == true)
        {
            SmoothTurnInput(torpedo, 0);
            SmoothPitchInput(torpedo, 0);
        }

    }

    //This smoothly transitions between different pitch, turn, and roll inputs by lerping between different values like the ai is using a joystick or controller
    public static void SmoothPitchInput(Torpedo torpedo, float pitchInput)
    {
        float step = +Time.deltaTime / 0.01f;
        torpedo.pitchInput = Mathf.Lerp(torpedo.pitchInput, pitchInput, step);
    }

    public static void SmoothTurnInput(Torpedo torpedo, float turnInput)
    {
        float step = +Time.deltaTime / 0.01f;
        torpedo.turnInput = Mathf.Lerp(torpedo.turnInput, turnInput, step);
    }

    public static void SmoothRollInput(Torpedo torpedo, float rollInput)
    {
        float step = +Time.deltaTime / 0.01f;
        torpedo.rollInput = Mathf.Lerp(torpedo.rollInput, rollInput, step);
    }

    #endregion

    #region torpedo movement

    //This moves and turns the torpedo
    public static void TorpedoMove(Torpedo torpedo)
    {
        if (torpedo.torpedoRigidbody != null)
        {
            //This rotates the ship
            Vector3 x = Vector3.right * torpedo.pitchSpeed * torpedo.pitchInput;
            Vector3 y = Vector3.up * torpedo.turnSpeed * torpedo.turnInput;
            Vector3 z = Vector3.forward * torpedo.rollSpeed * torpedo.rollInput;

            Vector3 rotationVector = x + y + z;

            Quaternion deltaRotation = Quaternion.Euler(rotationVector * Time.deltaTime);
            torpedo.torpedoRigidbody.MoveRotation(torpedo.torpedoRigidbody.rotation * deltaRotation);

            //This adds makes the ship move forward
            torpedo.torpedoRigidbody.AddForce(torpedo.gameObject.transform.position + torpedo.gameObject.transform.forward * Time.fixedDeltaTime * torpedo.thrustSpeed * 60000);
        }     
    }

    #endregion

    #region countermeasures

    //This checks if the enemy ship has fired countermeasures and takes appropriate action
    public static void CounterMeasures(Torpedo torpedo)
    {
        if (torpedo.target != null)
        {
            float distance = Vector3.Distance(torpedo.gameObject.transform.position, torpedo.target.transform.position);

            if (torpedo.targetSmallShip != null)
            {
                if (torpedo.targetSmallShip.isAI == false)
                {
                    if (torpedo.targetWarned == false)
                    {
                        torpedo.targetWarned = true;

                        HudFunctions.AddToMissionLog("Hostile torpedo locked and incoming");

                        AudioFunctions.PlayAudioClip(torpedo.targetSmallShip.audioManager, "beep_alert", "Cockpit", torpedo.targetSmallShip.transform.position, 0, 1, 500, 0.9f);
                    }

                    //This displays information on the hud to warn the player
                    if (torpedo.hud == null)
                    {
                        torpedo.hud = HudFunctions_Old.GetHud();
                    }

                    HudFunctions_Old.DisplayCounterMeasureWarning(torpedo.hud, distance);
                }

                if (distance > 1000 & torpedo.pressedTime + 5 < Time.time)
                {
                    if (torpedo.targetSmallShip.weaponManagement.fireCounterMeasures == true)
                    {
                        if (torpedo.targetSmallShip.isAI == false)
                        {
                            HudFunctions.AddToMissionLog("No counter measure fired: torpedo not in range");
                            
                            AudioFunctions.PlayAudioClip(torpedo.targetSmallShip.audioManager, "beep05_error", "Cockpit", torpedo.targetSmallShip.transform.position, 0, 1, 500, 0.9f);
                        }

                        torpedo.pressedTime = Time.time;
                    }
                }

                if (distance < 1000 & torpedo.pressedTime + 5 < Time.time)
                {
                    if (torpedo.targetSmallShip.weaponManagement.fireCounterMeasures == true)
                    {
                        //Play sound

                        DeactivateTorpedo(torpedo);

                        if (torpedo.targetSmallShip.isAI == false)
                        {
                            HudFunctions.AddToMissionLog("Counter measure fire: Torpedo deactivated");

                            AudioFunctions.PlayAudioClip(torpedo.targetSmallShip.audioManager, "weapon_counter measure", "Cockpit", torpedo.targetSmallShip.transform.position, 0, 1, 500, 0.9f);
                        }
                    }
                }  
            }
        }
    }

    #endregion

    #region damage

    //This runs the torpedo collision event
    public static void RunCollisionEvent(Torpedo torpedo, Collision collision)
    {
        CauseTorpedoDamage(torpedo.attackingShip, collision.gameObject, torpedo, collision.transform.position);

        foreach (ContactPoint contact in collision.contacts)
        {
            Scene scene = SceneFunctions.GetScene();

            FlightControlSystem_Small targetSmallShip = collision.gameObject.GetComponentInParent<FlightControlSystem_Small>();

            if (targetSmallShip != null)
            {
                if (targetSmallShip.ship.isAI == false)
                {
                    HudFunctions.ScreenFlash();
                }

                if (targetSmallShip.ship.weaponManagement.hasPlasma == false)
                {
                    ParticleFunctions.InstantiateExplosion(contact.point, "explosion_torpedo", 3f, torpedo.audioManager, "mid_explosion_02", 1500, "Explosions");
                }
                else
                {
                    ParticleFunctions.InstantiateExplosion(contact.point, "blackhole", 6, torpedo.audioManager);
                }
            }
            else
            {
                ParticleFunctions.InstantiateExplosion(contact.point, "explosion_torpedo", 3f, torpedo.audioManager, "mid_explosion_02", 1500, "Explosions");
            }

            break;
        }

        foreach (ContactPoint contact in collision.contacts)
        {
            GameObject hitChild = contact.otherCollider.gameObject;

            ShipSystem shipSystem = hitChild.GetComponent<ShipSystem>();

            if (shipSystem != null)
            {
                DamageSystemFunctions.TakeShipSystemDamage(shipSystem, torpedo.damagePower);
            }
        }

        DeactivateTorpedo(torpedo);
    }

    //Destroy close to target event
    public static void DestroyCloseToTarget(Torpedo torpedo)
    {
        if (torpedo.target != null)
        {
            float distance = Vector3.Distance(torpedo.gameObject.transform.position, torpedo.target.transform.position);

            FlightControlSystem_Small targetSmallShip = torpedo.target.GetComponentInParent<FlightControlSystem_Small>();

            if (distance < 25)
            {
                CauseTorpedoDamage(torpedo.attackingShip, torpedo.target, torpedo, torpedo.transform.position);

                Scene scene = SceneFunctions.GetScene();

                if (targetSmallShip != null)
                {
                    if (targetSmallShip.ship.isAI == false)
                    {
                        HudFunctions.ScreenFlash();
                    }

                    if (targetSmallShip.ship.weaponManagement.hasPlasma == false)
                    {
                        ParticleFunctions.InstantiateExplosion(torpedo.transform.position, "explosion_torpedo", 3f, torpedo.audioManager, "mid_explosion_02", 1500, "Explosions");
                    }
                    else
                    {
                        ParticleFunctions.InstantiateExplosion(torpedo.transform.position, "blackhole", 6, torpedo.audioManager);
                    }
                }
                else
                {
                    ParticleFunctions.InstantiateExplosion(torpedo.transform.position, "explosion_torpedo", 3f, torpedo.audioManager, "mid_explosion_02", 1500, "Explosions");
                }

                DeactivateTorpedo(torpedo);
            }
        }
    }

    //This causes the ship to take damage from torpedos
    public static void CauseTorpedoDamage(Ship firingShip, GameObject other, Torpedo torpedo, Vector3 hitPosition)
    {
        Ship ship = other.GetComponentInParent<Ship>();
        FlightControlSystem_Large largeShip = other.GetComponentInParent<FlightControlSystem_Large>();

        if (Time.time > 10)
        {
            if (ship != null)
            {
                if (firingShip != null)
                {
                    if (ship.gameObject != firingShip.gameObject)
                    {
                        DamageSystemFunctions.TakeDamage_SmallShip(ship.damageSystem, torpedo.damagePower, hitPosition, false);
                        Task a = new Task(DamageSystemFunctions.ShipSpinSequence_SmallShip(ship.damageSystem, 2));
                    }
                }
                else
                {
                    if (ship.gameObject != firingShip.gameObject)
                    {
                        DamageSystemFunctions.TakeDamage_SmallShip(ship.damageSystem, torpedo.damagePower, hitPosition, false);
                        Task a = new Task(DamageSystemFunctions.ShipSpinSequence_SmallShip(ship.damageSystem, 2));
                    }
                }
            }
            else if (largeShip != null)
            {
                DamageSystemFunctions.TakeDamage_LargeShip(largeShip, torpedo.damagePower * 4, hitPosition);
            }
        }
    }

    //Activate explosion after 30 seconds 
    public static void DestroyAfterTime(Torpedo torpedo)
    {
        if (Time.time > torpedo.destroyAfter)
        {
            DeactivateTorpedo(torpedo);
        }
    }

    //This causes a torpedo to explode on impact, deactivates and puts it pack in the torpedo pool
    public static void DeactivateTorpedo(Torpedo torpedo)
    {
        ClearHudWarning(torpedo);
        torpedo.gameObject.SetActive(false);
    }

    public static void ClearHudWarning(Torpedo torpedo)
    {
        if (torpedo.targetSmallShip != null)
        {
            if (torpedo.targetSmallShip.isAI == false)
            {
                //This clears the counter measure warning on the hud
                if (torpedo.hud == null)
                {
                    torpedo.hud = HudFunctions_Old.GetHud();
                }

                HudFunctions_Old.ClearCounterMeasureWarning(torpedo.hud);
            }
        }
    }

    #endregion
}
