using System;
using BipedRL.Agents;
using BipedRL.Editor.RobotBuilding;
using BipedRL.Pushes;
using BipedRL.Robot;
using BipedRL.Training;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Policies;
using UnityEditor;
using UnityEngine;

namespace BipedRL.Editor.Agents
{
    /// <summary>
    /// Editor menu that creates the locomotion agent prefab around the H1 prefab, with its
    /// episode configuration and the assets it uses. It can be run again: the episode then
    /// lists the current reward terms and conditions, an existing prefab gets any missing
    /// training robustness component, and assets that already exist keep their tuned values.
    /// </summary>
    public static class LocomotionAgentMenu
    {
        private const string BehaviorName = "Locomotion";

        private const string Folder = H1AssetPaths.ConfigsFolder + "/Locomotion";
        private const string EpisodeConfigPath = Folder + "/LocomotionEpisode.asset";

        // Unitree's episodes last 20 s and its policy runs at 50 Hz.
        private const float EpisodeSeconds = 20f;
        private const float PolicyPeriod = 0.02f;

        [MenuItem("BipedRL/Agents/Create Locomotion Agent")]
        private static void CreateLocomotionAgent()
        {
            RobotSettingsAssets.EnsureFolder(Folder);
            EpisodeConfig episode = UpdateEpisodeConfig();
            var ranges = LoadOrCreate<VelocityTargetRanges>();

            if (AssetDatabase.LoadAssetAtPath<GameObject>(H1AssetPaths.LocomotionAgentPrefab) != null)
            {
                UpdateTrainingRobustness(episode);
                return;
            }

            var robotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(H1AssetPaths.Prefab);
            if (robotPrefab == null)
            {
                Debug.LogError($"Could not find the robot prefab at {H1AssetPaths.Prefab}. Build it first.");
                return;
            }

            var root = new GameObject("H1LocomotionAgent");
            try
            {
                var robot = (GameObject)PrefabUtility.InstantiatePrefab(robotPrefab, root.transform);
                int jointCount = robot.GetComponent<RobotBody>().JointCount;

                // The agent first: the Decision Requester requires an Agent on the same object.
                var agent = root.AddComponent<LocomotionAgent>();
                agent.MaxStep = Mathf.RoundToInt(EpisodeSeconds / Time.fixedDeltaTime);

                var behavior = root.GetComponent<BehaviorParameters>();
                behavior.BehaviorName = BehaviorName;
                behavior.BrainParameters.VectorObservationSize = LocomotionAgent.ObservationSize(jointCount);
                behavior.BrainParameters.ActionSpec = ActionSpec.MakeContinuous(jointCount);

                var requester = root.AddComponent<DecisionRequester>();
                requester.DecisionPeriod = Mathf.RoundToInt(PolicyPeriod / Time.fixedDeltaTime);
                requester.TakeActionsBetweenDecisions = false;

                root.AddComponent<RandomVelocityTargets>().Configure(ranges);
                AddTrainingRobustness(root, episode);

                PrefabUtility.SaveAsPrefabAsset(root, H1AssetPaths.LocomotionAgentPrefab);
                Debug.Log($"Created {H1AssetPaths.LocomotionAgentPrefab}.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        // A prefab made before the robustness settings existed gets them without being
        // rebuilt, so the scenes that use it keep their reference.
        private static void UpdateTrainingRobustness(EpisodeConfig episode)
        {
            string path = H1AssetPaths.LocomotionAgentPrefab;
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                AddTrainingRobustness(root, episode);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                Debug.Log($"Updated the training robustness components of {path}.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // Unitree's robustness settings: observation noise, a random start, friction and
        // pelvis mass in every episode, and pushes. The assets keep their tuned values.
        private static void AddTrainingRobustness(GameObject root, EpisodeConfig episode)
        {
            root.GetComponent<LocomotionAgent>().Configure(episode, LoadOrCreate<SensorNoise>());
            GetOrAdd<DomainRandomizer>(root).Configure(LoadOrCreate<DomainRandomization>());
            GetOrAdd<RandomPusher>(root).Configure(LoadOrCreate<PushSettings>());
        }

        private static T GetOrAdd<T>(GameObject root) where T : Component
        {
            return root.TryGetComponent(out T component) ? component : root.AddComponent<T>();
        }

        private static EpisodeConfig UpdateEpisodeConfig()
        {
            // Unitree's H1 weights (unitree_rl_gym). The agent multiplies the total by the
            // 0.02 s decision period, as Unitree does.
            RewardTerm[] terms =
            {
                LoadOrCreate<LinearVelocityTrackingTerm>(term => term.Configure(1f)),
                LoadOrCreate<YawRateTrackingTerm>(term => term.Configure(0.5f)),
                LoadOrCreate<VerticalVelocityTerm>(term => term.Configure(-2f)),
                LoadOrCreate<RollPitchRateTerm>(term => term.Configure(-0.05f)),
                LoadOrCreate<TiltTerm>(term => term.Configure(-1f)),
                LoadOrCreate<BaseHeightTerm>(term => term.Configure(-10f)),
                LoadOrCreate<JointAccelerationTerm>(term => term.Configure(-2.5e-7f)),
                LoadOrCreate<LegContactTerm>(term => term.Configure(-1f)),

                // Unitree's -0.01 applies to the raw network output; our actions are that
                // output divided by 3, so the weight is 9 times larger.
                LoadOrCreate<ActionRateTerm>(term => term.Configure(-0.09f)),
                LoadOrCreate<JointLimitTerm>(term => term.Configure(-5f)),
                LoadOrCreate<AliveTerm>(term => term.Configure(0.15f)),
                LoadOrCreate<HipPositionTerm>(term => term.Configure(-1f)),
                LoadOrCreate<FootSlipTerm>(term => term.Configure(-0.2f)),
                LoadOrCreate<SwingHeightTerm>(term => term.Configure(-20f)),
                LoadOrCreate<GaitContactTerm>(term => term.Configure(0.18f))
            };

            TerminationCondition[] conditions =
            {
                LoadOrCreate<PelvisContactCondition>(),
                LoadOrCreate<LeanLimitCondition>()
            };

            var config = AssetDatabase.LoadAssetAtPath<EpisodeConfig>(EpisodeConfigPath);
            bool isNew = config == null;
            if (isNew)
            {
                config = ScriptableObject.CreateInstance<EpisodeConfig>();
            }

            config.Configure(terms, conditions, positiveRewardOnly: true);
            if (isNew)
            {
                AssetDatabase.CreateAsset(config, EpisodeConfigPath);
                Debug.Log($"Created {EpisodeConfigPath}.");
            }
            else
            {
                EditorUtility.SetDirty(config);
                Debug.Log($"Updated the reward terms and conditions of {EpisodeConfigPath}.");
            }

            AssetDatabase.SaveAssets();
            return config;
        }

        // Other values use the defaults declared in each class.
        private static T LoadOrCreate<T>(Action<T> setDefaults = null) where T : ScriptableObject
        {
            string path = $"{Folder}/{typeof(T).Name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            setDefaults?.Invoke(asset);
            AssetDatabase.CreateAsset(asset, path);
            Debug.Log($"Created {path}.");
            return asset;
        }
    }
}
