#!/usr/bin/env python3
from pathlib import Path
import re
import sys

root = Path(__file__).resolve().parents[1]
assets = root / "Assets" / "SuqoorAlMaidan"
files = sorted(assets.rglob("*.cs"))
errors = []

if not files:
    errors.append("No C# files found")

classes = []
for path in files:
    text = path.read_text(encoding="utf-8", errors="replace")
    if text.count("{") != text.count("}"):
        errors.append(f"Brace mismatch: {path.relative_to(root)}")
    classes.extend(re.findall(r"\bclass\s+(\w+)", text))

if len(classes) != len(set(classes)):
    duplicates = sorted({name for name in classes if classes.count(name) > 1})
    errors.append("Duplicate classes: " + ", ".join(duplicates))

required = [
    assets / "Editor" / "Phase2AssetBuilder.cs",
    assets / "Editor" / "Phase2ProjectValidator.cs",
    assets / "Editor" / "BuildAutomation.cs",
    root / ".github" / "workflows" / "build.yml",
    root / ".github" / "workflows" / "request-unity-activation.yml",
]
for path in required:
    if not path.exists():
        errors.append(f"Missing required file: {path.relative_to(root)}")

manifest = root / "Packages" / "manifest.json"
if not manifest.exists():
    errors.append("Missing Packages/manifest.json")

workflow = root / ".github" / "workflows" / "build.yml"
if workflow.exists():
    workflow_text = workflow.read_text(encoding="utf-8", errors="replace")
    required_workflow_tokens = [
        "game-ci/unity-builder@v4",
        "buildMethod: BuildAutomation.BuildAndroid",
        "needs: validate-project",
        "actions/upload-artifact@v4",
        "Builds/Android/SuqoorAlMaidan.apk",
        "androidExportType: androidPackage",
        "build-windows:",
        "targetPlatform: StandaloneWindows64",
        "buildMethod: BuildAutomation.BuildWindows",
        "Builds/Windows",
    ]
    for token in required_workflow_tokens:
        if token not in workflow_text:
            errors.append(f"Workflow missing required token: {token}")

activation_workflow = root / ".github" / "workflows" / "request-unity-activation.yml"
if activation_workflow.exists():
    activation_text = activation_workflow.read_text(encoding="utf-8", errors="replace")
    for token in [
        "on:\n  workflow_dispatch:",
        "secrets.UNITY_LICENSE",
        "secrets.UNITY_EMAIL",
        "secrets.UNITY_PASSWORD",
        "GameCI no longer supports generating ALF files in CI.",
    ]:
        if token not in activation_text:
            errors.append(f"Unity activation workflow missing required token: {token}")

build_script = assets / "Editor" / "BuildAutomation.cs"
if build_script.exists():
    build_text = build_script.read_text(encoding="utf-8", errors="replace")
    for token in ["Phase2AssetBuilder.CreatePhase2Assets", "BuildPipeline.BuildPlayer", "BuildTarget.Android", "BuildTarget.StandaloneWindows64", "BuildWindows()"]:
        if token not in build_text:
            errors.append(f"BuildAutomation missing required token: {token}")
    if "Phase2ProjectValidator.Validate()" not in build_text:
        errors.append("BuildAutomation must stop when Phase 2 validation fails")

validator = assets / "Editor" / "Phase2ProjectValidator.cs"
if validator.exists():
    validator_text = validator.read_text(encoding="utf-8", errors="replace")
    for token in [
        "Assets/SuqoorAlMaidan/Scenes/MainMenu.unity",
        "Assets/SuqoorAlMaidan/Scenes/Phase1_Training.unity",
        "Assets/SuqoorAlMaidan/Prefabs/Player.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/Weapon.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/EnemyScout.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/EnemyAssault.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/EnemyHeavy.prefab",
        "Assets/SuqoorAlMaidan/Prefabs/DesertVehicle.prefab",
        'prefab.tag != "Player"',
        "prefab.GetComponent<HealthSystem>()",
        "return true;",
        "return false;",
    ]:
        if token not in validator_text:
            errors.append(f"Phase2ProjectValidator missing required contract: {token}")

builder = assets / "Editor" / "Phase2AssetBuilder.cs"
if builder.exists():
    builder_text = builder.read_text(encoding="utf-8", errors="replace")
    for token in [
        "CreatePlayerPrefab();",
        "CreateWeaponPrefab();",
        "CreateEnemyPrefabs();",
        "CreateVehiclePrefab();",
        "BRDemoBuilder.CreateScene();",
        "MainMenuBuilder.CreateMainMenu();",
        'SavePrefab(root, "Player.prefab")',
        'root.tag = "Player";',
        'SavePrefab(root, "Weapon.prefab")',
        'SavePrefab(root, name + ".prefab")',
        'SavePrefab(root, "DesertVehicle.prefab")',
    ]:
        if token not in builder_text:
            errors.append(f"Phase2AssetBuilder missing required operation: {token}")

