#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LegacyRP.EditorTools {
    public static class LegacyAndroidBuild {
        private const string ProductionScene = "Assets/Scenes/LEGACY_Main.unity";
        private const string OutputPath = "Build/Android/LEGACY_RP_MOBILE.apk";

        public static void BuildAndroid() {
            if (!File.Exists(ProductionScene)) {
                throw new BuildFailedException(
                    "Production scene is missing: " + ProductionScene +
                    ". The temporary greybox prototype is intentionally not shipped as the final game.");
            }

            EditorBuildSettings.scenes = new[] {
                new EditorBuildSettingsScene(ProductionScene, true)
            };

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            PlayerSettings.productName = "LEGACY RP MOBILE";
            PlayerSettings.companyName = "LEGACY RP";
            PlayerSettings.applicationIdentifier = "com.legacy.rp.mobile";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            var options = new BuildPlayerOptions {
                scenes = new[] { ProductionScene },
                locationPathName = OutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded) {
                throw new BuildFailedException("Android build failed: " + report.summary.result);
            }

            Debug.Log("LEGACY RP MOBILE APK created at: " + Path.GetFullPath(OutputPath));
        }
    }
}
#endif
