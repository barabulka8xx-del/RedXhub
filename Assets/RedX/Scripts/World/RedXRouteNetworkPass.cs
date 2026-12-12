using System.Collections.Generic;
using UnityEngine;

namespace RedX
{
    /// <summary>Builds connected scenic routes: mountain asphalt, coastal road and dirt trail.</summary>
    public sealed class RedXRouteNetworkPass : MonoBehaviour
    {
        private Material mountainAsphalt;
        private Material coastalAsphalt;
        private Material dirt;
        private Material sand;
        private Material water;

        private void Start()
        {
            mountainAsphalt = Make(new Color(0.12f, 0.13f, 0.14f), 0.78f);
            coastalAsphalt = Make(new Color(0.16f, 0.17f, 0.17f), 0.72f);
            dirt = Make(new Color(0.36f, 0.25f, 0.14f), 0.08f);
            sand = Make(new Color(0.72f, 0.62f, 0.43f), 0.12f);
            water = Make(new Color(0.035f, 0.30f, 0.40f), 0.88f);

            BuildRoute("Mountain switchback road", new[]
            {
                new Vector2(-73.66f, -2050f), new Vector2(-520f, -1700f),
                new Vector2(-1060f, -1320f), new Vector2(-1540f, -780f),
                new Vector2(-1710f, -120f), new Vector2(-1450f, 520f),
                new Vector2(-930f, 1050f), new Vector2(-410f, 1470f),
                new Vector2(76.37f, 1900f)
            }, 7.2f, mountainAsphalt, false);

            BuildRoute("Coastal beach road", new[]
            {
                new Vector2(-86.08f, -2750f), new Vector2(850f, -2900f),
                new Vector2(1760f, -2670f), new Vector2(2590f, -2200f),
                new Vector2(3230f, -1420f), new Vector2(3470f, -420f),
                new Vector2(3310f, 650f), new Vector2(2760f, 1550f),
                new Vector2(1840f, 2180f), new Vector2(82.32f, 2650f)
            }, 8.0f, coastalAsphalt, false);

            BuildRoute("Rocky off-road trail", new[]
            {
                new Vector2(-90f, -900f), new Vector2(480f, -650f),
                new Vector2(1040f, -220f), new Vector2(1420f, 360f),
                new Vector2(1260f, 980f), new Vector2(700f, 1420f),
                new Vector2(180f, 1830f), new Vector2(72.87f, 2200f)
            }, 4.8f, dirt, true);

            BuildBeach();
            BuildMountainRockField();
        }

        private void BuildRoute(string routeName, Vector2[] controls, float width, Material material, bool rough)
        {
            List<Vector2> points = SampleSpline(controls, 18);
            var vertices = new Vector3[points.Count * 2];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[(points.Count - 1) * 6];
            for (int i = 0; i < points.Count; i++)
            {
                Vector2 p = points[i];
                Vector2 before = points[Mathf.Max(0, i - 1)];
                Vector2 after = points[Mathf.Min(points.Count - 1, i + 1)];
                Vector3 forward = new Vector3(after.x - before.x, 0f, after.y - before.y).normalized;
                Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                float y = RedXLandscapePass.SampleHeight(p.x, p.y) + 0.32f;
                Vector3 center = new Vector3(p.x, y, p.y);
                vertices[i * 2] = center - right * width * 0.5f;
                vertices[i * 2 + 1] = center + right * width * 0.5f;
                uv[i * 2] = new Vector2(0f, i * 0.22f);
                uv[i * 2 + 1] = new Vector2(1f, i * 0.22f);
            }
            int ti = 0;
            for (int i = 0; i < points.Count - 1; i++)
            {
                int a = i * 2;
                triangles[ti++] = a; triangles[ti++] = a + 2; triangles[ti++] = a + 1;
                triangles[ti++] = a + 1; triangles[ti++] = a + 2; triangles[ti++] = a + 3;
            }
            var mesh = new Mesh { name = routeName + " mesh" };
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var root = new GameObject(routeName);
            root.transform.SetParent(transform, false);
            root.AddComponent<MeshFilter>().sharedMesh = mesh;
            root.AddComponent<MeshRenderer>().sharedMaterial = material;
            root.AddComponent<MeshCollider>().sharedMesh = mesh;

            if (!rough) AddRouteEdges(root.transform, points, width, material);
            else AddTrailRuts(root.transform, points, width);
        }

