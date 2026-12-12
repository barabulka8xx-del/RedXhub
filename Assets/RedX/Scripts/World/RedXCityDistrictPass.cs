using System.Collections.Generic;
using UnityEngine;

namespace RedX
{
    /// <summary>
    /// Adds a compact, art-directed coastal-style urban district around the highway.
    /// Geometry is shared and deliberately low-cost for mobile rendering.
    /// </summary>
    public sealed class RedXCityDistrictPass : MonoBehaviour
    {
        private Material concrete;
        private Material glass;
        private Material warmGlass;
        private Material trim;
        private Material sidewalk;
        private Material lamp;

        private void Start()
        {
            concrete = Make(new Color(0.34f, 0.37f, 0.39f), 0.22f);
            glass = Make(new Color(0.025f, 0.075f, 0.105f), 0.82f);
            warmGlass = MakeEmission(new Color(1f, 0.62f, 0.28f));
            trim = Make(new Color(0.68f, 0.63f, 0.52f), 0.34f);
            sidewalk = Make(new Color(0.34f, 0.35f, 0.33f), 0.12f);
            lamp = MakeEmission(new Color(1f, 0.76f, 0.43f));

            BuildSidewalks();
            BuildDistrict();
            BuildStreetFurniture();
        }

        private void BuildSidewalks()
        {
            for (int side = -1; side <= 1; side += 2)
            {
                const float inner = 8.0f;
                const float outer = 11.4f;
                const float start = -1050f;
                const float end = 1450f;
                const float step = 12f;
                int count = Mathf.RoundToInt((end - start) / step) + 1;
                var vertices = new Vector3[count * 2];
                var triangles = new int[(count - 1) * 6];
                for (int i = 0; i < count; i++)
                {
                    float z = start + i * step;
                    Vector3 center = new Vector3(RedXRoadPath.CenterX(z), 0.16f, z);
                    Vector3 right = RedXRoadPath.Right(z) * side;
                    vertices[i * 2] = center + right * inner;
                    vertices[i * 2 + 1] = center + right * outer;
                }
                int t = 0;
                for (int i = 0; i < count - 1; i++)
                {
                    int a = i * 2;
                    if (side > 0)
                    {
                        triangles[t++] = a; triangles[t++] = a + 2; triangles[t++] = a + 1;
                        triangles[t++] = a + 1; triangles[t++] = a + 2; triangles[t++] = a + 3;
                    }
                    else
                    {
                        triangles[t++] = a; triangles[t++] = a + 1; triangles[t++] = a + 2;
                        triangles[t++] = a + 1; triangles[t++] = a + 3; triangles[t++] = a + 2;
                    }
                }
                var mesh = new Mesh { name = "Urban sidewalk ribbon" };
                mesh.vertices = vertices;
                mesh.triangles = triangles;
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                var path = new GameObject("Continuous urban sidewalk");
                path.transform.SetParent(transform, false);
                path.AddComponent<MeshFilter>().sharedMesh = mesh;
                path.AddComponent<MeshRenderer>().sharedMaterial = sidewalk;
            }
        }

        private void BuildDistrict()
        {
            // The first neighbourhood is intentionally concentrated near the starting drive.
            for (int i = 0; i < 10; i++)
            {
                float z = 235f + i * 78f;
                for (int side = -1; side <= 1; side += 2)
                {
                    float width = 15f + ((i * 7 + (side > 0 ? 2 : 0)) % 4) * 2.1f;
                    float depth = 13f + (i % 3) * 2.4f;
                    float height = 13f + ((i * 5 + (side > 0 ? 1 : 0)) % 6) * 4.2f;
                    float lateral = 31f + (i % 2) * 8.5f;
                    BuildBuilding(z, side, lateral, width, depth, height, i);

                    if (i % 3 == 1)
                        BuildBuilding(z + 27f, side, lateral + 10f, 12f, 13f, 8f + (i % 2) * 3f, i + 3);
                }
            }
        }

        private void BuildBuilding(float z, int side, float lateral, float width, float depth, float height, int seed)
        {
            Vector3 roadPoint = RedXRoadPath.Offset(z, side, lateral);
            Quaternion rotation = Quaternion.LookRotation(RedXRoadPath.Forward(z), Vector3.up);
            var root = new GameObject("Urban building block");
            root.transform.SetParent(transform, false);
            root.transform.SetPositionAndRotation(roadPoint + Vector3.up * (height * 0.5f), rotation);

            GameObject shell = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shell.name = "Architectural concrete shell";
            shell.transform.SetParent(root.transform, false);
            shell.transform.localScale = new Vector3(width, height, depth);
            shell.GetComponent<Renderer>().sharedMaterial = concrete;
            Object.Destroy(shell.GetComponent<Collider>());

            AddFacadeWindows(root.transform, width, depth, height, side, seed);

            // Roof cap and slim floor bands break up the large flat silhouette.
            AddBox(root.transform, "Roof parapet", new Vector3(0f, height * 0.5f + 0.22f, 0f),
                new Vector3(width + 0.45f, 0.42f, depth + 0.45f), trim);
            int floors = Mathf.Max(2, Mathf.FloorToInt(height / 3.25f));
            for (int floor = 1; floor < floors; floor++)
            {
                float y = -height * 0.5f + floor * (height / floors);
                AddBox(root.transform, "Facade floor reveal", new Vector3(-side * (width * 0.5f + 0.025f), y, 0f),
                    new Vector3(0.055f, 0.075f, depth * 0.98f), trim);
            }
        }

