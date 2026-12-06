using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NightVoyage.EditorTools
{
    public static class VoyageBuildTools
    {
        private const string ScenePath = "Assets/Scenes/NightVoyage.unity";
        private const string PicoSdkPrefabPath = "Assets/Resources/Pico/Pvr_UnitySDK.prefab";
        private const string PicoControllerPrefabPath = "Assets/Resources/Pico/ControllerManager.prefab";

        [MenuItem("VRHCI/Open Night Voyage Scene")]
        public static void OpenScene()
        {
            if (EditorSceneManagerSafe())
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath);
            }
        }

        [MenuItem("VRHCI/Validate Project")]
        public static void ValidateProject()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                throw new InvalidOperationException("NightVoyage scene is missing: " + ScenePath);
            }
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PicoSdkPrefabPath) == null)
            {
                throw new InvalidOperationException("PICO runtime prefab is missing: " + PicoSdkPrefabPath);
            }
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PicoControllerPrefabPath) == null)
            {
                throw new InvalidOperationException("PICO controller prefab is missing: " + PicoControllerPrefabPath);
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.Refresh();
            Debug.Log("VRHCI_FINAL_VALIDATE_OK");
        }

        [MenuItem("VRHCI/Build Windows Demo")]
        public static void BuildWindowsDemo()
        {
            ValidateProject();
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputDirectory = Path.Combine(projectRoot, "Builds");
            Directory.CreateDirectory(outputDirectory);
            string executablePath = Path.Combine(outputDirectory, "VRHCI_FinalExp.exe");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = executablePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Windows build failed: " + report.summary.result);
            }
            Debug.Log("VRHCI_FINAL_BUILD_OK " + executablePath);
        }

        [MenuItem("VRHCI/Build PICO Android APK")]
        public static void BuildAndroidApk()
        {
            ValidateProject();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                throw new InvalidOperationException(
                    "Android Build Support is not installed for this Unity editor. "
                    + "Install the Android module in Unity Hub before building the PICO APK.");
            }

            PlayerSettings.SetApplicationIdentifier(
                BuildTargetGroup.Android,
                "com.bnu.vrhci.nightvoyage");
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outputDirectory = Path.Combine(projectRoot, "Builds", "Android");
            Directory.CreateDirectory(outputDirectory);
            string apkPath = Path.Combine(outputDirectory, "VRHCI_FinalExp.apk");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Android build failed: " + report.summary.result);
            }
            Debug.Log("VRHCI_ANDROID_BUILD_OK " + apkPath);
        }

        private static bool EditorSceneManagerSafe()
        {
            return File.Exists(Path.Combine(Directory.GetParent(Application.dataPath).FullName, ScenePath));
        }
    }
}
