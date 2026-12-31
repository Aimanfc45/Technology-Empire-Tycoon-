using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace TechnologyEmpire.Editor
{
    public static class BrandSetup
    {
        [MenuItem("Technology Empire/Apply Brand Icons")]
        public static void Apply()
        {
            Texture2D logo = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/UI/Brand/empire_logo_mark.jpg");
            Texture2D foreground = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/UI/Brand/empire_icon_foreground.jpg");
            Texture2D background = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/UI/Brand/empire_icon_background.png");
            if (logo == null || foreground == null || background == null)
            {
                throw new System.Exception("Brand textures are missing.");
            }

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { logo }, IconKind.Application);
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, UnityEditor.Android.AndroidPlatformIconKind.Adaptive);
            for (int i = 0; i < icons.Length; i++)
            {
                icons[i].SetTextures(background, foreground, foreground);
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, UnityEditor.Android.AndroidPlatformIconKind.Adaptive, icons);
            AssetDatabase.SaveAssets();
            Debug.Log("Brand icons applied: adaptive Android icon and application logo.");
        }
    }
}
