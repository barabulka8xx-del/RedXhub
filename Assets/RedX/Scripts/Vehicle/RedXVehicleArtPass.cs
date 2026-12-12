using UnityEngine;

namespace RedX
{
    /// <summary>Procedural GT body detailing, kept separate from the vehicle physics.</summary>
    public sealed class RedXVehicleArtPass : MonoBehaviour
    {
        private void Start()
        {
            Transform car = GameObject.Find("RedX GT - player car")?.transform;
            if (car == null) return;
            SetLayerRecursively(car.gameObject, 2);

            Transform oldCabin = car.Find("Panoramic dark cabin");
            if (oldCabin != null) oldCabin.gameObject.SetActive(false);

            Material paint = Make(new Color(0.48f, 0.012f, 0.018f), 0.86f, 0f);
            SetMetallic(paint, 0.62f);
            Material dark = Make(new Color(0.012f, 0.018f, 0.023f), 0.18f, 0f);
            Material carbon = Make(new Color(0.045f, 0.052f, 0.058f), 0.42f, 0f);
            Material alloy = Make(new Color(0.55f, 0.59f, 0.62f), 0.84f, 0f);
            SetMetallic(alloy, 0.88f);
            Material glass = Make(new Color(0.018f, 0.055f, 0.072f), 0.88f, 0f);
            SetMetallic(glass, 0.24f);
            Material redLamp = Make(new Color(0.65f, 0.012f, 0.018f), 0.12f, 1.1f);

            // Apply metallic clear-coat-like paint to the large shell and matching body panels.
            SetMaterial(car, "Sculpted GT body", paint);
            SetMaterial(car, "Long front hood", paint);
            SetMaterial(car, "Rear deck", paint);
            SetMaterialRecursive(car, "Side mirror", paint);
            // Use the same machined alloy finish on wheel faces and spokes, not on the tyres.
            SetMaterialRecursive(car, "Machined alloy rim", alloy);
            SetMaterialRecursive(car, "Alloy rim spoke", alloy);

            CreateCabinShell(car, paint);
            Part(car, "Roof panoramic glazing", new Vector3(0f, 1.002f, -0.15f), new Vector3(1.05f, 0.025f, 0.92f), glass);
            Part(car, "Front windscreen inner", new Vector3(0f, 0.765f, 0.77f), new Vector3(1.28f, 0.39f, 0.025f), glass).transform.localRotation = Quaternion.Euler(-20f, 0f, 0f);
            Part(car, "Rear windscreen inner", new Vector3(0f, 0.765f, -1.22f), new Vector3(1.25f, 0.36f, 0.025f), glass).transform.localRotation = Quaternion.Euler(20f, 0f, 0f);

            // Real side glazing breaks up the solid cabin and gives the car a readable greenhouse.
            for (int side = -1; side <= 1; side += 2)
            {
                Part(car, "Tinted front side window", new Vector3(side * 0.655f, 0.695f, 0.27f),
                    new Vector3(0.026f, 0.255f, 0.82f), glass);
                Part(car, "Tinted rear side window", new Vector3(side * 0.655f, 0.695f, -0.69f),
                    new Vector3(0.026f, 0.255f, 0.47f), glass);
                Part(car, "Black B pillar", new Vector3(side * 0.672f, 0.705f, -0.31f),
                    new Vector3(0.045f, 0.31f, 0.065f), dark);
                Part(car, "Front window frame", new Vector3(side * 0.642f, 0.70f, 0.73f),
                    new Vector3(0.035f, 0.34f, 0.055f), carbon);
                Part(car, "Rear window frame", new Vector3(side * 0.642f, 0.70f, -0.99f),
                    new Vector3(0.035f, 0.32f, 0.055f), carbon);
                Part(car, "Lower window trim", new Vector3(side * 0.66f, 0.555f, -0.12f),
                    new Vector3(0.035f, 0.025f, 1.75f), alloy);
                Part(car, "Door shut line", new Vector3(side * 0.963f, 0.10f, -0.25f),
                    new Vector3(0.012f, 0.24f, 0.018f), dark);
                Part(car, "Side sill metallic accent", new Vector3(side * 0.963f, -0.105f, 0.05f),
                    new Vector3(0.025f, 0.035f, 1.9f), alloy);
                Part(car, "Mirror reflective face", new Vector3(side * 0.966f, 0.64f, 0.67f),
                    new Vector3(0.018f, 0.09f, 0.16f), alloy);
                Part(car, "Side air outlet", new Vector3(side * 0.965f, 0.08f, -0.93f),
                    new Vector3(0.025f, 0.20f, 0.44f), dark);
                Part(car, "Rear exhaust tip", new Vector3(side * 0.62f, -0.12f, -2.30f),
                    new Vector3(0.22f, 0.12f, 0.10f), alloy);
                Part(car, "Diffuser vertical fin", new Vector3(side * 0.48f, -0.18f, -2.12f),
                    new Vector3(0.045f, 0.18f, 0.42f), carbon);
                Part(car, "Front brake cooling duct", new Vector3(side * 0.69f, 0.035f, 2.285f),
                    new Vector3(0.34f, 0.22f, 0.04f), carbon);
                Part(car, "Hood character line", new Vector3(side * 0.57f, 0.405f, 1.28f),
                    new Vector3(0.025f, 0.018f, 1.28f), paint);
            }

            Part(car, "Wide front grille", new Vector3(0f, 0.045f, 2.292f), new Vector3(0.92f, 0.19f, 0.035f), dark);
            Part(car, "Rear light connecting strip", new Vector3(0f, 0.28f, -2.302f), new Vector3(0.82f, 0.045f, 0.025f), redLamp);
            Part(car, "Rear number plate recess", new Vector3(0f, 0.02f, -2.296f), new Vector3(0.62f, 0.15f, 0.025f), dark);
            Part(car, "Front splitter upper lip", new Vector3(0f, -0.17f, 2.28f), new Vector3(2.02f, 0.045f, 0.30f), carbon);
            Part(car, "Rear diffuser centre", new Vector3(0f, -0.18f, -2.16f), new Vector3(1.35f, 0.06f, 0.42f), carbon);
            Part(car, "Rear deck lip spoiler", new Vector3(0f, 0.49f, -1.96f), new Vector3(1.72f, 0.065f, 0.18f), carbon);
        }

