using UnityEngine;
using UnityEngine.Rendering.Universal;

public class OGCamera_New : MonoBehaviour
{
    Camera starfieldCamera;
    Camera planetCamera;
    Camera mainCamera;
    Camera cockpitCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateCameras();
    }

    // Update is called once per frame
    void Update()
    {
        RotateStarfieldAndPlanetCamera();
    }

    #region

    //This rotates the starfield and planet camera to follow the main camera
    void RotateStarfieldAndPlanetCamera()
    {
        starfieldCamera.transform.rotation = mainCamera.transform.rotation;
        planetCamera.transform.rotation = mainCamera.transform.rotation;
    }

    #endregion

    #region camera creation

    //This creates cameras
    void CreateCameras()
    {
        //Create starfield camera
        GameObject starfieldCameraGO = new GameObject();
        starfieldCameraGO.name = "Starfield Camera";
        starfieldCamera = starfieldCameraGO.AddComponent<Camera>();
        starfieldCamera.nearClipPlane = 0.01f;
        starfieldCamera.cullingMask = LayerMask.GetMask("starfield");
        var starfieldCameraData = starfieldCamera.GetUniversalAdditionalCameraData();
        starfieldCameraData.renderPostProcessing = true;

        //Create planet camera
        GameObject planetCameraGO = new GameObject();
        planetCameraGO.name = "Planet Camera";
        planetCamera = planetCameraGO.AddComponent<Camera>();
        planetCamera.cullingMask = LayerMask.GetMask("planet");
        planetCamera.nearClipPlane = 0.01f;
        var planetCameraData = planetCamera.GetUniversalAdditionalCameraData();
        planetCameraData.renderType = CameraRenderType.Overlay;

        //Create main camera
        GameObject mainCameraGO = new GameObject();
        mainCameraGO.name = "Main Camera";
        mainCameraGO.tag = "MainCamera";
        mainCameraGO.AddComponent<AudioListener>();
        mainCamera = mainCameraGO.AddComponent<Camera>();
        mainCamera.cullingMask = LayerMask.GetMask("Default", "collision_asteroid", "collision01", "collision02", "collision03", "collision04", "collision05", "collision06", "collision07", "collision08", "collision09", "collision10", "collision11", "collision12", "collision13", "collision14", "collision15", "collision16");
        mainCamera.nearClipPlane = 0.01f;
        mainCamera.farClipPlane = 90000;
        var mainCameraData = mainCamera.GetUniversalAdditionalCameraData();
        mainCameraData.renderType = CameraRenderType.Overlay;
        mainCameraData.renderPostProcessing = true;

        //Create cockpit camera
        GameObject cockpitCameraGO = new GameObject();
        cockpitCameraGO.name = "Cockpit Camera";
        cockpitCamera = cockpitCameraGO.AddComponent<Camera>();
        cockpitCamera.cullingMask = LayerMask.GetMask("cockpit");
        cockpitCamera.nearClipPlane = 0.01f;
        var cockpitCameraData = cockpitCamera.GetUniversalAdditionalCameraData();
        cockpitCameraData.renderType = CameraRenderType.Overlay;
        cockpitCameraData.renderPostProcessing = true;

        //Stack Cameras
        starfieldCameraData.cameraStack.Add(planetCamera);
        starfieldCameraData.cameraStack.Add(mainCamera);
        starfieldCameraData.cameraStack.Add(cockpitCamera);
    }

    //This unloads the cameras
    public void UnloadCameras()
    {
            GameObject.Destroy(mainCamera);
            GameObject.Destroy(cockpitCamera);
            GameObject.Destroy(starfieldCamera);
            GameObject.Destroy(planetCamera);
            GameObject.Destroy(this.gameObject);       
    }

    #endregion
}
