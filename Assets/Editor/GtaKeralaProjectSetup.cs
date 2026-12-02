using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GtaKeralaProjectSetup
{
    [MenuItem("Tools/GTA KERALA/Create Prototype Scene")]
    public static void CreatePrototypeScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Camera camera = Camera.main;
        if (!camera)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
        }
        camera.transform.position = new Vector3(0f, 5f, -8f);
        camera.transform.rotation = Quaternion.Euler(18f, 0f, 0f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Prototype Ground";
        ground.transform.position = new Vector3(0f, -0.12f, 0f);
        ground.transform.localScale = new Vector3(60f, 1f, 60f);

        GameObject cityObject = new GameObject("Veyrapuram City Generator");
        VeyrapuramBlockoutBuilder city = cityObject.AddComponent<VeyrapuramBlockoutBuilder>();
        city.Build();

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.2f, -3f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 1.8f;
        characterController.radius = 0.38f;
        characterController.center = new Vector3(0f, 0.9f, 0f);
        player.AddComponent<GtaKeralaPlayerController>();
        player.AddComponent<GtaKeralaMobileHud>();

        GtaKeralaFollowCamera follow = camera.gameObject.AddComponent<GtaKeralaFollowCamera>();
        follow.target = player.transform;

        CreatePlayerVehicle(new Vector3(3f, 0.5f, -1f), "Malavara Starter Car");

        GameObject pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        pedestrian.name = "Ambient Pedestrian";
        pedestrian.transform.position = new Vector3(-6f, 1f, -8f);
        Object.DestroyImmediate(pedestrian.GetComponent<CapsuleCollider>());
        GtaKeralaPedestrianWalker walker = pedestrian.AddComponent<GtaKeralaPedestrianWalker>();
        Transform[] walkingRoute = CreateRoute("Pedestrian Route", new Vector3[]
        {
            new Vector3(-8f, 0.1f, -8f), new Vector3(-8f, 0.1f, 8f),
            new Vector3(8f, 0.1f, 8f), new Vector3(8f, 0.1f, -8f)
        });
        walker.SetWaypoints(walkingRoute);

        GameObject trafficCar = CreatePlayerVehicle(new Vector3(-10f, 0.5f, -20f), "Ambient Traffic Car");
        GtaKeralaVehicle trafficVehicle = trafficCar.GetComponent<GtaKeralaVehicle>();
        if (trafficVehicle) Object.DestroyImmediate(trafficVehicle);
        GtaKeralaTrafficAgent traffic = trafficCar.AddComponent<GtaKeralaTrafficAgent>();
        Transform[] trafficRoute = CreateRoute("Traffic Route", new Vector3[]
        {
            new Vector3(-18f, 0.1f, -24f), new Vector3(18f, 0.1f, -24f),
            new Vector3(18f, 0.1f, 24f), new Vector3(-18f, 0.1f, 24f)
        });
        traffic.SetRoute(trafficRoute);

        if (scene.IsValid())
        {
            const string folder = "Assets/Scenes";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            EditorSceneManager.SaveScene(scene, folder + "/GTAKerala_Prototype.unity");
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("GTA KERALA", "Prototype scene created. Press Play to test the greybox. Check the Console for any setup issues.", "OK");
        }
    }

    static GameObject CreatePlayerVehicle(Vector3 position, string objectName)
    {
        GameObject car = new GameObject(objectName);
        car.transform.position = position;
        Rigidbody body = car.AddComponent<Rigidbody>();
        body.mass = 1100f;
        BoxCollider box = car.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.7f, 0f);
        box.size = new Vector3(1.9f, 1.2f, 4.1f);
        CreateCarPart(car.transform, "Body", new Vector3(0f, 0.68f, 0f), new Vector3(1.9f, 0.65f, 4.1f), PrimitiveType.Cube);
        CreateCarPart(car.transform, "Cabin", new Vector3(0f, 1.28f, -0.35f), new Vector3(1.55f, 0.75f, 1.9f), PrimitiveType.Cube);
        for (int side = -1; side <= 1; side += 2)
        for (int axle = -1; axle <= 1; axle += 2)
        {
            GameObject wheel = CreateCarPart(car.transform, "Wheel",
                new Vector3(side * 0.98f, 0.36f, axle * 1.28f), new Vector3(0.55f, 0.55f, 0.28f), PrimitiveType.Cylinder);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }
        car.AddComponent<GtaKeralaVehicle>();
        return car;
    }

    static GameObject CreateCarPart(Transform parent, string objectName, Vector3 localPosition,
        Vector3 localScale, PrimitiveType type)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = objectName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Collider collider = part.GetComponent<Collider>();
        if (collider) Object.DestroyImmediate(collider);
        return part;
    }

    static Transform[] CreateRoute(string routeName, Vector3[] positions)
    {
        GameObject routeRoot = new GameObject(routeName);
        Transform[] points = new Transform[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject point = new GameObject("Waypoint " + (i + 1));
            point.transform.SetParent(routeRoot.transform, false);
            point.transform.position = positions[i];
            points[i] = point.transform;
        }
        return points;
    }
}
