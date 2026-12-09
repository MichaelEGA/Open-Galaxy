using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FlightControlSystem_Large : MonoBehaviour
{
    public Ship ship;

    [Header("Ship Components")]
    [HideInInspector] public Rigidbody shipRigidbody;
    [HideInInspector] public Collider[] colliders;
    [HideInInspector] public Transform[] explosionPoints;

    [Header("Collisions")]
    public Transform castPoint;

    [HideInInspector] public bool spinShip;

    [HideInInspector] public float pitchInput;
    [HideInInspector] public float turnInput;
    [HideInInspector] public float rollInput;

    [Header("Ship Controls")]
    public bool controlLock;

    [Header("Ship Levels")]
    public bool invincible = false;
    public bool cannotbedisabled = false;
    public bool isDisabled = false;
    public float hullLevel = 100;
    public float shieldLevel = 200;
    public float frontShieldLevel = 100;
    public float rearShieldLevel = 100;
    public float systemsLevel = 100;

    [Header("Ship Targetting")]
    public GameObject waypoint;
    public GameObject target;
    public string mode = "largeship";
    [HideInInspector] public Ship targetSmallShip;
    [HideInInspector] public Ship targetLargeShip;
    [HideInInspector] public Rigidbody targetRigidbody;
    [HideInInspector] public string targetAllegiance;
    [HideInInspector] public string targetName;
    [HideInInspector] public string targetType;
    [HideInInspector] public string targetPrefabName;
    [HideInInspector] public int targetNumber;
    [HideInInspector] public bool targetIsHostile;
    public float targetForward;
    public float targetRight;
    [HideInInspector] public float targetUp;
    public float targetDistance;
    [HideInInspector] public float targetSpeed;
    [HideInInspector] public float targetShield;
    [HideInInspector] public float targetHull;
    public float waypointForward;
    public float waypointRight;
    public float waypointUp;
    public float waypointDistance;
    [HideInInspector] public float targetPressedTime;
    public bool requestingTarget;

    [Header("Ship Speed")]
    public float thrustSpeed = 20;
    [HideInInspector] public float thrustInput = 1;

    [HideInInspector] public float maneuvarabilityActual;

    [Header("Ship Task Pool")]
    public List<Task> tasks;

    [HideInInspector] public bool explode;

    public float dampener = 1;

    [Header("Docking")]
    public bool docking;
    [HideInInspector] public DockingPoint[] dockingPoints;
    public GameObject targetDockingPoint;

    [Header("Ship Audio")]
    [HideInInspector] public Audio audioManager;
    [HideInInspector] public AudioSource engineAudioSource;
    [HideInInspector] public string engineAudio;

    [Header("Ship Rotation")]
    public bool avoidGimbalLock = false;
    public float avoidGimbalLockRight = 1;
    public float avoidGimbalLockUp = 1;

    public float laserColour;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ship = GetComponent<Ship>();
    }

    // Update is called once per frame
    void Update()
    {
        //Start functions
        FlightControlSystem_LargeFunctions.PrepareShip(this);

        if(ship.shipClass != "station" & ship.shipClass != "turret" & ship.shipClass != "buoy" & ship.shipClass != "container")
        {
            //Ship movement functions
            FlightControlSystem_LargeFunctions.CalculateThrustSpeed(this);
            FlightControlSystem_LargeFunctions.CalculatePitchTurnRollSpeeds(this);
            AudioFunctions.PlayEngineNoise_LargeShip(this);
        }

        //Damage functions
        DamageSystemFunctions.Explode_LargeShip(this);

        //Systems functions
        DamageSystemFunctions.RestoreShipsSystems_LargeShip(this);
    }
}
