using System.IO;
using BipedRL.Editor.RobotBuilding;
using BipedRL.Training;
using Unity.MLAgents;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BipedRL.Editor.Training
{
    /// <summary>
    /// Editor menu that creates the locomotion training scene: ground, light, camera and an
    /// <see cref="AgentGridSpawner"/> with the locomotion agent prefab. An existing scene is
    /// never overwritten.
    /// </summary>
    public static class TrainingSceneMenu
    {
        private const string ScenesFolder = "Assets/BipedRL/Scenes/Training";
        private const string LocomotionScenePath = ScenesFolder + "/LocomotionTraining.unity";
        private const string GroundMaterialPath = H1AssetPaths.ConfigsFolder + "/Ground.physicMaterial";

        [MenuItem("BipedRL/Training/Create Locomotion Training Scene")]
        private static void CreateLocomotionTrainingScene()
        {
            if (File.Exists(H1AssetPaths.ToFullPath(LocomotionScenePath)))
            {
                Debug.Log($"{LocomotionScenePath} already exists; nothing was changed.");
                return;
            }

            var agentPrefab = AssetDatabase.LoadAssetAtPath<Agent>(H1AssetPaths.LocomotionAgentPrefab);
            if (agentPrefab == null)
            {
                Debug.LogError($"Could not find an agent prefab at {H1AssetPaths.LocomotionAgentPrefab}. Create it first.");
                return;
            }

            // The new scene replaces the open one, so unsaved changes must be dealt with first.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // A 20 m x 20 m ground holds the default 4 x 4 grid of robots 4 m apart.
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.GetComponent<Collider>().sharedMaterial = LoadOrCreateGroundMaterial();
            ground.transform.localScale = new Vector3(2f, 1f, 2f);

            new GameObject("AgentSpawner").AddComponent<AgentGridSpawner>().Configure(agentPrefab);

            // Looks down at the whole grid from behind.
            Camera.main.transform.SetPositionAndRotation(new Vector3(0f, 12f, -14f), Quaternion.Euler(40f, 0f, 0f));

            RobotSettingsAssets.EnsureFolder(ScenesFolder);
            EditorSceneManager.SaveScene(scene, LocomotionScenePath);
            Debug.Log($"Created {LocomotionScenePath}.");
        }

        // Unitree's ground has friction 1. The robot's friction multiplies it, so the friction
        // drawn for each episode is the friction of the contact.
        private static PhysicsMaterial LoadOrCreateGroundMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(GroundMaterialPath);
            if (material != null)
            {
                return material;
            }

            material = new PhysicsMaterial("Ground") { staticFriction = 1f, dynamicFriction = 1f };
            AssetDatabase.CreateAsset(material, GroundMaterialPath);
            Debug.Log($"Created {GroundMaterialPath}.");
            return material;
        }
    }
}