safe_zone = assets / "Scripts" / "SafeZoneController.cs"
if safe_zone.exists():
    safe_zone_text = safe_zone.read_text(encoding="utf-8", errors="replace")
    for token in [
        "startRadius = Mathf.Max(0f, startRadius);",
        "endRadius = Mathf.Clamp(endRadius, 0f, startRadius);",
        "damagePerTick = Mathf.Max(0, damagePerTick);",
        "shrinkDuration = Mathf.Max(0.01f, shrinkDuration);",
        "damageTick = Mathf.Max(0.05f, damageTick);",
    ]:
        if token not in safe_zone_text:
            errors.append(f"SafeZoneController missing runtime guard: {token}")

health = assets / "Scripts" / "HealthSystem.cs"
if health.exists():
    health_text = health.read_text(encoding="utf-8", errors="replace")
    for token in [
        "maxHealth = Mathf.Max(1, maxHealth);",
        "maxArmor = Mathf.Max(0, maxArmor);",
        "armor = Mathf.Clamp(armor, 0, maxArmor);",
        "armor = Mathf.Max(0, armor - absorbed);",
        "amount = Mathf.Max(0, amount - absorbed);",
        "public void AddArmor(int amount)",
    ]:
        if token not in health_text:
            errors.append(f"HealthSystem missing runtime guard or armor API: {token}")

loot = assets / "Scripts" / "LootPickup.cs"
if loot.exists():
    loot_text = loot.read_text(encoding="utf-8", errors="replace")
    for token in [
        "private void Awake() => amount = Mathf.Max(0, amount);",
        "health.AddArmor(amount);",
        "amount > 0 && health.armor < health.maxArmor",
    ]:
        if token not in loot_text:
            errors.append(f"LootPickup missing safe armor contract: {token}")

ammo_pickup = assets / "Scripts" / "AmmoPickup.cs"
if ammo_pickup.exists():
    ammo_text = ammo_pickup.read_text(encoding="utf-8", errors="replace")
    for token in [
        "private void Awake() => amount = Mathf.Max(0, amount);",
        "if (weapon && amount > 0)",
    ]:
        if token not in ammo_text:
            errors.append(f"AmmoPickup missing safe amount contract: {token}")

performance = assets / "Scripts" / "MobilePerformanceSettings.cs"
if performance.exists():
    performance_text = performance.read_text(encoding="utf-8", errors="replace")
    for token in [
        "QualitySettings.pixelLightCount",
        "QualitySettings.realtimeReflectionProbes",
        "AnisotropicFiltering.Disable",
        "AnisotropicFiltering.PerTextureLimit",
    ]:
        if token not in performance_text:
            errors.append(f"MobilePerformanceSettings missing optimization contract: {token}")

mobile_input = assets / "Scripts" / "MobileInputBridge.cs"
if mobile_input.exists():
    mobile_input_text = mobile_input.read_text(encoding="utf-8", errors="replace")
    for token in [
        "Mathf.Clamp(value, -1f, 1f)",
        "public static void Reset()",
        "JumpPressed = false",
        "ReloadPressed = false",
    ]:
        if token not in mobile_input_text:
            errors.append(f"MobileInputBridge missing input safety contract: {token}")

mobile_controls = assets / "Scripts" / "MobileControls.cs"
if mobile_controls.exists():
    mobile_controls_text = mobile_controls.read_text(encoding="utf-8", errors="replace")
    for token in [
        "private void OnApplicationFocus(bool hasFocus)",
        "private void OnApplicationPause(bool paused)",
        "if (!hasFocus) MobileInputBridge.Reset();",
        "if (paused) MobileInputBridge.Reset();",
    ]:
        if token not in mobile_controls_text:
            errors.append(f"MobileControls missing focus safety contract: {token}")

touch_button = assets / "Scripts" / "MobileTouchButton.cs"
if touch_button.exists():
    touch_button_text = touch_button.read_text(encoding="utf-8", errors="replace")
    for token in [
        "private void OnDisable() => SetState(false);",
        "public void OnPointerExit(PointerEventData eventData) => SetState(false);",
    ]:
        if token not in touch_button_text:
            errors.append(f"MobileTouchButton missing release safety contract: {token}")

weapon = assets / "Scripts" / "WeaponController.cs"
if weapon.exists():
    weapon_text = weapon.read_text(encoding="utf-8", errors="replace")
    for token in [
        "if (arsenal[i] == null) arsenal[i] = new WeaponProfile();",
        "arsenal[i].magazineSize = Mathf.Max(1, arsenal[i].magazineSize);",
        "arsenal[i].fireRate = Mathf.Max(0.01f, arsenal[i].fireRate);",
        "if (magazineAmmo == null || reserveAmmo == null || CurrentWeaponIndex >= magazineAmmo.Length || CurrentWeaponIndex >= reserveAmmo.Length) return;",
        "if (reserveAmmo == null || reserveAmmo.Length == 0 || CurrentWeaponIndex >= reserveAmmo.Length || amount <= 0) return;",
    ]:
        if token not in weapon_text:
            errors.append(f"WeaponController missing runtime guard: {token}")

