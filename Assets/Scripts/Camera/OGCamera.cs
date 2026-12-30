using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class OGCamera : MonoBehaviour
{
    //Key References
    OGInput ogInput;
    SmallShip smallShip;

    //Cameras
    Camera starfieldCamera;
    Camera planetCamera;
    public Camera mainCamera;

    //Cockpit
    GameObject cockpit;

    //Main Camera
    public Rigidbody shipRigidbody;
    public Transform target;
    public bool lookAtTarget;

    public float positionLagMultiplier = 0.05f;
    public float maxPositionOffset = 0.25f;
    public float positionSpringSpeed = 8f;

    public float rotationLagMultiplier = 2.0f;
    public float maxRotationOffset = 10f;
    public float rotationSpringSpeed = 8f;

    public float lookAtSpeed = 10f;

    private Vector3 initialLocalPosition;
    private Quaternion initialLocalRotation;
    private Vector3 previousVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ogInput = OGInputFunctions.GetOGInput();
        CreateCameras();
    }

    // Update is called once per frame
    void Update()
    {
        if (shipRigidbody == null)
        {
            FindSmallShip();
            FindRigidbody();
            ParentCameraToAnchor();
        }

        RotateStarfieldAndPlanetCamera();
        LookAtTarget();
    }

    #region

    void FindSmallShip()
    {
        Scene scene = SceneFunctions.GetScene();

        if (scene != null)
        {
            if (scene.mainShip != null)
            {
                smallShip = scene.mainShip.GetComponent<SmallShip>();
            }
        }
    }

    //This finds the rigidbody of the main ship
    void FindRigidbody()
    {
        Scene scene = SceneFunctions.GetScene();

        if (scene != null)
        {
           if (scene.mainShip != null)
           {
                shipRigidbody = scene.mainShip.GetComponent<Rigidbody>();
           }
        }
    }

    //This sets the camera to the anchor of the main sip
    void ParentCameraToAnchor()
    {
        Scene scene = SceneFunctions.GetScene();

        if (scene != null)
        {
            if (scene.mainShip != null)
            {
                Transform cameraAnchor = GameObjectUtils.FindChildTransformCalled(scene.mainShip.transform, "camera");
                mainCamera.transform.parent = cameraAnchor;
                mainCamera.transform.localPosition = Vector3.zero;
                mainCamera.transform.localRotation = Quaternion.identity;

                initialLocalPosition = mainCamera.transform.localPosition;
                initialLocalRotation = mainCamera.transform.localRotation;
            }
        }
    }

    #endregion

    #region

    //This rotates the starfield and planet camera to follow the main camera
    void RotateStarfieldAndPlanetCamera()
    {
        starfieldCamera.transform.rotation = mainCamera.transform.rotation;
        planetCamera.transform.rotation = mainCamera.transform.rotation;
    }

    //This rotates the main camera to look at the target
    void LookAtTarget()
    {
        if (mainCamera == null || smallShip == null)
        {
            return;
        }

        if (smallShip.target != null)
        {
            target = smallShip.target.transform;
        }

        bool isLookingAtTarget = ogInput != null && ogInput.focusCamera;
        bool hasFocusedTarget = isLookingAtTarget && target != null;

        Vector3 desiredLocalPosition = initialLocalPosition;
        Quaternion desiredLocalRotation = initialLocalRotation;

        if (isLookingAtTarget)
        {
            if (hasFocusedTarget)
            {
                Vector3 directionToTarget = target.position - mainCamera.transform.position;

                if (directionToTarget.sqrMagnitude > 0.0001f)
                {
                    Transform cameraParent = mainCamera.transform.parent;
                    Vector3 up = cameraParent != null ? cameraParent.up : Vector3.up;

                    Quaternion worldLookRotation =
                        Quaternion.LookRotation(directionToTarget, up);

                    desiredLocalRotation = cameraParent != null
                        ? Quaternion.Inverse(cameraParent.rotation) * worldLookRotation
                        : worldLookRotation;
                }
            }
            else
            {
                desiredLocalPosition += Vector3.forward * 0.1f;
            }
        }
        else
        {
            float gForceMagnitude =
                5f / 125f * Mathf.Min(smallShip.thrustSpeed, 50f);

            float variation = smallShip.thrustSpeed < 10f
                ? 0.005f
                : smallShip.thrustSpeed < 20f ? 0.01f : 0.015f;

            float swayX = variation * (Mathf.PerlinNoise(Time.time, 0.3f) - 0.5f);
            float swayY = variation * (Mathf.PerlinNoise(0.7f, Time.time) - 0.5f);

            float xLocation = 0.01f * smallShip.turnInput * gForceMagnitude + swayX;
            float yLocation = 0.01f * smallShip.pitchInput * gForceMagnitude + swayY;
            float zLocation = -0.0005f * smallShip.thrustSpeed;

            desiredLocalPosition += new Vector3(xLocation, yLocation, zLocation);
            desiredLocalRotation *= Quaternion.Euler(
                3f * smallShip.pitchInput,
                3f * smallShip.turnInput,
                3f * smallShip.rollInput);
        }

        mainCamera.transform.localPosition = Vector3.Lerp(
            mainCamera.transform.localPosition,
            desiredLocalPosition,
            Time.deltaTime * positionSpringSpeed);

        float rotationSpeed = hasFocusedTarget ? lookAtSpeed : rotationSpringSpeed;
        mainCamera.transform.localRotation = Quaternion.Slerp(
            mainCamera.transform.localRotation,
            desiredLocalRotation,
            Time.deltaTime * rotationSpeed);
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

        //Stack Cameras
        starfieldCameraData.cameraStack.Add(planetCamera);
        starfieldCameraData.cameraStack.Add(mainCamera);
    }

    //This unloads the cameras
    public void UnloadCameras()
    {
            GameObject.Destroy(mainCamera.gameObject);
            GameObject.Destroy(starfieldCamera.gameObject);
            GameObject.Destroy(planetCamera.gameObject);
            GameObject.Destroy(this.gameObject);       
    }

    #endregion
}
