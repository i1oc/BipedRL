using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BipedRL.Editor.Build
{
    /// <summary>
    /// Editor menu that makes the Windows build of the game. The scene is listed here, so the
    /// build does not depend on the build profile that is active, such as the training one.
    /// </summary>
    public static class GameBuildMenu
    {
        private const string GameScene = "Assets/BipedRL/Scenes/Game.unity";
        private const string ExecutablePath = "Builds/Game/BipedRL.exe";

        [MenuItem("BipedRL/Build/Build Windows Game")]
        private static void BuildWindowsGame()
        {
            var options = new BuildPlayerOptions
            {
                scenes = new[] { GameScene },
                locationPathName = ExecutablePath,
                targetGroup = BuildTargetGroup.Standalone,
                target = BuildTarget.StandaloneWindows64,
                subtarget = (int)StandaloneBuildSubtarget.Player
            };

            BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"The build failed with {summary.totalErrors} errors. See the messages above.");
                return;
            }

            Debug.Log($"Built {Path.GetFullPath(ExecutablePath)}.");
            EditorUtility.RevealInFinder(ExecutablePath);
        }
    }
}
