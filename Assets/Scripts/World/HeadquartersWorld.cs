using TechnologyEmpire.Core;
using UnityEngine;

namespace TechnologyEmpire.World
{
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public sealed partial class HeadquartersWorld : MonoBehaviour
    {
        public static HeadquartersWorld Instance { get; private set; }
        public OrbitCameraController CameraController { get; private set; }

        private TextMesh sign;
        private Transform workerRoot;

        private void Awake()
        {
            Instance = this;
            GraphicsPresets.ApplySaved();
            BuildWorld();
        }

        private void Update()
        {
            if (sign == null)
            {
                return;
            }

            if (GameSession.Instance != null && GameSession.Instance.HasActiveCompany)
            {
                GameState state = GameSession.Instance.Current;
                sign.text = state.CompanyName + "\n" + state.BrandName + "  ·  " + state.DateLabel;
            }
            else
            {
                sign.text = "Technology Empire\nHeadquarters";
            }
        }

        private void BuildWorld()
        {
            GameObject model = Resources.Load<GameObject>("Headquarters");
            if (model != null)
            {
                Instantiate(model, Vector3.zero, Quaternion.identity, transform);
            }

            Light sun = FindSun();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.82f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.45f, 0.55f, 0.7f);
            RenderSettings.ambientEquatorColor = new Color(0.35f, 0.32f, 0.28f);
            RenderSettings.ambientGroundColor = new Color(0.12f, 0.14f, 0.12f);

            var signObject = new GameObject("CompanySign");
            signObject.transform.SetParent(transform, false);
            signObject.transform.position = new Vector3(0f, 4.55f, -4.9f);
            signObject.transform.rotation = Quaternion.identity;
            sign = signObject.AddComponent<TextMesh>();
            sign.anchor = TextAnchor.MiddleCenter;
            sign.alignment = TextAlignment.Center;
            sign.characterSize = 0.12f;
            sign.fontSize = 48;
            sign.color = new Color(0.12f, 0.1f, 0.05f);

            SetupWorkers();
            SetupCamera();
        }

        private void SetupWorkers()
        {
            workerRoot = new GameObject("Workers").transform;
            workerRoot.SetParent(transform, false);
            CreateWalker("ClerkA", new Vector3(-4f, 0f, -8f), new Vector3(-1f, 0f, -10f));
            CreateWalker("ClerkB", new Vector3(2f, 0f, -9f), new Vector3(5f, 0f, -7f));
        }

        private void CreateWalker(string name, Vector3 a, Vector3 b)
        {
            var worker = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            worker.name = name;
            worker.transform.SetParent(workerRoot, false);
            worker.transform.position = a;
            worker.transform.localScale = new Vector3(0.45f, 0.7f, 0.45f);
            var renderer = worker.GetComponent<Renderer>();
            renderer.material.color = new Color(0.12f, 0.18f, 0.32f);
            var walker = worker.AddComponent<WorkerWalker>();
            walker.PointA = a;
            walker.PointB = b;
        }

        private void SetupCamera()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            camera.orthographic = false;
            camera.fieldOfView = 42f;
            camera.nearClipPlane = 0.2f;
            camera.farClipPlane = 220f;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.backgroundColor = new Color(0.45f, 0.62f, 0.82f);
            CameraController = camera.GetComponent<OrbitCameraController>();
            if (CameraController == null)
            {
                CameraController = camera.gameObject.AddComponent<OrbitCameraController>();
            }

            CameraController.ResetView();
        }

        private static Light FindSun()
        {
            Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i].type == LightType.Directional)
                {
                    return lights[i];
                }
            }

            var lightObject = new GameObject("Sun");
            return lightObject.AddComponent<Light>();
        }
    }
}
