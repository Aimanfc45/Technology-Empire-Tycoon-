using System.IO;
using TechnologyEmpire.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TechnologyEmpire.Editor
{
    public static class HeadquartersSetup
    {
        [MenuItem("Technology Empire/Setup 3D Headquarters")]
        public static void Run()
        {
            Directory.CreateDirectory("Assets/Resources");
            const string source = "Assets/Models/Headquarters.fbx";
            const string resource = "Assets/Resources/Headquarters.fbx";
            if (File.Exists(source) && !File.Exists(resource))
            {
                AssetDatabase.CopyAsset(source, resource);
            }

            EnsureRenderer();

            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            if (Object.FindAnyObjectByType<HeadquartersWorld>() == null)
            {
                var world = new GameObject("HeadquartersWorld");
                world.AddComponent<HeadquartersWorld>();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("3D headquarters scene setup complete.");
        }

        private static void EnsureRenderer()
        {
            const string rendererPath = "Assets/Settings/Renderer3D.asset";
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }

            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/UniversalRP.asset");
            var serialized = new SerializedObject(pipeline);
            SerializedProperty list = serialized.FindProperty("m_RendererDataList");
            list.arraySize = 1;
            list.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
        }
    }
}
