using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TechnologyEmpire.Editor
{
    public static class AndroidPlayerBuild
    {
        public static void BuildApk()
        {
            AndroidBuildConfig.Apply();
            Directory.CreateDirectory("Build/Android");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = "Build/Android/TechnologyEmpireTycoon.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception("Android APK build failed: " + report.summary.result);
            }

            Debug.Log("Android APK built: " + options.locationPathName);
        }
    }
}
