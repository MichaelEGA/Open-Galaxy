using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.HID;

public class Hud : MonoBehaviour
{
    // References
    private OGInput ogInput;
    private Scene scene;
    public SmallShip smallShip;

    // Settings
    public bool displayHud = true;
    public bool telemetryPanel = true;
    public bool missionObjectivesPanel = true;
    public bool commsPanel = true;
    public bool compassPanel = true;
    public bool commandPanel = false;
    public bool messagePanel = true;
    public bool centerReticle = true;
    public bool targetBraceAndOffscreenArrow = true;
    public bool waypointAndOffscreenArrow = true;
    public bool systemtranforms = true;
    public bool torpedoLock = true;

    // Titles
    private GUIStyle panelTitleStyle;

    // Telemetry Panel
    [HideInInspector] GUIStyle headerStyle;
    private float lastDropHeight;

    // Message Panel
    private GUIStyle messageBarStyle;
    private Texture2D solidGreyTexture;
    public string criticalMessage = "";
    private float lastMissionDropHeight = 50f;

    // Objectives Panel
    private Rect missionPanel;
    float leftPanelWidth;
    public List<string> missionObjectives = new List<string> { };

    // Comms Panel
    private float lastCommsDropHeight = 50f;
    public int maxCommsMessages = 5;
    public List<string> commsMessages = new List<string> { };

    // Command/Info Panel
    public string commandPanelTitle = "COMMAND";
    public bool commandTextPanel = true;
    public string commandPanelText = "UP: I'm on him! DOWN: Get him two. RIGHT: It's yours three. LEFT: Let him go...";
    private GUIStyle commandPanelTextStyle;

    // Reticle
    private Texture2D reticleTex;
    private Texture2D autoAimCircleTex;
    public float autoAimRadius = 120f;
    private Texture2D arrowTex;

    // Waypoint
    public bool waypointIsActive = false;
    private Texture2D waypointDiamondTex;

    //Flash White
    private float whiteFlashRemaining;
    private float whiteFlashDuration;

    //Lock On
    private AudioSource lockBeep;
    private bool lockBeepOn = false;

    //Scaling
    private const float ReferenceResolutionWidth = 1280f;
    private float HudScale => Mathf.Max(0.01f, Screen.width / ReferenceResolutionWidth);
    private float HudWidth => Screen.width / HudScale;
    private float HudHeight => Screen.height / HudScale;

    void Start()
    {
        
    }

    void Update()
    {
        if (scene == null)
        {
            scene = SceneFunctions.GetScene();
        }

        if (scene != null && scene.mainShip != null)
        {
            smallShip = scene.mainShip.GetComponent<SmallShip>();
        }

        if (lockBeep == null & smallShip != null)
        {
            lockBeep = AudioFunctions.PlayAudioClip(smallShip.audioManager, "beep_targetlock", "Cockpit", smallShip.transform.position, 0, 1, 500, 0.6f);
            lockBeep.loop = true;
            lockBeep.volume = 0f;
        }

        whiteFlashRemaining = Mathf.Max(0f, whiteFlashRemaining - Time.unscaledDeltaTime);

        if (ogInput == null)
        {
            ogInput = OGInputFunctions.GetOGInput();
        }

        //This turns off the reticle when the player looks at the target
        if (ogInput != null)
        {
            if (ogInput.focusCamera == true)
            {
                centerReticle = false;
            }
            else
            {
                centerReticle = true;
            }
        }
    }

