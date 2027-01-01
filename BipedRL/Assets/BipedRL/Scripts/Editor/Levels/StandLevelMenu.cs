using System.IO;
using BipedRL.Agents;
using BipedRL.Editor.RobotBuilding;
using BipedRL.Game;
using BipedRL.Pushes;
using BipedRL.Training;
using BipedRL.UI;
using Unity.MLAgents.Policies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace BipedRL.Editor.Levels
{
    /// <summary>
    /// Editor menu that creates level 1: the robot used by the levels, the opponent and HUD
    /// settings, and the scene. Assets and scenes that already exist are never overwritten.
    /// </summary>
    public static class StandLevelMenu
    {
        private const string ScenesFolder = "Assets/BipedRL/Scenes/Levels";
        private const string ScenePath = ScenesFolder + "/StandLevel.unity";
        private const string LevelAgentPrefabPath = H1AssetPaths.PrefabsFolder + "/H1LevelAgent.prefab";
        private const string LevelConfigsFolder = H1AssetPaths.ConfigsFolder + "/Levels";
        private const string LocomotionConfigsFolder = H1AssetPaths.ConfigsFolder + "/Locomotion";
        private const string UiFolder = "Assets/BipedRL/UI";

        [MenuItem("BipedRL/Levels/Create Stand Level")]
        private static void CreateStandLevel()
        {
            if (File.Exists(H1AssetPaths.ToFullPath(ScenePath)))
            {
                Debug.Log($"{ScenePath} already exists; nothing was changed.");
                return;
            }

            var trainingAgent = AssetDatabase.LoadAssetAtPath<GameObject>(H1AssetPaths.LocomotionAgentPrefab);
            if (trainingAgent == null)
            {
                Debug.LogError($"Could not find the agent prefab at {H1AssetPaths.LocomotionAgentPrefab}. Create it first.");
                return;
            }

            // The new scene replaces the open one, so unsaved changes must be dealt with first.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            RobotSettingsAssets.EnsureFolder(ScenesFolder);
            RobotSettingsAssets.EnsureFolder(LevelConfigsFolder);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            LocomotionAgent agent = LoadOrCreateLevelAgent(trainingAgent);
            CreateGround();
            PlaceCamera();

            var level = new GameObject("StandLevel").AddComponent<StandLevel>();
            level.Configure("Level 1: Stand", agent, FallConditions(),
                            LoadOrCreate<OpponentSettings>("StandOpponent"), LoadOrCreate<ScoreSettings>("ScoreSettings"));
            new GameObject("GameBootstrap").AddComponent<GameBootstrap>().Configure(level, CreateHud());

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"Created {ScenePath}. Assign a policy to the Stand Level object.");
        }

        // A variant of the training agent, so both always share the observations, the actions
        // and the decision rate. It leaves out the training tools: no noise, no random starts,
        // no rewards, and its episode never ends, because the level decides when a run is over.
        private static LocomotionAgent LoadOrCreateLevelAgent(GameObject trainingAgent)
        {
            var existing = AssetDatabase.LoadAssetAtPath<LocomotionAgent>(LevelAgentPrefabPath);
            if (existing != null)
            {
                return existing;
            }

            var root = (GameObject)PrefabUtility.InstantiatePrefab(trainingAgent);
            try
            {
                Object.DestroyImmediate(root.GetComponent<RandomPusher>());
                Object.DestroyImmediate(root.GetComponent<DomainRandomizer>());
                Object.DestroyImmediate(root.GetComponent<RandomVelocityTargets>());
                root.AddComponent<FixedVelocityTarget>();

                var agent = root.GetComponent<LocomotionAgent>();
                agent.Configure(LoadOrCreate<EpisodeConfig>("LevelEpisode"), null);
                agent.MaxStep = 0;

                // The level enables it once the whole robot is awake.
                agent.enabled = false;
                root.GetComponent<BehaviorParameters>().DeterministicInference = true;

                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, LevelAgentPrefabPath);
                Debug.Log($"Created {LevelAgentPrefabPath}.");
                return prefab.GetComponent<LocomotionAgent>();
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static TerminationCondition[] FallConditions()
        {
            return new TerminationCondition[]
            {
                AssetDatabase.LoadAssetAtPath<PelvisContactCondition>($"{LocomotionConfigsFolder}/PelvisContactCondition.asset"),
                AssetDatabase.LoadAssetAtPath<LeanLimitCondition>($"{LocomotionConfigsFolder}/LeanLimitCondition.asset")
            };
        }

        private static void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(3f, 1f, 3f);
            ground.GetComponent<Collider>().sharedMaterial =
                AssetDatabase.LoadAssetAtPath<PhysicsMaterial>($"{H1AssetPaths.ConfigsFolder}/Ground.physicMaterial");
        }

        // In front of the robot and to one side, far enough to keep it in view when it steps away.
        private static void PlaceCamera()
        {
            Transform camera = Camera.main.transform;
            camera.position = new Vector3(2.5f, 1.8f, 4f);
            camera.LookAt(new Vector3(0f, 0.9f, 0f));
        }

        private static Hud CreateHud()
        {
            var hudObject = new GameObject("Hud");
            var document = hudObject.AddComponent<UIDocument>();
            document.panelSettings = LoadOrCreatePanelSettings();
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{UiFolder}/StandLevelHud.uxml");
            return hudObject.AddComponent<Hud>();
        }

        private static PanelSettings LoadOrCreatePanelSettings()
        {
            string path = $"{UiFolder}/GamePanelSettings.asset";
            var settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            if (settings != null)
            {
                return settings;
            }

            settings = ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>($"{UiFolder}/GameTheme.tss");
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            AssetDatabase.CreateAsset(settings, path);
            return settings;
        }

        private static T LoadOrCreate<T>(string assetName) where T : ScriptableObject
        {
            string path = $"{LevelConfigsFolder}/{assetName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
                Debug.Log($"Created {path}.");
            }

            return asset;
        }
    }
}