        private void AddFacadeWindows(Transform root, float width, float depth, float height, int side, int seed)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var warmVertices = new List<Vector3>();
            var warmTriangles = new List<int>();
            int columns = Mathf.Clamp(Mathf.FloorToInt(depth / 2.8f), 3, 6);
            int floors = Mathf.Clamp(Mathf.FloorToInt(height / 3.1f), 2, 9);
            float faceX = -side * (width * 0.5f + 0.035f);
            float cellZ = depth / columns;
            float cellY = height / floors;
            for (int row = 0; row < floors; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    float z = -depth * 0.5f + (col + 0.5f) * cellZ;
                    float y = -height * 0.5f + (row + 0.5f) * cellY;
                    float windowW = cellZ * 0.60f;
                    float windowH = cellY * 0.57f;
                    // A few warm office windows keep the district from looking repetitive.
                    bool isWarm = ((row * 7 + col * 3 + seed) % 11) == 0;
                    if (isWarm)
                        AddQuad(warmVertices, warmTriangles, faceX - side * 0.008f,
                            z - windowW * 0.5f, y - windowH * 0.5f,
                            z + windowW * 0.5f, y + windowH * 0.5f);
                    else
                        AddQuad(vertices, triangles, faceX,
                            z - windowW * 0.5f, y - windowH * 0.5f,
                            z + windowW * 0.5f, y + windowH * 0.5f);
                }
            }

            CreateWindowMesh(root, "Cool glass facade", vertices, triangles, glass);
            CreateWindowMesh(root, "Warm office window facade", warmVertices, warmTriangles, warmGlass);
        }

        private static void CreateWindowMesh(Transform root, string name, List<Vector3> vertices,
            List<int> triangles, Material material)
        {
            if (vertices.Count == 0) return;
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var facade = new GameObject(name);
            facade.transform.SetParent(root, false);
            facade.AddComponent<MeshFilter>().sharedMesh = mesh;
            facade.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void AddQuad(List<Vector3> vertices, List<int> triangles, float x,
            float z0, float y0, float z1, float y1)
        {
            int first = vertices.Count;
            vertices.Add(new Vector3(x, y0, z0));
            vertices.Add(new Vector3(x, y0, z1));
            vertices.Add(new Vector3(x, y1, z0));
            vertices.Add(new Vector3(x, y1, z1));
            if (x > 0f)
            {
                triangles.Add(first); triangles.Add(first + 1); triangles.Add(first + 2);
                triangles.Add(first + 1); triangles.Add(first + 3); triangles.Add(first + 2);
            }
            else
            {
                triangles.Add(first); triangles.Add(first + 2); triangles.Add(first + 1);
                triangles.Add(first + 1); triangles.Add(first + 2); triangles.Add(first + 3);
            }
        }

        private void BuildStreetFurniture()
        {
            for (int z = 250; z <= 1050; z += 100)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 basePoint = RedXRoadPath.Offset(z, side, 10.7f, 0.15f);
                    Quaternion facing = Quaternion.LookRotation(RedXRoadPath.Forward(z), Vector3.up);
                    var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    pole.name = "Modern street light pole";
                    pole.transform.SetPositionAndRotation(basePoint + Vector3.up * 4.2f, facing);
                    pole.transform.localScale = new Vector3(0.09f, 4.2f, 0.09f);
                    pole.GetComponent<Renderer>().sharedMaterial = trim;
                    Object.Destroy(pole.GetComponent<Collider>());

                    AddWorldBox("Street light outreach arm", basePoint + Vector3.up * 8.25f +
                        facing * new Vector3(-side * 0.65f, 0f, 0f), new Vector3(1.35f, 0.09f, 0.10f), trim);
                    AddWorldBox("Warm street lamp", basePoint + Vector3.up * 8.05f +
                        facing * new Vector3(-side * 1.25f, 0f, 0f), new Vector3(0.42f, 0.12f, 0.34f), lamp);
                }
            }
        }

        private void AddWorldBox(string name, Vector3 position, Vector3 scale, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(transform, true);
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = material;
            Object.Destroy(box.GetComponent<Collider>());
        }

        private static void AddBox(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = material;
            Object.Destroy(box.GetComponent<Collider>());
        }

        private static Material Make(Color color, float smoothness)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Diffuse");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private static Material MakeEmission(Color color)
        {
            Material material = Make(color, 0.75f);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.1f);
            }
            return material;
        }
    }
}