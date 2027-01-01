using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionBriefing : MonoBehaviour
{
    //Galaxy map
    GameObject galaxyMap;
    float rotationSpeed = 2f;

    //Mission briefing
    public string briefingText;
    public string audioName;
    public string internalAudioFile;
    public bool distortion;
    public float distortionLevel;
    public AudioSource missionBriefingAudio;

    // Titles
    private GUIStyle panelTitleStyle;

    // Objectives Panel
    private Rect objectivesPanel;
    float leftPanelWidth;
    public List<string> missionObjectives = new List<string> { };
    private float lastObjectiveDropHeight = 50f;

    //Briefing Panel
    private float lastBriefingDropHeight = 50f;

    //Continue Button
    private Rect briefingPanel;
    private GUIStyle continueButtonStyle;

    // Bottom Bar
    private GUIStyle bottomBarStyle;
    private Texture2D solidGreyTexture;
    public string bottomBarText = "A NEW ALLY";

    //Scaling
    private const float ReferenceResolutionWidth = 1280f;
    private float HudScale => Mathf.Max(0.01f, Screen.width / ReferenceResolutionWidth);
    private float HudWidth => Screen.width / HudScale;
    private float HudHeight => Screen.height / HudScale;

    void Start()
    {
        GetGalaxyMap();
        RunMissionBriefing();
    }

    void Update()
    {
        SpinGalaxyMap();
    }

    void OnGUI()
    {
        Matrix4x4 previousMatrix = GUI.matrix;
        float scale = HudScale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f)) * previousMatrix;

        try
        {
            MissionObjectivesPanel();
            MissionBriefingPanel();
            ContinueButton();
            MessagePanel();
        }
        finally
        {
            GUI.matrix = previousMatrix;
        }
    }

    //This activates the mission briefing when called by a mission event
    void RunMissionBriefing()
    {
        //This gets the scene reference
        Scene scene = SceneFunctions.GetScene();

        //This pauses the game
        Time.timeScale = 0;

        //This pauses the event series
        MissionManager missionManager = MissionFunctions.GetMissionManager();
        missionManager.pauseEventSeries = true;

        //This makes the hud invisible
        Hud hud = GameObject.FindFirstObjectByType<Hud>();

        if (hud != null)
        {
            hud.displayHud = false;
        }

        //This mutes game sounds
        AudioFunctions.MuteSelectedAudio("externalvolume");
        AudioFunctions.MuteSelectedAudio("enginevolume");
        AudioFunctions.MuteSelectedAudio("explosionsvolume");
        AudioFunctions.MuteSelectedAudio("cockpitvolume");

        //This locks the player controls
        LockPlayerControls();

        //This starts the audio playing
        AudioSource missionBriefingAudio = null;

        if (audioName != "none" & internalAudioFile != "true")
        {
            missionBriefingAudio = AudioFunctions.PlayMissionAudioClip(null, audioName, "Voice", new Vector3(0, 0, 0), 0, 1, 500, 1f, 1, distortion, distortionLevel, true);
        }
        else if (audioName != "none" & internalAudioFile == "true")
        {
            missionBriefingAudio = AudioFunctions.PlayMissionAudioClip(null, audioName, "Voice", new Vector3(0, 0, 0), 0, 1, 500, 1f, 1, distortion, distortionLevel, true);
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    //This deactivates the menu and sets the time scale to zero so the player can start playing the game
    void CloseMissionBriefing()
    {
        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;

        //This unpauses the event series
        MissionManager missionManager = MissionFunctions.GetMissionManager();
        missionManager.pauseEventSeries = false;

        //This unmutes game sounds
        AudioFunctions.UnmuteSelectedAudio("externalvolume");
        AudioFunctions.UnmuteSelectedAudio("enginevolume");
        AudioFunctions.UnmuteSelectedAudio("explosionsvolume");
        AudioFunctions.UnmuteSelectedAudio("cockpitvolume");

        //This stopes the audio briefing if it is still playing
        if (missionBriefingAudio != null)
        {
            missionBriefingAudio.Stop();
        }

        //This turns the hud back on
        Hud hud = GameObject.FindFirstObjectByType<Hud>();

        if (hud != null)
        {
            hud.displayHud = true;
        }

        //This unlocks the player controls
        Task a = new Task(UnlockPlayerControlsAfter(2));

        //This destroys the environment
        GameObject.Destroy(this.gameObject);
    }

    void GetGalaxyMap()
    {
        Transform galaxyMapTransform = GameObjectUtils.FindChildTransformCalled(this.transform, "GalaxyMap");

        if (galaxyMapTransform != null)
        {
            galaxyMap = galaxyMapTransform.gameObject;
        }
    }

    void SpinGalaxyMap()
    {
        if (galaxyMap != null) 
        {
            galaxyMap.transform.Rotate(0f, rotationSpeed * Time.unscaledDeltaTime, 0f, Space.Self);
        }
    }

    void LockPlayerControls()
    {
        Scene scene = SceneFunctions.GetScene();

        if (scene != null)
        {
            SmallShip smallShip = scene.mainShip.GetComponent<SmallShip>();

            if (smallShip != null)
            {
                smallShip.controlLock = true;
            }
        }
    }

    IEnumerator UnlockPlayerControlsAfter(float time)
    {
        yield return new WaitForSeconds(time);

        Scene scene = SceneFunctions.GetScene();

        if (scene != null)
        {
            SmallShip smallShip = scene.mainShip.GetComponent<SmallShip>();

            if (smallShip != null)
            {
                smallShip.controlLock = false;
            }
        }
    }

    #region Panels

    void MissionObjectivesPanel()
    {
        leftPanelWidth = 220f;
        float textWidth = leftPanelWidth - 24f;

        objectivesPanel = new Rect(16f, 16f, leftPanelWidth, 10f + lastObjectiveDropHeight);

        DrawPanelBackground(objectivesPanel);
        DrawPanelTitle(objectivesPanel, "MISSION OBJECTIVES");

        float missionDrop = 36f;
        string combinedObjectives = "No active objectives";

        if (missionObjectives != null && missionObjectives.Count > 0)
        {
            combinedObjectives = string.Join("\n", missionObjectives);
        }

        GUIContent objectivesContent = new GUIContent(combinedObjectives);
        float objectivesHeight = GUI.skin.label.CalcHeight(objectivesContent, textWidth);

        GUI.Label(
            new Rect(objectivesPanel.x + 12f, objectivesPanel.y + missionDrop, textWidth, objectivesHeight),
            objectivesContent);

        lastObjectiveDropHeight = missionDrop + objectivesHeight + 6f;
    }

    void MissionBriefingPanel()
    {
        float panelSpacing = 12f;
        float commsY = objectivesPanel.y + objectivesPanel.height + panelSpacing;
        float textWidth = leftPanelWidth - 24f;

        briefingPanel = new Rect(16f, commsY, leftPanelWidth, 10f + lastBriefingDropHeight);

        DrawPanelBackground(briefingPanel);
        DrawPanelTitle(briefingPanel, "MISSION BRIEFING");

        float commsDrop = 36f;
        string combinedText = briefingText;

        GUIContent textContent = new GUIContent(combinedText);
        float textHeight = GUI.skin.label.CalcHeight(textContent, textWidth);

        GUI.Label(
            new Rect(briefingPanel.x + 12f, briefingPanel.y + commsDrop, textWidth, textHeight),
            textContent);

        lastBriefingDropHeight = commsDrop + textHeight + 6f;
    }

    void ContinueButton()
    {
        if (continueButtonStyle == null)
        {
            continueButtonStyle = new GUIStyle(panelTitleStyle)
            {
                padding = new RectOffset(12, 12, 0, 0)
            };
        }

        Rect buttonRect = new Rect(
            briefingPanel.x,
            briefingPanel.y + briefingPanel.height + 12f,
            leftPanelWidth,
            28f);

        Color previousColor = GUI.color;
        GUI.color = new Color(0.103f, 0.102f, 0.109f, 0.25f);
        GUI.DrawTexture(buttonRect, Texture2D.whiteTexture);
        GUI.color = previousColor;

        if (GUI.Button(buttonRect, "CONTINUE", continueButtonStyle))
        {
            CloseMissionBriefing();
        }
    }

    void MessagePanel()
    {
        if (solidGreyTexture == null)
        {
            solidGreyTexture = new Texture2D(1, 1);
            solidGreyTexture.SetPixel(0, 0, new Color(0.2f, 0.2f, 0.2f, 1f));
            solidGreyTexture.Apply();
        }

        if (bottomBarStyle == null)
        {
            bottomBarStyle = new GUIStyle(GUI.skin.box)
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
        GUI.Box(bottomBarRect, "     " + bottomBarText, bottomBarStyle);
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

    #endregion
}