    void OnGUI()
    {
        Matrix4x4 previousMatrix = GUI.matrix;
        float scale = HudScale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f)) * previousMatrix;

        try
        {
            if (displayHud == true & smallShip != null)
            {
                if (smallShip.isAI == false & smallShip.shipRigidbody != null)
                {
                    if (telemetryPanel == true) { TelemetryPanel(); }
                    if (missionObjectivesPanel == true) { MissionObjectivesPanel(); }
                    if (commsPanel == true) { CommsPanel(); }
                    if (commandPanel == true) { CommandPanel(); }
                    if (compassPanel == true) { CompassPanel(); }
                    if (messagePanel == true) { MessagePanel(); }
                    if (centerReticle == true) { CenterReticle(); }
                    if (targetBraceAndOffscreenArrow == true) { TargetBraceAndOffscreenArrow(); }
                    if (waypointAndOffscreenArrow == true) { WaypointAndOffscreenArrow(); }
                    if (systemtranforms == true) { SystemTransformsMarker(); }
                    if (torpedoLock == true) { TorpedoLock(); }
                }
            }

            if (whiteFlashRemaining > 0f && whiteFlashDuration > 0f)
            {
                Color previousColor = GUI.color;
                float alpha = whiteFlashRemaining / whiteFlashDuration;

                GUI.color = new Color(1f, 1f, 1f, alpha);
                GUI.DrawTexture(new Rect(0f, 0f,HudWidth, HudHeight), Texture2D.whiteTexture);
                GUI.color = previousColor;
            }
        }
        finally
        {
            GUI.matrix = previousMatrix;
        }

        
    }

    void TelemetryPanel()
    {
        if (headerStyle == null)
        {
            headerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontStyle = FontStyle.Bold,
                fontSize = 12,
                normal = { textColor = Color.white }
            };
        }

        float dropAmount = 16f;
        Rect telemetryPanel = new Rect(HudWidth - 196f, 16f, 180f, 10f + lastDropHeight);

        DrawPanelBackground(telemetryPanel);
        DrawPanelTitle(telemetryPanel, "TELEMETRY");

        float drop = 36f;

        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), "ENGINE", headerStyle);

        drop += dropAmount;
        float speedMs = smallShip.shipRigidbody.linearVelocity.magnitude;
        float speed = speedMs * 3.6f;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Speed: {speed:F1} km/h");

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"WEP: {smallShip.wepLevel:F1}");

        drop += dropAmount;
        float throttle = (smallShip.thrustSpeed / smallShip.speedRating) * 100;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Throttle: {throttle:F1}");

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Match Speed: {smallShip.matchSpeed:F1}");

        drop += dropAmount + 5f;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), "SHIELDS", headerStyle);

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Forward: {smallShip.frontShieldLevel:F1}");

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Rear: {smallShip.rearShieldLevel:F1}");

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Hull: {smallShip.hullLevel:F1}");

        drop += dropAmount + 5f;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), "ENERGY", headerStyle);

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Mode: {smallShip.powerMode:F1}");

        if (smallShip.powerMode == "shields")
        {
            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"<b>Shields: {smallShip.shieldPower:F1}</b>");
        }
        else
        {
            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Shields: {smallShip.shieldPower:F1}");
        }

        if (smallShip.powerMode == "engines")
        {
            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"<b>Engines: {smallShip.enginePower:F1}</b>");
        }
        else
        {
            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Engines: {smallShip.enginePower:F1}");
        }

        if (smallShip.powerMode == "lasers")
        {
            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"<b>Laser: {smallShip.laserPower:F1}</b>");
        }
        else
        {
            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Laser: {smallShip.laserPower:F1}");
        }

        drop += dropAmount + 5f;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), "WEAPONS", headerStyle);

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Charge: {smallShip.laserCharge:F1}");

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Weapon: {smallShip.activeWeapon:F1}");

        if (smallShip.activeWeapon == "torpedos" || smallShip.activeWeapon == "plasma")
        {
            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Number: {smallShip.torpedoNumber:F1}");
        }

        drop += dropAmount;
        GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Mode: {smallShip.weaponMode:F1}");

        if (smallShip.target != null)
        {
            drop += dropAmount + 5f;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), "TARGET", headerStyle);

            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Target: {smallShip.targetName:F1}");

            bool targetScanned = false;

            if (smallShip.targetSmallShip != null)
            {
                targetScanned = smallShip.targetSmallShip.scanned;
            }

            if (smallShip.targetLargeShip != null)
            {
                targetScanned = smallShip.targetLargeShip.scanned;
            }

            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Shield: {smallShip.targetShield:F1}");

            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Hull: {smallShip.targetHull:F1}");

            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Distance: {smallShip.targetDistance:F1}");

            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Scanned: {targetScanned:F1}");

            string targetCargo = "unknown";

            if (targetScanned == true)
            {
                if (smallShip.targetSmallShip != null)
                {
                    targetCargo = smallShip.targetSmallShip.cargo;
                }

                if (smallShip.targetLargeShip != null)
                {
                    targetCargo = smallShip.targetLargeShip.cargo;
                }
            }

            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Cargo: {targetCargo:F1}");
        }

        if (waypointIsActive == true & smallShip.waypoint != null)
        {
            drop += dropAmount + 5f;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), "WAYPOINT", headerStyle);

            drop += dropAmount;
            GUI.Label(new Rect(telemetryPanel.x + 12f, telemetryPanel.y + drop, 156f, 22f), $"Distance: {smallShip.waypointDistance:F1}");
        }

        lastDropHeight = drop + 16f;
    }

    void MissionObjectivesPanel()
    {
        leftPanelWidth = 220f;
        float textWidth = leftPanelWidth - 24f;

        missionPanel = new Rect(16f, 16f, leftPanelWidth, 10f + lastMissionDropHeight);

        DrawPanelBackground(missionPanel);
        DrawPanelTitle(missionPanel, "MISSION OBJECTIVES");

        float missionDrop = 36f;
        string combinedObjectives = "No active objectives";

        if (missionObjectives != null && missionObjectives.Count > 0)
        {
            combinedObjectives = string.Join("\n", missionObjectives);
        }

        GUIContent objectivesContent = new GUIContent(combinedObjectives);
        float objectivesHeight = GUI.skin.label.CalcHeight(objectivesContent, textWidth);

        GUI.Label(
            new Rect(missionPanel.x + 12f, missionPanel.y + missionDrop, textWidth, objectivesHeight),
            objectivesContent);

        lastMissionDropHeight = missionDrop + objectivesHeight + 6f;
    }

    void CommsPanel()
    {
        float panelSpacing = 12f;
        float commsY = missionPanel.y + missionPanel.height + panelSpacing;
        float textWidth = leftPanelWidth - 24f;

        Rect commsPanel = new Rect(16f, commsY, leftPanelWidth, 10f + lastCommsDropHeight);

        DrawPanelBackground(commsPanel);
        DrawPanelTitle(commsPanel, "COMMS");

        float commsDrop = 36f;
        string combinedText = "Channel quiet...";

        if (commsMessages != null && commsMessages.Count > 0)
        {
            int count = Mathf.Min(3, commsMessages.Count);
            var recentMessages = commsMessages.GetRange(commsMessages.Count - count, count);
            recentMessages.Reverse();
            combinedText = string.Join("\n", recentMessages);
        }

        GUIContent textContent = new GUIContent(combinedText);
        float textHeight = GUI.skin.label.CalcHeight(textContent, textWidth);

        GUI.Label(
            new Rect(commsPanel.x + 12f, commsPanel.y + commsDrop, textWidth, textHeight),
            textContent);

        lastCommsDropHeight = commsDrop + textHeight + 6f;
    }

    void CompassPanel()
    {
        float heading = Mathf.Repeat(smallShip.transform.eulerAngles.y, 360f);
        string[] cardinals = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
        string dir = cardinals[Mathf.RoundToInt(heading / 45f) % 8];

        float compassY = commandPanel
            ? GetCommandPanelRect().yMax + 12f
            : 16f;

        Rect compassRect = new Rect((HudWidth * 0.5f) - 70f, compassY, 140f, 32f);
        DrawPanelBackground(compassRect);

        GUIStyle centerStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        GUI.Label(compassRect, $"HDG: {heading:000}° ({dir})", centerStyle);
    }

    void CommandPanel()
    {
        const float padding = 12f;
        const float titleBarHeight = 28f;
        const float contentGap = 4f;

        Rect panelRect = GetCommandPanelRect();
        float textWidth = panelRect.width - padding * 2f;
        float contentHeight = panelRect.height - titleBarHeight;

        DrawPanelBackground(panelRect);
        DrawPanelTitle(panelRect, commandPanelTitle);
        GUI.Label(
            new Rect(
                panelRect.x + padding,
                panelRect.y + titleBarHeight + contentGap,
                textWidth,
                contentHeight - contentGap - padding),
            new GUIContent(commandPanelText),
            commandPanelTextStyle);
    }

    void MessagePanel()
    {
        if (solidGreyTexture == null)
        {
            solidGreyTexture = new Texture2D(1, 1);
            solidGreyTexture.SetPixel(0, 0, new Color(0.2f, 0.2f, 0.2f, 1f));
            solidGreyTexture.Apply();
        }

        if (messageBarStyle == null)
        {
            messageBarStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal =
                {
                    background = solidGreyTexture,
                    textColor = Color.white
                }
            };
        }

        float barHeight = 40f;
        Rect bottomBarRect = new Rect(0f, HudHeight - barHeight, HudWidth, barHeight);

        GUI.contentColor = Color.white;
        GUI.Box(bottomBarRect, "     " + criticalMessage, messageBarStyle);
    }

    void CenterReticle()
    {
        if (reticleTex == null)
        {
            reticleTex = new Texture2D(1, 1);
            reticleTex.SetPixel(0, 0, Color.white);
            reticleTex.Apply();
        }

        if (autoAimCircleTex == null)
        {
            autoAimCircleTex = CreateCircleTexture(256, 2.5f, new Color(1f, 1f, 1f, 0.45f));
        }

        float centerX = HudWidth * 0.5f;
        float centerY = HudHeight * 0.5f;

        float circleDiameter = autoAimRadius * 2f;
        Rect autoAimRect = new Rect(
            centerX - autoAimRadius,
            centerY - autoAimRadius,
            circleDiameter,
            circleDiameter
        );
        GUI.DrawTexture(autoAimRect, autoAimCircleTex);

        GUI.color = new Color(1f, 1f, 1f, 0.9f);
        float tickLength = 8f;
        float tickThickness = 2f;
        float centerGap = 5f;

        GUI.DrawTexture(new Rect(centerX - 1.5f, centerY - 1.5f, 3f, 3f), reticleTex);
        GUI.DrawTexture(new Rect(centerX - centerGap - tickLength, centerY - (tickThickness * 0.5f), tickLength, tickThickness), reticleTex);
        GUI.DrawTexture(new Rect(centerX + centerGap, centerY - (tickThickness * 0.5f), tickLength, tickThickness), reticleTex);
        GUI.DrawTexture(new Rect(centerX - (tickThickness * 0.5f), centerY - centerGap - tickLength, tickThickness, tickLength), reticleTex);
        GUI.DrawTexture(new Rect(centerX - (tickThickness * 0.5f), centerY + centerGap, tickThickness, tickLength), reticleTex);

        GUI.color = Color.white;
    }

    void TargetBraceAndOffscreenArrow()
    {
        float centerX = HudWidth * 0.5f;
        float centerY = HudHeight * 0.5f;

        if (smallShip.target != null && Camera.main != null)
        {
            if (arrowTex == null)
            {
                arrowTex = CreateArrowTexture(24, Color.white);
            }

            Vector3 screenPos = WorldToHudPoint(smallShip.target.transform.position);
            bool isBehind = screenPos.z < 0f;

            if (isBehind)
            {
                screenPos.x = HudWidth - screenPos.x;
                screenPos.y = HudHeight - screenPos.y;
            }

            float guiX = screenPos.x;
            float guiY = HudHeight - screenPos.y;

            bool isOnScreen = !isBehind &&
                              guiX >= 20f && guiX <= HudWidth - 20f &&
                              guiY >= 20f && guiY <= HudHeight - 20f;

            GUI.color = Color.white;

            if (isOnScreen)
            {
                float boxSize = 44f;
                float halfBox = boxSize * 0.5f;
                float cornerLen = 10f;
                float lineThick = 2f;

                float left = guiX - halfBox;
                float right = guiX + halfBox;
                float top = guiY - halfBox;
                float bottom = guiY + halfBox;

                GUI.DrawTexture(new Rect(left, top, cornerLen, lineThick), reticleTex);
                GUI.DrawTexture(new Rect(left, top, lineThick, cornerLen), reticleTex);
                GUI.DrawTexture(new Rect(right - cornerLen, top, cornerLen, lineThick), reticleTex);
                GUI.DrawTexture(new Rect(right - lineThick, top, lineThick, cornerLen), reticleTex);
                GUI.DrawTexture(new Rect(left, bottom - lineThick, cornerLen, lineThick), reticleTex);
                GUI.DrawTexture(new Rect(left, bottom - cornerLen, lineThick, cornerLen), reticleTex);
                GUI.DrawTexture(new Rect(right - cornerLen, bottom - lineThick, cornerLen, lineThick), reticleTex);
                GUI.DrawTexture(new Rect(right - lineThick, bottom - cornerLen, lineThick, cornerLen), reticleTex);

                if (smallShip.targetLargeShip == null) //This prevents the intercept point showing on large ships
                {
                    Vector3 interceptPosition = GameObjectUtils.CalculateInterceptPoint(
                    smallShip.transform.position,
                    smallShip.target.transform.position,
                    smallShip.targetRigidbody.linearVelocity,
                    750);

                    Vector3 screenPosition = WorldToHudPoint(interceptPosition);

                    if (screenPosition.z > 0f)
                    {
                        float intGuiX = screenPosition.x;
                        float intGuiY = HudHeight - screenPosition.y;

                        float pipSize = 10f;
                        float halfPip = pipSize * 0.5f;
                        float pipThick = 1.5f;

                        float pLeft = intGuiX - halfPip;
                        float pRight = intGuiX + halfPip;
                        float pTop = intGuiY - halfPip;
                        float pBottom = intGuiY + halfPip;

                        GUI.DrawTexture(new Rect(pLeft, pTop, pipSize, pipThick), reticleTex);
                        GUI.DrawTexture(new Rect(pLeft, pBottom - pipThick, pipSize, pipThick), reticleTex);
                        GUI.DrawTexture(new Rect(pLeft, pTop, pipThick, pipSize), reticleTex);
                        GUI.DrawTexture(new Rect(pRight - pipThick, pTop, pipThick, pipSize), reticleTex);
                    }
                }
            }
            else
            {
                Vector2 screenCenter = new Vector2(centerX, centerY);
                Vector2 dirToTarget = new Vector2(guiX - centerX, guiY - centerY).normalized;

                if (dirToTarget.sqrMagnitude < 0.001f)
                {
                    dirToTarget = Vector2.up;
                }

                float orbitDistance = autoAimRadius + 16f;
                Vector2 arrowPos = screenCenter + (dirToTarget * orbitDistance);
                float angle = Mathf.Atan2(dirToTarget.y, dirToTarget.x) * Mathf.Rad2Deg + 90f;

                float arrowSize = 18f;
                Rect arrowRect = new Rect(
                    arrowPos.x - (arrowSize * 0.5f),
                    arrowPos.y - (arrowSize * 0.5f),
                    arrowSize,
                    arrowSize
                );
                DrawRotatedArrow(arrowRect, arrowPos, angle);
            }
        }
    }

    void WaypointAndOffscreenArrow()
    {
        float centerX = HudWidth * 0.5f;
        float centerY = HudHeight * 0.5f;

        if (waypointIsActive && smallShip.waypoint != null && Camera.main != null)
        {
            if (arrowTex == null)
            {
                arrowTex = CreateArrowTexture(24, Color.white);
            }

            if (waypointDiamondTex == null)
            {
                waypointDiamondTex = CreateDiamondTexture(28, 2.5f, Color.white);
            }

            Vector3 wpScreenPos = WorldToHudPoint(smallShip.waypoint.transform.position);
            bool wpIsBehind = wpScreenPos.z < 0f;

            if (wpIsBehind)
            {
                wpScreenPos.x = HudWidth - wpScreenPos.x;
                wpScreenPos.y = HudHeight - wpScreenPos.y;
            }

            float wpGuiX = wpScreenPos.x;
            float wpGuiY = HudHeight - wpScreenPos.y;

            bool wpIsOnScreen = !wpIsBehind &&
                                wpGuiX >= 20f && wpGuiX <= HudWidth - 20f &&
                                wpGuiY >= 20f && wpGuiY <= HudHeight - 20f;

            GUI.color = new Color(0.65f, 0.65f, 0.65f, 0.9f);

            if (wpIsOnScreen)
            {
                float markerSize = 28f;
                Rect markerRect = new Rect(
                    wpGuiX - (markerSize * 0.5f),
                    wpGuiY - (markerSize * 0.5f),
                    markerSize,
                    markerSize
                );
                GUI.DrawTexture(markerRect, waypointDiamondTex);
            }
            else
            {
                Vector2 screenCenter = new Vector2(centerX, centerY);
                Vector2 dirToWaypoint = new Vector2(wpGuiX - centerX, wpGuiY - centerY).normalized;

                if (dirToWaypoint.sqrMagnitude < 0.001f)
                {
                    dirToWaypoint = Vector2.up;
                }

                float orbitDistance = autoAimRadius + 16f;
                Vector2 arrowPos = screenCenter + (dirToWaypoint * orbitDistance);
                float angle = Mathf.Atan2(dirToWaypoint.y, dirToWaypoint.x) * Mathf.Rad2Deg + 90f;

                float arrowSize = 18f;
                Rect arrowRect = new Rect(
                    arrowPos.x - (arrowSize * 0.5f),
                    arrowPos.y - (arrowSize * 0.5f),
                    arrowSize,
                    arrowSize
                );
                DrawRotatedArrow(arrowRect, arrowPos, angle);
            }

            GUI.color = Color.white;
        }
    }

    void SystemTransformsMarker()
    {
        if (scene == null || scene.systemTransformsPool == null || Camera.main == null)
            return;

        float squareSize = 12f;
        float borderThickness = 1f;
        float halfSize = squareSize * 0.5f;

        Color previousColor = GUI.color;
        GUI.color = Color.white;

        foreach (Transform target in scene.systemTransformsPool)
        {
            if (target == null || !target.gameObject.activeInHierarchy)
                continue;

            Vector3 screenPos = WorldToHudPoint(target.position);

            if (screenPos.z > 0)
            {
                float guiX = screenPos.x - halfSize;
                float guiY = (HudHeight - screenPos.y) - halfSize;

                if (guiX < -squareSize || guiX > HudWidth || guiY < -squareSize || guiY > HudHeight)
                    continue;

                Rect rect = new Rect(guiX, guiY, squareSize, squareSize);

                GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, borderThickness), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(rect.x, rect.y + rect.height - borderThickness, rect.width, borderThickness), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(rect.x, rect.y + borderThickness, borderThickness, rect.height - (borderThickness * 2f)), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(rect.x + rect.width - borderThickness, rect.y + borderThickness, borderThickness, rect.height - (borderThickness * 2f)), Texture2D.whiteTexture);
            }
        }

        GUI.color = previousColor;
    }

    void TorpedoLock()
    {
        if (smallShip == null ||
            (!smallShip.torpedoLockingOn && !smallShip.torpedoLockedOn))
        {
            lockBeep.volume = 0f;
            lockBeepOn = false;
            return;
        }

        bool visible = smallShip.torpedoLockedOn ||
                       Mathf.Repeat(Time.timeSinceLevelLoad, 0.5f) < 0.25f;

        lockBeep.volume = visible ? 0.5f : 0f;
        lockBeepOn = visible;

        if (!visible)
            return;

        float size = 12f;
        float centerX = HudWidth * 0.5f;
        float centerY = HudHeight * 0.5f;

        Rect indicator = new Rect(
            centerX + autoAimRadius - size,
            centerY - autoAimRadius,
            size,
            size
        );

        Color previousColor = GUI.color;
        GUI.color = Color.white;
        GUI.DrawTexture(indicator, Texture2D.whiteTexture);
        GUI.color = previousColor;
    }

    #region public void functions

    public void AddCommsMessage(string message)
    {
        int minutes = Mathf.FloorToInt(Time.timeSinceLevelLoad / 60f);
        int seconds = Mathf.FloorToInt(Time.timeSinceLevelLoad % 60f);
        commsMessages.Add($"[{minutes:00}:{seconds:00}] {message}");
    }

    public void FlashWhite(float duration = 0.25f)
    {
        whiteFlashDuration = Mathf.Max(0f, duration);
        whiteFlashRemaining = whiteFlashDuration;
    }

    #endregion

    #region public ienumerator functions

    public IEnumerator DisplayHint(string message, float time)
    {
        commandPanelTitle = "HINT";

        commandPanelText = message;

        commandPanel = true;

        yield return new WaitForSeconds(time);

        commandPanel = false;
    }

    public IEnumerator DisplayChoice(string message, float time)
    {
        commandPanelTitle = "COMMAND";

        commandPanelText = message;

        commandPanel = true;

        yield return new WaitForSeconds(time);

        commandPanel = false;
    }

    #endregion

    #region Utils

    private Vector3 WorldToHudPoint(Vector3 worldPosition)
    {
        Vector3 point = Camera.main.WorldToScreenPoint(worldPosition);
        point.x /= HudScale;
        point.y /= HudScale;
        return point;
    }

    private Texture2D CreateDiamondTexture(int size, float thickness, Color color)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - half + 0.5f);
                float dy = Mathf.Abs(y - half + 0.5f);
                float manhattanDist = dx + dy;

                if (manhattanDist <= half && manhattanDist >= half - thickness)
                {
                    tex.SetPixel(x, y, color);
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        return tex;
    }

    private Texture2D CreateArrowTexture(int size, Color color)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float normY = (float)y / size;
                float halfWidthAtY = (1f - normY) * half;
                float distFromCenterX = Mathf.Abs(x - half + 0.5f);

                if (distFromCenterX <= halfWidthAtY && y >= size * 0.15f)
                {
                    tex.SetPixel(x, y, color);
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        return tex;
    }

    private Texture2D CreateCircleTexture(int diameter, float thickness, Color color)
    {
        Texture2D tex = new Texture2D(diameter, diameter, TextureFormat.RGBA32, false);
        float radius = diameter * 0.5f;
        float innerRadius = radius - thickness;

        for (int y = 0; y < diameter; y++)
        {
            for (int x = 0; x < diameter; x++)
            {
                float dx = x - radius + 0.5f;
                float dy = y - radius + 0.5f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist <= radius && dist >= innerRadius)
                {
                    float alpha = Mathf.Clamp01(radius - dist) * Mathf.Clamp01(dist - innerRadius);
                    tex.SetPixel(x, y, new Color(color.r, color.g, color.b, color.a * alpha));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        return tex;
    }

    private Rect GetCommandPanelRect()
    {
        if (commandPanelTextStyle == null)
        {
            commandPanelTextStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
        }

        const float panelWidthRatio = 0.5f;
        const float padding = 12f;
        const float titleBarHeight = 28f;

        float panelWidth = HudWidth * panelWidthRatio;
        float textWidth = panelWidth - padding * 2f;
        float textHeight = commandPanelTextStyle.CalcHeight(new GUIContent(commandPanelText), textWidth);
        float contentHeight = Mathf.Max(36f, textHeight + padding);
        float panelHeight = titleBarHeight + contentHeight;

        return new Rect(
            (HudWidth - panelWidth) * 0.5f,
            16f,
            panelWidth,
            panelHeight);
    }

    private void DrawPanelBackground(Rect rect)
    {
        Color previousColor = GUI.color;
        GUI.color = new Color(0.073f, 0.073f, 0.078f, 0.25f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previousColor;
    }

    private void DrawPanelTitle(Rect panelRect, string title)
    {
        const float titleHeight = 28f;

        if (panelTitleStyle == null)
        {
            panelTitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontStyle = FontStyle.Bold,
                fontSize = 12,
                normal = { textColor = Color.white }
            };
        }

        Rect titleRect = new Rect(panelRect.x, panelRect.y, panelRect.width, titleHeight);

        Color previousColor = GUI.color;
        GUI.color = new Color(0.103f, 0.102f, 0.109f, 0.25f);
        GUI.DrawTexture(titleRect, Texture2D.whiteTexture);
        GUI.color = previousColor;

        GUI.Label(
            new Rect(titleRect.x + 12f, titleRect.y, titleRect.width - 24f, titleRect.height),
            title,
            panelTitleStyle);
    }

    private void DrawRotatedArrow(Rect arrowRect, Vector2 pivot, float angle)
    {
        Matrix4x4 previousMatrix = GUI.matrix;
        Matrix4x4 scaleMatrix = Matrix4x4.Scale(
            new Vector3(HudScale, HudScale, 1f));

        Matrix4x4 pivotRotation =
            Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f)) *
            Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, angle)) *
            Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));

        GUI.matrix = scaleMatrix * pivotRotation * scaleMatrix.inverse * previousMatrix;

        try
        {
            GUI.DrawTexture(arrowRect, arrowTex);
        }
        finally
        {
            GUI.matrix = previousMatrix;
        }
    }

    #endregion
}