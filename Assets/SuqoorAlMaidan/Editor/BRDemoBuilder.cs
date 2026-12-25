using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SuqoorAlMaidan;

public static class BRDemoBuilder
{
    [MenuItem("Suqoor AlMaidan/Create Phase 1 Demo Scene")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.55f, 0.6f, 0.7f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.55f, 0.65f, 0.75f);
        RenderSettings.fogDensity = 0.008f;

        GameObject light = new GameObject("Sun");
        Light sun = light.AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.15f;
        light.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        GameObject ground = CreatePrimitive("TrainingGround", PrimitiveType.Cube, new Vector3(0f, -0.5f, 0f), new Vector3(36f, 1f, 36f), new Color(0.24f, 0.32f, 0.24f));
        ground.isStatic = true;
        CreatePrimitive("Barrier_A", PrimitiveType.Cube, new Vector3(4f, 1f, 7f), new Vector3(8f, 2f, 1f), new Color(0.45f, 0.42f, 0.3f));
        CreatePrimitive("Barrier_B", PrimitiveType.Cube, new Vector3(-6f, 1f, 2f), new Vector3(1f, 2f, 9f), new Color(0.45f, 0.42f, 0.3f));
        GameObject vehicle = CreatePrimitive("DesertVehicle", PrimitiveType.Cube, new Vector3(8f, 0.9f, -7f), new Vector3(2.2f, 1.2f, 4f), new Color(0.08f, 0.22f, 0.16f));
        vehicle.AddComponent<VehicleController>();
        CreatePrimitive("Warehouse_A", PrimitiveType.Cube, new Vector3(11f, 2f, 8f), new Vector3(6f, 4f, 5f), new Color(0.28f, 0.31f, 0.36f));
        CreatePrimitive("Warehouse_B", PrimitiveType.Cube, new Vector3(-12f, 2f, -7f), new Vector3(5f, 4f, 7f), new Color(0.28f, 0.31f, 0.36f));
        for (int i = 0; i < 8; i++)
            CreatePrimitive("CoverCrate_" + i, PrimitiveType.Cube, new Vector3(-10f + (i % 4) * 5f, 0.6f, -1f + (i / 4) * 3f), new Vector3(1.4f, 1.2f, 1.4f), new Color(0.42f, 0.3f, 0.16f));

        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.1f, -8f);
        CharacterController cc = player.AddComponent<CharacterController>(); cc.height = 1.8f; cc.radius = 0.38f;
        PlayerController movement = player.AddComponent<PlayerController>();
        WeaponController weapon = player.AddComponent<WeaponController>();
        player.AddComponent<HealthSystem>();
        player.AddComponent<PlayerInventory>();
        player.AddComponent<VehicleInteraction>();
        GameObject playerBody = CreatePrimitive("PlayerBody", PrimitiveType.Capsule, player.transform.position, new Vector3(0.72f, 0.95f, 0.72f), new Color(0.12f, 0.24f, 0.34f));
        playerBody.transform.SetParent(player.transform);
        playerBody.transform.localPosition = Vector3.zero;
        Object.DestroyImmediate(playerBody.GetComponent<CapsuleCollider>());
        GameObject playerHead = CreatePrimitive("PlayerHead", PrimitiveType.Sphere, player.transform.position + Vector3.up * 1.05f, new Vector3(0.42f, 0.42f, 0.42f), new Color(0.55f, 0.32f, 0.2f));
        playerHead.transform.SetParent(player.transform);
        playerHead.transform.localPosition = Vector3.up * 1.05f;
        Object.DestroyImmediate(playerHead.GetComponent<SphereCollider>());

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>(); cam.fieldOfView = 68f;
        ThirdPersonCamera follow = cameraObject.AddComponent<ThirdPersonCamera>();
        follow.target = player.transform; movement.cameraTransform = cameraObject.transform; weapon.playerCamera = cam;
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 2f, -5f);

        for (int i = 0; i < 5; i++)
        {
            GameObject target = CreatePrimitive("TrainingTarget_" + (i + 1), PrimitiveType.Capsule, new Vector3(-8f + i * 4f, 1.1f, 7f + (i % 2) * 2f), new Vector3(1.2f, 2.2f, 1.2f), new Color(0.75f, 0.08f, 0.05f));
            target.AddComponent<TargetDummy>();
        }

        for (int i = 0; i < 3; i++)
        {
            EnemyArchetype type = i == 0 ? EnemyArchetype.Scout : (i == 1 ? EnemyArchetype.Assault : EnemyArchetype.Heavy);
            Color enemyColor = type == EnemyArchetype.Scout ? new Color(0.1f, 0.65f, 0.25f) : (type == EnemyArchetype.Heavy ? new Color(0.55f, 0.08f, 0.08f) : new Color(0.18f, 0.08f, 0.12f));
            GameObject enemy = CreatePrimitive("Enemy_" + type, PrimitiveType.Capsule, new Vector3(-7f + i * 7f, 1.1f, 1f + i * 2f), new Vector3(1.1f, 2.1f, 1.1f), enemyColor);
            enemy.AddComponent<HealthSystem>();
            EnemySoldierAI ai = enemy.AddComponent<EnemySoldierAI>();
            ai.archetype = type;
        }

        GameObject zone = CreatePrimitive("SafeZone", PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0f), new Vector3(15f, 0.03f, 15f), new Color(0.12f, 0.55f, 0.85f));
        Object.DestroyImmediate(zone.GetComponent<CapsuleCollider>());
        zone.AddComponent<SafeZoneController>();

        GameObject extraction = CreatePrimitive("ExtractionZone", PrimitiveType.Cylinder, new Vector3(0f, 0.06f, 12f), new Vector3(3f, 0.04f, 3f), new Color(0.12f, 0.85f, 0.28f));
        CapsuleCollider extractionCollider = extraction.GetComponent<CapsuleCollider>(); extractionCollider.isTrigger = true;
        extraction.AddComponent<ExtractionZone>();

        GameObject pickup = CreatePrimitive("AmmoPickup", PrimitiveType.Cube, new Vector3(3f, 0.6f, -5f), new Vector3(1f, 1f, 1f), new Color(1f, 0.75f, 0.05f));
        BoxCollider pickupCollider = pickup.GetComponent<BoxCollider>(); pickupCollider.isTrigger = true;
        pickup.AddComponent<AmmoPickup>();

        CreateLootPickup("MedkitPickup", LootType.Medkit, new Vector3(-3f, 0.6f, -4f), new Color(0.85f, 0.12f, 0.12f), 35);
        CreateLootPickup("ArmorPickup", LootType.Armor, new Vector3(6f, 0.6f, -1f), new Color(0.12f, 0.45f, 0.85f), 35);

        GameObject canvas = new GameObject("HUD");
        Canvas ui = canvas.AddComponent<Canvas>(); ui.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.AddComponent<UnityEngine.UI.CanvasScaler>(); canvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        SimpleHUD hud = canvas.AddComponent<SimpleHUD>(); hud.weapon = weapon;
        canvas.AddComponent<MobileControls>();
        canvas.AddComponent<MinimapUI>();
        canvas.AddComponent<CombatFeedbackUI>();

        GameObject sceneManager = new GameObject("SceneTransitionManager");
        sceneManager.AddComponent<SceneTransitionManager>();
        GameObject matchSystems = new GameObject("MatchSystems");
        matchSystems.AddComponent<TrainingMenuButtons>();
        matchSystems.AddComponent<MatchManager>();
        matchSystems.AddComponent<MobilePerformanceSettings>();
        matchSystems.AddComponent<MissionSystem>();
        matchSystems.AddComponent<MatchStats>();
        matchSystems.AddComponent<PauseMenuController>();
        matchSystems.AddComponent<AudioFeedback>();

        string folder = "Assets/SuqoorAlMaidan/Scenes";
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/SuqoorAlMaidan", "Scenes");
        EditorSceneManager.SaveScene(scene, folder + "/Phase1_Training.unity");
        MainMenuBuilder.RegisterBuildScenes();
        Selection.activeGameObject = player;
        Debug.Log("صقور الميدان: تم إنشاء مشهد التدريب بنجاح. اضغط Play للتجربة.");
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type); obj.name = name; obj.transform.position = position; obj.transform.localScale = scale;
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer) { Material material = new Material(Shader.Find("Standard")); material.color = color; renderer.sharedMaterial = material; }
        return obj;
    }

    private static void CreateLootPickup(string name, LootType type, Vector3 position, Color color, int amount)
    {
        GameObject pickup = CreatePrimitive(name, PrimitiveType.Cube, position, Vector3.one, color);
        BoxCollider collider = pickup.GetComponent<BoxCollider>(); collider.isTrigger = true;
        LootPickup loot = pickup.AddComponent<LootPickup>(); loot.lootType = type; loot.amount = amount;
    }
}
