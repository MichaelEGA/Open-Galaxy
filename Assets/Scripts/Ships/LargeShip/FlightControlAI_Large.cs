using System.Collections.Generic;
using UnityEngine;

public class FlightControlAI_Large : MonoBehaviour
{
    public Ship ship;

    public List<string> aiTags;
    public bool aiEvade;
    public bool requestingTarget;
    public bool aiStarted;
    public bool steeringDeadZone;

    public bool circleTargetRangeReached;

    public string aiTargetingMode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ship = GetComponent<Ship>();
    }

    // Update is called once per frame
    void Update()
    {
        FlightControlAI_LargeFunctions.GetAIInput(this);
    }
}
