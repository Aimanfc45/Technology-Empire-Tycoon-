using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace TechnologyEmpire.Editor
{
    public static class AndroidBuildConfig
    {
        [MenuItem("Technology Empire/Apply Android Build Configuration")]
        public static void Apply()
        {
            PlayerSettings.companyName = "Technology Empire";
            PlayerSettings.productName = "Technology Empire Tycoon";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.technologyempire.tycoon");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            Debug.Log("Android APK configuration applied: landscape, ARM64, API 26, package com.technologyempire.tycoon.");
        }
    }
}
