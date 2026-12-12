using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RedX
{
    /// <summary>
    /// Lightweight runtime presentation pass for the mobile prototype.
    /// Adds restrained vehicle details and a coherent outdoor lighting setup.
    /// It deliberately avoids screen-space effects and real-time ray tracing on mobile.
    /// </summary>
    public sealed class RedXVisualUpgrade : MonoBehaviour
    {
        private static RedXVisualUpgrade instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (instance != null) return;
            var root = new GameObject("RedX Visual Upgrade");
            instance = root.AddComponent<RedXVisualUpgrade>();
            DontDestroyOnLoad(root);
            SceneManager.sceneLoaded += instance.OnSceneLoaded;
            instance.StartCoroutine(instance.ApplyAfterBootstrap());
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StartCoroutine(ApplyAfterBootstrap());
        }

        private IEnumerator ApplyAfterBootstrap()
        {
            // The bootstrap builds the world from Start; wait until its generated objects exist.
            yield return null;
            yield return null;
            ApplyLighting();
            ApplyVehiclePresentation();
        }

        private static void ApplyLighting()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.48f, 0.58f, 0.70f);
            RenderSettings.ambientEquatorColor = new Color(0.34f, 0.39f, 0.34f);
            RenderSettings.ambientGroundColor = new Color(0.16f, 0.17f, 0.15f);
            RenderSettings.ambientIntensity = 1.05f;
            RenderSettings.reflectionIntensity = 0.8f;
            RenderSettings.reflectionBounces = 1;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.63f, 0.70f, 0.75f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 180f;
            RenderSettings.fogEndDistance = 1150f;

            QualitySettings.pixelLightCount = 2;
            QualitySettings.shadowCascades = 2;
            QualitySettings.shadowDistance = 95f;
            QualitySettings.antiAliasing = 2;
            QualitySettings.softParticles = false;
            QualitySettings.realtimeReflectionProbes = false;

            Light[] lights = FindObjectsOfType<Light>();
            foreach (Light light in lights)
            {
                if (light.type != LightType.Directional) continue;
                light.color = new Color(1f, 0.91f, 0.78f);
                light.intensity = 1.15f;
                light.shadows = LightShadows.Soft;
                light.shadowStrength = 0.72f;
                break;
            }
        }

        private static void ApplyVehiclePresentation()
        {
            VehicleController[] vehicles = FindObjectsOfType<VehicleController>();
            foreach (VehicleController vehicle in vehicles)
            {
                Transform root = vehicle.transform;
                if (root.Find("RedX_Visual_Details") != null) continue;

                Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
                Bounds bounds = new Bounds(root.position, Vector3.zero);
                bool hasBounds = false;
                foreach (Renderer renderer in renderers)
                {
                    if (renderer is ParticleSystemRenderer) continue;
                    if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
                    else bounds.Encapsulate(renderer.bounds);
                }
                if (!hasBounds) continue;

                Vector3 localMin = root.InverseTransformPoint(bounds.min);
                Vector3 localMax = root.InverseTransformPoint(bounds.max);
                float width = Mathf.Clamp(Mathf.Abs(localMax.x - localMin.x), 1.45f, 2.8f);
                float length = Mathf.Clamp(Mathf.Abs(localMax.z - localMin.z), 3.0f, 5.8f);
                float y = Mathf.Max(0.28f, localMin.y + 0.42f);
                float frontZ = Mathf.Max(localMin.z, localMax.z);
                float rearZ = Mathf.Min(localMin.z, localMax.z);

                Transform details = new GameObject("RedX_Visual_Details").transform;
                details.SetParent(root, false);

                Material dark = MakeMaterial(new Color(0.025f, 0.035f, 0.043f), 0.72f, 0.18f);
                Material chrome = MakeMaterial(new Color(0.52f, 0.58f, 0.62f), 0.9f, 0.76f);
                Material glass = MakeMaterial(new Color(0.48f, 0.68f, 0.78f), 0.88f, 0.32f);
                Material led = MakeEmissionMaterial(new Color(0.72f, 0.88f, 1f));
                Material red = MakeEmissionMaterial(new Color(1f, 0.035f, 0.018f));

                // Front fascia, lower splitter and rear diffuser.
                Part(details, "Front lower grille", new Vector3(0f, y - 0.16f, frontZ + 0.035f),
                    new Vector3(width * 0.43f, 0.16f, 0.055f), dark);
                Part(details, "Front splitter", new Vector3(0f, y - 0.28f, frontZ + 0.13f),
                    new Vector3(width * 0.92f, 0.045f, 0.30f), dark);
                Part(details, "Rear diffuser", new Vector3(0f, y - 0.25f, rearZ - 0.10f),
                    new Vector3(width * 0.72f, 0.10f, 0.24f), dark);

                // Separate headlamp and tail-lamp lenses give the shell a more finished silhouette.
                for (int side = -1; side <= 1; side += 2)
                {
                    Part(details, "LED headlamp", new Vector3(side * width * 0.34f, y + 0.02f, frontZ + 0.055f),
                        new Vector3(width * 0.20f, 0.105f, 0.055f), led);
                    Part(details, "Rear light bar", new Vector3(side * width * 0.30f, y + 0.02f, rearZ - 0.045f),
                        new Vector3(width * 0.27f, 0.09f, 0.055f), red);
                    Part(details, "Side skirt", new Vector3(side * width * 0.47f, y - 0.22f, (frontZ + rearZ) * 0.5f),
                        new Vector3(0.10f, 0.13f, length * 0.58f), dark);
                    Part(details, "Mirror housing", new Vector3(side * width * 0.53f, y + 0.25f, frontZ - length * 0.28f),
                        new Vector3(0.19f, 0.12f, 0.23f), chrome);
                }

                // Small metallic trim around the lower windscreen line.
                Part(details, "Front glass trim", new Vector3(0f, y + 0.34f, frontZ - length * 0.22f),
                    new Vector3(width * 0.70f, 0.035f, 0.07f), chrome);

                // Make existing body paint react to the environment without expensive real-time reflections.
                foreach (Renderer renderer in renderers)
                {
                    if (renderer == null) continue;
                    Material[] mats = renderer.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        Material mat = mats[i];
                        if (mat == null) continue;
                        string n = mat.name.ToLowerInvariant();
                        if (n.Contains("body") || n.Contains("paint") || n.Contains("car"))
                        {
                            SetMetallic(mat, 0.68f, 0.82f);
                        }
                    }
                }
            }
        }

        private static void Part(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        private static Material MakeMaterial(Color color, float smoothness, float metallic)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Diffuse");
            var material = new Material(shader);
            material.color = color;
            SetMetallic(material, metallic, smoothness);
            return material;
        }

        private static Material MakeEmissionMaterial(Color color)
        {
            Material material = MakeMaterial(color, 0.86f, 0.12f);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.35f);
            }
            return material;
        }

        private static void SetMetallic(Material material, float metallic, float smoothness)
        {
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        }
    }
}