        private void AddRouteEdges(Transform parent, List<Vector2> points, float width, Material material)
        {
            var edge = Make(new Color(0.78f, 0.72f, 0.57f), 0.35f);
            for (int side = -1; side <= 1; side += 2)
            {
                var verts = new Vector3[points.Count * 2];
                var tris = new int[(points.Count - 1) * 6];
                for (int i = 0; i < points.Count; i++)
                {
                    Vector2 p = points[i];
                    Vector2 a = points[Mathf.Max(0, i - 1)];
                    Vector2 b = points[Mathf.Min(points.Count - 1, i + 1)];
                    Vector3 forward = new Vector3(b.x - a.x, 0f, b.y - a.y).normalized;
                    Vector3 right = Vector3.Cross(Vector3.up, forward).normalized * side;
                    float y = RedXLandscapePass.SampleHeight(p.x, p.y) + 0.37f;
                    Vector3 center = new Vector3(p.x, y, p.y) + right * (width * 0.5f - 0.16f);
                    verts[i * 2] = center;
                    verts[i * 2 + 1] = center + right * 0.12f;
                }
                int t = 0;
                for (int i = 0; i < points.Count - 1; i++)
                {
                    int n = i * 2;
                    if (side > 0)
                    {
                        tris[t++] = n; tris[t++] = n + 2; tris[t++] = n + 1;
                        tris[t++] = n + 1; tris[t++] = n + 2; tris[t++] = n + 3;
                    }
                    else
                    {
                        tris[t++] = n; tris[t++] = n + 1; tris[t++] = n + 2;
                        tris[t++] = n + 1; tris[t++] = n + 3; tris[t++] = n + 2;
                    }
                }
                var mesh = new Mesh { name = "Route edge stripe" };
                mesh.vertices = verts; mesh.triangles = tris; mesh.RecalculateNormals();
                var line = new GameObject("Route edge stripe");
                line.transform.SetParent(parent, false);
                line.AddComponent<MeshFilter>().sharedMesh = mesh;
                line.AddComponent<MeshRenderer>().sharedMaterial = edge;
            }
        }

        private void AddTrailRuts(Transform parent, List<Vector2> points, float width)
        {
            // Two shallow darker wheel tracks make the trail read as a used dirt route.
            var rut = Make(new Color(0.22f, 0.15f, 0.09f), 0.04f);
            for (int side = -1; side <= 1; side += 2)
            {
                var verts = new Vector3[points.Count * 2];
                var tris = new int[(points.Count - 1) * 6];
                for (int i = 0; i < points.Count; i++)
                {
                    Vector2 p = points[i];
                    Vector2 a = points[Mathf.Max(0, i - 1)];
                    Vector2 b = points[Mathf.Min(points.Count - 1, i + 1)];
                    Vector3 forward = new Vector3(b.x - a.x, 0f, b.y - a.y).normalized;
                    Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
                    Vector3 center = new Vector3(p.x, RedXLandscapePass.SampleHeight(p.x, p.y) + 0.39f, p.y)
                        + right * side * width * 0.22f;
                    verts[i * 2] = center - right * 0.11f;
                    verts[i * 2 + 1] = center + right * 0.11f;
                }
                int t = 0;
                for (int i = 0; i < points.Count - 1; i++)
                {
                    int n = i * 2;
                    tris[t++] = n; tris[t++] = n + 2; tris[t++] = n + 1;
                    tris[t++] = n + 1; tris[t++] = n + 2; tris[t++] = n + 3;
                }
                var mesh = new Mesh { name = "Dirt trail wheel ruts" };
                mesh.vertices = verts; mesh.triangles = tris; mesh.RecalculateNormals();
                var track = new GameObject("Dirt trail wheel rut");
                track.transform.SetParent(parent, false);
                track.AddComponent<MeshFilter>().sharedMesh = mesh;
                track.AddComponent<MeshRenderer>().sharedMaterial = rut;
            }
        }

