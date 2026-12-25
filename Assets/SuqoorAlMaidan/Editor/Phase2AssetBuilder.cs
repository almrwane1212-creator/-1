using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SuqoorAlMaidan;

public static class Phase2AssetBuilder
{
    private const string PrefabFolder = "Assets/SuqoorAlMaidan/Prefabs";

    [MenuItem("Suqoor AlMaidan/Phase 2/Create Scenes and Prefabs")]
    public static void CreatePhase2Assets()
    {
        EnsureFolder("Assets/SuqoorAlMaidan", "Prefabs");
        EnsureFolder("Assets/SuqoorAlMaidan", "Scenes");

        CreatePlayerPrefab();
        CreateWeaponPrefab();
        CreateEnemyPrefabs();
        CreateVehiclePrefab();

        BRDemoBuilder.CreateScene();
        MainMenuBuilder.CreateMainMenu();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Phase2ProjectValidator.Validate();
        Debug.Log("صقور الميدان: تم إنشاء مشاهد المرحلة الثانية وPrefabs اللاعب والأسلحة والأعداء والمركبات.");
    }

    private static void CreatePlayerPrefab()
    {
        GameObject root = new GameObject("PlayerPrefab");
        root.tag = "Player";
        root.AddComponent<CharacterController>();
        root.AddComponent<PlayerController>();
        root.AddComponent<WeaponController>();
        root.AddComponent<HealthSystem>();
        root.AddComponent<PlayerInventory>();
        root.AddComponent<VehicleInteraction>();
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule); body.name = "PlayerBody"; body.transform.SetParent(root.transform, false); body.transform.localScale = new Vector3(0.72f, 0.95f, 0.72f); Object.DestroyImmediate(body.GetComponent<CapsuleCollider>());
        SavePrefab(root, "Player.prefab");
    }

    private static void CreateWeaponPrefab()
    {
        GameObject root = new GameObject("WeaponPrefab");
        root.AddComponent<WeaponController>();
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube); visual.name = "WeaponVisual"; visual.transform.SetParent(root.transform, false); visual.transform.localPosition = new Vector3(0.25f, -0.1f, 0.45f); visual.transform.localScale = new Vector3(0.18f, 0.18f, 0.7f); Object.DestroyImmediate(visual.GetComponent<BoxCollider>());
        SavePrefab(root, "Weapon.prefab");
    }

    private static void CreateEnemyPrefabs()
    {
        CreateEnemyPrefab("EnemyScout", EnemyArchetype.Scout, new Color(0.1f, 0.65f, 0.25f));
        CreateEnemyPrefab("EnemyAssault", EnemyArchetype.Assault, new Color(0.18f, 0.08f, 0.12f));
        CreateEnemyPrefab("EnemyHeavy", EnemyArchetype.Heavy, new Color(0.55f, 0.08f, 0.08f));
    }

    private static void CreateEnemyPrefab(string name, EnemyArchetype type, Color color)
    {
        GameObject root = GameObject.CreatePrimitive(PrimitiveType.Capsule); root.name = name; root.transform.localScale = new Vector3(1.1f, 2.1f, 1.1f); root.GetComponent<Renderer>().sharedMaterial = CreateMaterial(name + "Material", color); root.AddComponent<HealthSystem>(); EnemySoldierAI ai = root.AddComponent<EnemySoldierAI>(); ai.archetype = type; SavePrefab(root, name + ".prefab");
    }

    private static void CreateVehiclePrefab()
    {
        GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cube); root.name = "DesertVehiclePrefab"; root.transform.localScale = new Vector3(2.2f, 1.2f, 4f); root.AddComponent<VehicleController>(); SavePrefab(root, "DesertVehicle.prefab");
    }

    private static void SavePrefab(GameObject root, string fileName)
    {
        PrefabUtility.SaveAsPrefabAsset(root, PrefabFolder + "/" + fileName);
        Object.DestroyImmediate(root);
    }

    private static Material CreateMaterial(string name, Color color)
    {
        Material material = new Material(Shader.Find("Standard")); material.name = name; material.color = color; return material;
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child)) AssetDatabase.CreateFolder(parent, child);
    }
}
