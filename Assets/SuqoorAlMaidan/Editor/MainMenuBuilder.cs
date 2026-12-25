using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SuqoorAlMaidan;

public static class MainMenuBuilder
{
    private const string SceneFolder = "Assets/SuqoorAlMaidan/Scenes";
    private const string MenuPath = SceneFolder + "/MainMenu.unity";
    private const string TrainingPath = SceneFolder + "/Phase1_Training.unity";

    [MenuItem("Suqoor AlMaidan/Create Main Menu Scene")]
    public static void CreateMainMenu()
    {
        EnsureSceneFolder();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.08f, 0.1f, 0.16f);

        GameObject background = GameObject.CreatePrimitive(PrimitiveType.Cube);
        background.name = "MenuBackground";
        background.transform.position = new Vector3(0f, 0f, 8f);
        background.transform.localScale = new Vector3(24f, 14f, 1f);
        SetColor(background, new Color(0.035f, 0.07f, 0.12f));
        Object.DestroyImmediate(background.GetComponent<BoxCollider>());

        GameObject lightObject = new GameObject("MenuLight");
        Light light = lightObject.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(35f, -25f, 0f);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>(); camera.transform.position = new Vector3(0f, 0f, -10f);
        camera.transform.rotation = Quaternion.identity; camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.015f, 0.025f, 0.05f);

        GameObject manager = new GameObject("SceneTransitionManager");
        manager.AddComponent<SceneTransitionManager>();
        MainMenuController menu = manager.AddComponent<MainMenuController>();
        manager.AddComponent<MobilePerformanceSettings>();
        GameSettingsController settings = manager.AddComponent<GameSettingsController>();

        GameObject canvasObject = new GameObject("MainMenuCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        Text title = CreateText(canvasObject.transform, "صقور الميدان", 72, new Vector2(0f, 260f), new Vector2(1000f, 120f), new Color(1f, 0.78f, 0.18f));
        title.alignment = TextAnchor.MiddleCenter;
        Text subtitle = CreateText(canvasObject.transform, "ميدان التدريب — المرحلة الأولى", 28, new Vector2(0f, 175f), new Vector2(900f, 60f), Color.white);
        subtitle.alignment = TextAnchor.MiddleCenter;

        Button start = CreateButton(canvasObject.transform, "بدء التدريب", new Vector2(0f, 65f));
        start.onClick.AddListener(menu.StartTraining);
        Button settingsButton = CreateButton(canvasObject.transform, "الإعدادات", new Vector2(0f, -25f));
        settingsButton.onClick.AddListener(settings.TogglePanel);
        Button exit = CreateButton(canvasObject.transform, "خروج", new Vector2(0f, -115f));
        exit.onClick.AddListener(menu.ExitGame);
        menu.profileLabel = CreateText(canvasObject.transform, "", 22, new Vector2(0f, -230f), new Vector2(900f, 100f), new Color(0.85f, 0.9f, 1f));
        menu.profileLabel.alignment = TextAnchor.MiddleCenter;
        menu.versionLabel = CreateText(canvasObject.transform, "", 20, new Vector2(0f, -330f), new Vector2(900f, 50f), new Color(0.7f, 0.78f, 0.86f));
        menu.versionLabel.alignment = TextAnchor.MiddleCenter;

        EditorSceneManager.SaveScene(scene, MenuPath);
        RegisterBuildScenes();
        EditorSceneManager.OpenScene(MenuPath);
        Debug.Log("صقور الميدان: تم إنشاء القائمة الرئيسية وتسجيل المشاهد في Build Settings.");
    }

    public static void RegisterBuildScenes()
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
        if (System.IO.File.Exists(MenuPath)) scenes.Add(new EditorBuildSettingsScene(MenuPath, true));
        if (System.IO.File.Exists(TrainingPath)) scenes.Add(new EditorBuildSettingsScene(TrainingPath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static Text CreateText(Transform parent, string value, int size, Vector2 position, Vector2 dimensions, Color color)
    {
        GameObject obj = new GameObject("Text_" + value); obj.transform.SetParent(parent, false);
        Text text = obj.AddComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); text.text = value; text.fontSize = size; text.color = color;
        RectTransform rect = text.rectTransform; rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
        return text;
    }

    private static Button CreateButton(Transform parent, string label, Vector2 position)
    {
        GameObject obj = new GameObject("Button_" + label); obj.transform.SetParent(parent, false);
        Image image = obj.AddComponent<Image>(); image.color = new Color(0.12f, 0.3f, 0.46f, 0.95f);
        Button button = obj.AddComponent<Button>(); button.targetGraphic = image;
        ColorBlock colors = button.colors; colors.highlightedColor = new Color(0.2f, 0.48f, 0.68f); colors.pressedColor = new Color(0.08f, 0.2f, 0.32f); button.colors = colors;
        RectTransform rect = obj.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f); rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = new Vector2(420f, 82f);
        Text text = CreateText(obj.transform, label, 32, Vector2.zero, new Vector2(420f, 82f), Color.white); text.alignment = TextAnchor.MiddleCenter;
        return button;
    }

    private static void SetColor(GameObject obj, Color color)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer) { Material material = new Material(Shader.Find("Standard")); material.color = color; renderer.sharedMaterial = material; }
    }

    private static void EnsureSceneFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/SuqoorAlMaidan")) AssetDatabase.CreateFolder("Assets", "SuqoorAlMaidan");
        if (!AssetDatabase.IsValidFolder(SceneFolder)) AssetDatabase.CreateFolder("Assets/SuqoorAlMaidan", "Scenes");
    }
}