        private static void SetMaterial(Transform root, string childName, Material material)
        {
            Transform child = root.Find(childName);
            if (child == null) return;
            Renderer renderer = child.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
        }

        private static void SetMaterialRecursive(Transform root, string childName, Material material)
        {
            foreach (Transform child in root)
            {
                if (child.name == childName)
                {
                    Renderer renderer = child.GetComponent<Renderer>();
                    if (renderer != null) renderer.sharedMaterial = material;
                }
                SetMaterialRecursive(child, childName, material);
            }
        }

        private static void SetMetallic(Material material, float value)
        {
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", value);
        }

        private static void SetLayerRecursively(GameObject root, int layer)
        {
            root.layer = layer;
            foreach (Transform child in root.transform)
                SetLayerRecursively(child.gameObject, layer);
        }

        private static Material Make(Color color, float smoothness, float emission)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            if (emission > 0f)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * emission);
            }
            return material;
        }

        private static void CreateCabinShell(Transform parent, Material material)
        {
            float[] z = { -1.28f, -0.92f, 0.52f, 0.98f };
            float[] w = { 0.61f, 0.70f, 0.69f, 0.57f };
            float[] bottom = { 0.39f, 0.40f, 0.40f, 0.39f };
            float[] top = { 0.69f, 0.98f, 0.99f, 0.72f };
            var vertices = new Vector3[16];
            for (int i = 0; i < z.Length; i++)
            {
                int n = i * 4;
                vertices[n] = new Vector3(-w[i], bottom[i], z[i]);
                vertices[n + 1] = new Vector3(w[i], bottom[i], z[i]);
                vertices[n + 2] = new Vector3(-w[i] * 0.82f, top[i], z[i]);
                vertices[n + 3] = new Vector3(w[i] * 0.82f, top[i], z[i]);
            }
            var triangles = new System.Collections.Generic.List<int>();
            for (int i = 0; i < z.Length - 1; i++)
            {
                int a = i * 4, b = (i + 1) * 4;
                AddQuad(triangles, a, b, a + 2, b + 2);
                AddQuad(triangles, a + 1, a + 3, b + 1, b + 3);
                AddQuad(triangles, a + 2, b + 2, a + 3, b + 3);
            }
            AddQuad(triangles, 0, 2, 1, 3);
            AddQuad(triangles, 12, 13, 14, 15);
            var mesh = new Mesh { name = "Tapered GT cabin shell" };
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var shell = new GameObject("Sculpted cabin shell");
            shell.transform.SetParent(parent, false);
            shell.AddComponent<MeshFilter>().sharedMesh = mesh;
            shell.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void AddQuad(System.Collections.Generic.List<int> triangles, int a, int b, int c, int d)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(c); triangles.Add(b); triangles.Add(d);
        }

        private static GameObject Part(Transform parent, string name, Vector3 pos, Vector3 scale, Material material)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = pos;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            Object.Destroy(part.GetComponent<Collider>());
            return part;
        }
    }
}