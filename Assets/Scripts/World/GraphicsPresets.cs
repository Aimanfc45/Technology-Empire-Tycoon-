using UnityEngine;

namespace TechnologyEmpire.World
{
    public static class GraphicsPresets
    {
        public const string PrefKey = "empire.graphics";

        public static void ApplySaved()
        {
            Apply(PlayerPrefs.GetString(PrefKey, "Medium"));
        }

        public static void Apply(string preset)
        {
            if (preset == "Low")
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.shadowDistance = 18f;
                QualitySettings.antiAliasing = 0;
                Application.targetFrameRate = 30;
            }
            else if (preset == "High")
            {
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 45f;
                QualitySettings.antiAliasing = 2;
                Application.targetFrameRate = 60;
            }
            else
            {
                preset = "Medium";
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowDistance = 30f;
                QualitySettings.antiAliasing = 0;
                Application.targetFrameRate = 45;
            }

            PlayerPrefs.SetString(PrefKey, preset);
            PlayerPrefs.Save();
        }

        public static string Current
        {
            get { return PlayerPrefs.GetString(PrefKey, "Medium"); }
        }
    }
}