enemy_ai = assets / "Scripts" / "EnemySoldierAI.cs"
if enemy_ai.exists():
    enemy_text = enemy_ai.read_text(encoding="utf-8", errors="replace")
    for token in [
        "detectionRange = Mathf.Max(0.1f, detectionRange);",
        "attackRange = Mathf.Clamp(attackRange, 0.1f, detectionRange);",
        "attackCooldown = Mathf.Max(0.05f, attackCooldown);",
        "if (!IsMovementBlocked(flat.normalized, distance))",
        "if (!IsMovementBlocked(direction.normalized, direction.magnitude))",
        "private bool IsMovementBlocked(Vector3 direction, float distance)",
        "return hit.collider.GetComponentInParent<HealthSystem>() != playerHealth;",
        "if (!Physics.Raycast(transform.position + Vector3.up, direction, out RaycastHit hit, distance)) return false;",
        "return hit.collider.GetComponentInParent<HealthSystem>() == playerHealth;",
    ]:
        if token not in enemy_text:
            errors.append(f"EnemySoldierAI missing runtime guard or LOS contract: {token}")

scene_transition = assets / "Scripts" / "SceneTransitionManager.cs"
if scene_transition.exists():
    transition_text = scene_transition.read_text(encoding="utf-8", errors="replace")
    for token in [
        "private void OnDestroy()",
        "if (string.IsNullOrWhiteSpace(sceneName))",
        "sceneName = sceneName.Trim();",
        "Time.timeScale = 1f;",
    ]:
        if token not in transition_text:
            errors.append(f"SceneTransitionManager missing safe transition contract: {token}")

result_ui = assets / "Scripts" / "MatchResultUI.cs"
if result_ui.exists():
    result_text = result_ui.read_text(encoding="utf-8", errors="replace")
    for token in [
        "retry.onClick.AddListener(RetryMatch);",
        "menu.onClick.AddListener(ReturnToMenu);",
        "private void RetryMatch()",
        "private void ReturnToMenu()",
        "else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);",
    ]:
        if token not in result_text:
            errors.append(f"MatchResultUI missing safe result action contract: {token}")

pause_menu = assets / "Scripts" / "PauseMenuController.cs"
if pause_menu.exists():
    pause_text = pause_menu.read_text(encoding="utf-8", errors="replace")
    for token in [
        "paused = false;",
        "private void OnDestroy()",
        "Time.timeScale = 1f;",
        "Time.timeScale = paused ? 0f : 1f;",
    ]:
        if token not in pause_text:
            errors.append(f"PauseMenuController missing safe pause contract: {token}")

vehicle_input = assets / "Scripts" / "VehicleInput.cs"
if vehicle_input.exists():
    vehicle_text = vehicle_input.read_text(encoding="utf-8", errors="replace")
    for token in ["public static void Reset()", "EnterPressed = false"]:
        if token not in vehicle_text:
            errors.append(f"VehicleInput missing reset contract: {token}")

if (assets / "Scripts" / "SceneTransitionManager.cs").exists():
    transition_text = (assets / "Scripts" / "SceneTransitionManager.cs").read_text(encoding="utf-8", errors="replace")
    for token in ["MobileInputBridge.Reset();", "VehicleInput.Reset();"]:
        if token not in transition_text:
            errors.append(f"SceneTransitionManager missing input reset: {token}")

vehicle = assets / "Scripts" / "VehicleController.cs"
if vehicle.exists():
    vehicle_text = vehicle.read_text(encoding="utf-8", errors="replace")
    for token in [
        "private void Awake()",
        "driveSpeed = Mathf.Max(0f, driveSpeed);",
        "turnSpeed = Mathf.Max(0f, turnSpeed);",
        "forward = Mathf.Clamp(forward, -1f, 1f);",
        "turn = Mathf.Clamp(turn, -1f, 1f);",
        "VehicleInput.Reset();",
    ]:
        if token not in vehicle_text:
            errors.append(f"VehicleController missing runtime guard: {token}")

player = assets / "Scripts" / "PlayerController.cs"
if player.exists():
    player_text = player.read_text(encoding="utf-8", errors="replace")
    for token in [
        "walkSpeed = Mathf.Max(0f, walkSpeed);",
        "sprintSpeed = Mathf.Max(walkSpeed, sprintSpeed);",
        "jumpHeight = Mathf.Max(0f, jumpHeight);",
        "gravity = Mathf.Min(-0.01f, gravity);",
    ]:
        if token not in player_text:
            errors.append(f"PlayerController missing movement guard: {token}")

if errors:
    print("PROJECT_VALIDATION=FAILED")
    for error in errors:
        print("-", error)
    sys.exit(1)

print("PROJECT_VALIDATION=PASS")
print("CSharpFiles=", len(files))
print("Classes=", len(classes))
print("UnityRuntimeTest=NOT_RUN")
print("SceneAssets=", len(list((root / "Assets").rglob("*.unity"))))
print("PrefabAssets=", len(list((root / "Assets").rglob("*.prefab"))))
print("WorkflowStaticChecks=PASS")
