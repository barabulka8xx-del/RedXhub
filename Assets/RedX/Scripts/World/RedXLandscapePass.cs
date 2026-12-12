using UnityEngine;

namespace RedX
{
    /// <summary>
    /// Replaces the flat green plane with a continuous low-poly rolling terrain mesh.
    /// The road corridor remains level so the driving surface stays predictable.
    /// </summary>
    public sealed class RedXLandscapePass : MonoBehaviour
    {
        private const int Resolution = 81;
        private const float HalfWidth = 450f;
        private const float HalfLength = 500f;

        private void Start()
        {
            GameObject oldGround = GameObject.Find("Continuous grassy landscape");
            if (oldGround != null)
            {
                var renderer = oldGround.GetComponent<Renderer>();
                if (renderer != null) renderer.enabled = false;
                var collider = oldGround.GetComponent<Collider>();
                if (collider != null) collider.enabled = false;
            }

            var terrain = new GameObject("RedX rolling terrain mesh");
            terrain.transform.position = Vector3.zero;
            var filter = terrain.AddComponent<MeshFilter>();
            var rendererNew = terrain.AddComponent<MeshRenderer>();
            rendererNew.sharedMaterial = MakeGrass();
            var mesh = BuildMesh();
            filter.sharedMesh = mesh;
            terrain.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        private static Mesh BuildMesh()
        {
            int count = Resolution * Resolution;
            var vertices = new Vector3[count];
            var uv = new Vector2[count];
            var triangles = new int[(Resolution - 1) * (Resolution - 1) * 6];
            for (int z = 0; z < Resolution; z++)
            {
                for (int x = 0; x < Resolution; x++)
                {
                    float wx = Mathf.Lerp(-HalfWidth, HalfWidth, x / (float)(Resolution - 1));
                    float wz = Mathf.Lerp(-HalfLength, HalfLength, z / (float)(Resolution - 1));
                    float corridor = Mathf.InverseLerp(72f, 118f, Mathf.Abs(wx));
                    corridor = Mathf.SmoothStep(0f, 1f, corridor);
                    float broad = (Mathf.PerlinNoise((wx + 731f) * 0.0021f, (wz + 419f) * 0.0021f) - 0.48f) * 38f;
                    float detail = (Mathf.PerlinNoise((wx + 91f) * 0.012f, (wz + 227f) * 0.012f) - 0.5f) * 2.4f;
                    float height = Mathf.Max(-2f, broad + detail) * corridor;
                    int index = z * Resolution + x;
                    vertices[index] = new Vector3(wx, height, wz);
                    uv[index] = new Vector2(x / (float)(Resolution - 1) * 12f, z / (float)(Resolution - 1) * 12f);
                }
            }

            int ti = 0;
            for (int z = 0; z < Resolution - 1; z++)
            {
                for (int x = 0; x < Resolution - 1; x++)
                {
                    int a = z * Resolution + x;
                    int b = a + 1;
                    int c = a + Resolution;
                    int d = c + 1;
                    triangles[ti++] = a; triangles[ti++] = c; triangles[ti++] = b;
                    triangles[ti++] = b; triangles[ti++] = c; triangles[ti++] = d;
                }
            }

            var mesh = new Mesh { name = "Rolling open-world terrain" };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Material MakeGrass()
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = new Color(0.20f, 0.34f, 0.17f);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.12f);
            return material;
        }
    }
}