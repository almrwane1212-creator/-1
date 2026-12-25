using UnityEditor;
using UnityEngine;

public static class Phase2ProjectValidator
{
    private static readonly string[] RequiredScenes =
    {
        "Assets/SuqoorAlMaidan/Scenes/MainMenu.unity",
        "Assets/SuqoorAlMaidan/Scenes/Phase1_Training.unity"
    };

    private static readonly string[] RequiredPrefabs =
    {
        "Assets/SuqoorAlMaidan/Prefabs/Player.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/Weapon.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/EnemyScout.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/EnemyAssault.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/EnemyHeavy.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/DesertVehicle.prefab"
    };

    [MenuItem("Suqoor AlMaidan/Phase 2/Validate Scenes and Prefabs")]
    public static bool Validate()
    {
        int errors = 0;
        foreach (string path in RequiredScenes)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                Debug.LogError("Phase 2: المشهد مفقود: " + path);
                errors++;
            }
        }

        foreach (string path in RequiredPrefabs)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab)
            {
                Debug.LogError("Phase 2: الـPrefab مفقود: " + path);
                errors++;
                continue;
            }
            if (path.EndsWith("Player.prefab"))
            {
                if (prefab.tag != "Player") { Debug.LogError("Player.prefab يفتقد وسم Player"); errors++; }
                if (!prefab.GetComponent<PlayerController>()) { Debug.LogError("Player.prefab يفتقد PlayerController"); errors++; }
                if (!prefab.GetComponent<HealthSystem>()) { Debug.LogError("Player.prefab يفتقد HealthSystem"); errors++; }
            }
            if (path.EndsWith("Weapon.prefab") && !prefab.GetComponent<WeaponController>()) { Debug.LogError("Weapon.prefab يفتقد WeaponController"); errors++; }
            if (path.Contains("Enemy"))
            {
                if (!prefab.GetComponent<EnemySoldierAI>()) { Debug.LogError(path + " يفتقد EnemySoldierAI"); errors++; }
                if (!prefab.GetComponent<HealthSystem>()) { Debug.LogError(path + " يفتقد HealthSystem"); errors++; }
            }
            if (path.EndsWith("DesertVehicle.prefab") && !prefab.GetComponent<VehicleController>()) { Debug.LogError("DesertVehicle.prefab يفتقد VehicleController"); errors++; }
        }

        EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
        foreach (string path in RequiredScenes)
        {
            bool registered = false;
            foreach (EditorBuildSettingsScene scene in buildScenes) if (scene.path == path && scene.enabled) registered = true;
            if (!registered) { Debug.LogError("المشهد غير مسجل في Build Settings: " + path); errors++; }
        }

        if (errors == 0)
        {
            Debug.Log("Phase 2 validation: PASS — المشاهد والـPrefabs مسجلة ومترابطة.");
            return true;
        }

        Debug.LogError("Phase 2 validation: FAILED — عدد الأخطاء: " + errors);
        return false;
    }
}