        private void BuildBeach()
        {
            const float startZ = -1900f;
            const float endZ = 1900f;
            const float innerX = 3370f;
            const float outerX = 4450f;
            const int steps = 64;
            var vertices = new Vector3[(steps + 1) * 2];
            var triangles = new int[steps * 6];
            for (int i = 0; i <= steps; i++)
            {
                float z = Mathf.Lerp(startZ, endZ, (float)i / steps);
                float y0 = RedXLandscapePass.SampleHeight(innerX, z) + 0.12f;
                float y1 = RedXLandscapePass.SampleHeight(outerX, z) + 0.12f;
                vertices[i * 2] = new Vector3(innerX, y0, z);
                vertices[i * 2 + 1] = new Vector3(outerX, y1, z);
            }
            int t = 0;
            for (int i = 0; i < steps; i++)
            {
                int a = i * 2;
                triangles[t++] = a; triangles[t++] = a + 2; triangles[t++] = a + 1;
                triangles[t++] = a + 1; triangles[t++] = a + 2; triangles[t++] = a + 3;
            }
            var beachMesh = new Mesh { name = "Coastal sand shoreline" };
            beachMesh.vertices = vertices; beachMesh.triangles = triangles;
            beachMesh.RecalculateNormals();
            var beach = new GameObject("Wide sandy beach");
            beach.transform.SetParent(transform, false);
            beach.AddComponent<MeshFilter>().sharedMesh = beachMesh;
            beach.AddComponent<MeshRenderer>().sharedMaterial = sand;

            var ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ocean.name = "Coastal ocean";
            ocean.transform.SetParent(transform, false);
            ocean.transform.position = new Vector3(6800f, 0.0f, 0f);
            ocean.transform.localScale = new Vector3(480f, 1f, 500f);
            ocean.GetComponent<Renderer>().sharedMaterial = water;
            Object.Destroy(ocean.GetComponent<Collider>());
        }

        private void BuildMountainRockField()
        {
            Material rockMaterial = Make(new Color(0.25f, 0.27f, 0.27f), 0.16f);
            GameObject source = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Mesh sourceMesh = source.GetComponent<MeshFilter>().sharedMesh;
            Object.Destroy(source);
            var combines = new List<CombineInstance>();
            for (int i = 0; i < 34; i++)
            {
                float z = -1750f + i * 104f;
                float x = -2250f + Mathf.Sin(i * 1.73f) * 620f;
                float y = RedXLandscapePass.SampleHeight(x, z);
                Vector3 position = new Vector3(x, y + 2.0f, z);
                Vector3 scale = new Vector3(12f + (i % 4) * 5f, 8f + (i % 5) * 4f, 10f + (i % 3) * 6f);
                var combine = new CombineInstance
                {
                    mesh = sourceMesh,
                    transform = transform.worldToLocalMatrix *
                        Matrix4x4.TRS(position, Quaternion.Euler(i * 13f, i * 29f, i * 7f), scale)
                };
                combines.Add(combine);
            }
            var mesh = new Mesh { name = "Combined mountain rock formations" };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.CombineMeshes(combines.ToArray(), true, true);
            mesh.RecalculateBounds();
            var rocks = new GameObject("Mountain rock formations");
            rocks.transform.SetParent(transform, false);
            rocks.AddComponent<MeshFilter>().sharedMesh = mesh;
            rocks.AddComponent<MeshRenderer>().sharedMaterial = rockMaterial;
        }

        private static List<Vector2> SampleSpline(Vector2[] control, int resolution)
        {
            var result = new List<Vector2>();
            for (int i = 0; i < control.Length - 1; i++)
            {
                Vector2 p0 = control[Mathf.Max(0, i - 1)];
                Vector2 p1 = control[i];
                Vector2 p2 = control[i + 1];
                Vector2 p3 = control[Mathf.Min(control.Length - 1, i + 2)];
                for (int j = 0; j < resolution; j++)
                {
                    float t = (float)j / resolution;
                    float t2 = t * t;
                    float t3 = t2 * t;
                    result.Add(0.5f * ((2f * p1) + (-p0 + p2) * t +
                        (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                        (-p0 + 3f * p1 - 3f * p2 + p3) * t3));
                }
            }
            result.Add(control[control.Length - 1]);
            return result;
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
    }
}