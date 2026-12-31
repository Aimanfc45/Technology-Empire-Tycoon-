using System.IO;
using TechnologyEmpire.Core;
using TechnologyEmpire.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace TechnologyEmpire.Editor
{
    public static class EmpireProjectSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string PanelSettingsPath = "Assets/UI/EmpirePanelSettings.asset";
        private const string ThemePath = "Assets/UI/EmpireTheme.tss";
        private const string UxmlPath = "Assets/UI/AppShell.uxml";

        [MenuItem("Technology Empire/Setup Project")]
        public static void Run()
        {
            Directory.CreateDirectory("Assets/UI");
            Directory.CreateDirectory("Assets/Scenes");

            AssetDatabase.ImportAsset(ThemePath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(UxmlPath, ImportAssetOptions.ForceUpdate);
            ThemeStyleSheet theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            VisualTreeAsset uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            if (theme == null || uxml == null)
            {
                throw new FileNotFoundException("UI assets are missing. Import AppShell.uxml and EmpireTheme.tss first.");
            }

            PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (panelSettings == null)
            {
                panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(panelSettings, PanelSettingsPath);
            }

            panelSettings.themeStyleSheet = theme;
            panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panelSettings.referenceResolution = new Vector2Int(1920, 1080);
            panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panelSettings.match = 0.5f;
            EditorUtility.SetDirty(panelSettings);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Camera camera = Object.FindAnyObjectByType<Camera>();
            if (camera != null)
            {
                camera.backgroundColor = new Color(0.027f, 0.067f, 0.122f, 1f);
                camera.clearFlags = CameraClearFlags.SolidColor;
            }

            var sessionObject = new GameObject("GameSession");
            sessionObject.AddComponent<GameSession>();

            var uiObject = new GameObject("AppShell");
            PanelRenderer panelRenderer = uiObject.AddComponent<PanelRenderer>();
            uiObject.AddComponent<AppShellController>();

            var serialized = new SerializedObject(panelRenderer);
            serialized.FindProperty("m_PanelSettings").objectReferenceValue = panelSettings;
            serialized.FindProperty("sourceAsset").objectReferenceValue = uxml;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            PlayerSettings.companyName = "Technology Empire";
            PlayerSettings.productName = "Technology Empire Tycoon";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.technologyempire.tycoon");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            AssetDatabase.SaveAssets();
            Debug.Log("Technology Empire project setup complete.");
        }
    }
}
