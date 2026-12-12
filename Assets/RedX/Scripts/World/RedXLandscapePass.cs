using UnityEngine;

namespace RedX
{
    /// <summary>
    /// Builds a 10 km x 10 km terrain from shared-resolution tiles.
    /// Tile borders sample the same world-space height function to avoid gaps.
    /// </summary>
    public sealed class RedXLandscapePass : MonoBehaviour
    {
        private const int TilesPerSide = 5;
        private const int Resolution = 81;
        private const float TileSize = 2000f;
        private const float HalfWorld = TilesPerSide * TileSize * 0.5f;

        private void Start()
        {
            GameObject oldGround = GameObject.Find("Continuous grassy landscape");
            if (oldGround != null)
            {
                Renderer oldRenderer = oldGround.GetComponent<Renderer>();
                if (oldRenderer != null) oldRenderer.enabled = false;
                Collider oldCollider = oldGround.GetComponent<Collider>();
                if (oldCollider != null) oldCollider.enabled = false;
            }

            GameObject root = new GameObject("RedX rolling terrain mesh");
            root.transform.SetParent(transform, false);
            root.transform.position = Vector3.zero;
            Material grass = MakeGrass();

            for (int z = 0; z < TilesPerSide; z++)
            {
                for (int x = 0; x < TilesPerSide; x++)
                {
                    float originX = -HalfWorld + x * TileSize;
                    float originZ = -HalfWorld + z * TileSize;
                    GameObject tile = new GameObject("Terrain tile " + x + " " + z);
                    tile.transform.SetParent(root.transform, false);
                    tile.transform.localPosition = new Vector3(originX, 0f, originZ);

                    Mesh mesh = BuildTile(originX, originZ);
                    tile.AddComponent<MeshFilter>().sharedMesh = mesh;
                    tile.AddComponent<MeshRenderer>().sharedMaterial = grass;
                    tile.AddComponent<MeshCollider>().sharedMesh = mesh;
                }
            }
        }

        private static Mesh BuildTile(float originX, float originZ)
        {
            int count = Resolution * Resolution;
            var vertices = new Vector3[count];
            var normals = new Vector3[count];
            var uv = new Vector2[count];
            var triangles = new int[(Resolution - 1) * (Resolution - 1) * 6];
            float spacing = TileSize / (Resolution - 1);
            var heights = new float[Resolution + 2, Resolution + 2];

            // Include a one-vertex border so adjacent tiles calculate identical seam normals.
            for (int z = -1; z <= Resolution; z++)
            {
                for (int x = -1; x <= Resolution; x++)
                {
                    float worldX = originX + x * spacing;
                    float worldZ = originZ + z * spacing;
                    heights[z + 1, x + 1] = SampleHeight(worldX, worldZ);
                }
            }

            for (int z = 0; z < Resolution; z++)
            {
                for (int x = 0; x < Resolution; x++)
                {
                    float localX = x * spacing;
                    float localZ = z * spacing;
                    float worldX = originX + localX;
                    float worldZ = originZ + localZ;
                    int index = z * Resolution + x;
                    vertices[index] = new Vector3(localX, heights[z + 1, x + 1], localZ);
                    float slopeX = (heights[z + 1, x + 2] - heights[z + 1, x]) / (2f * spacing);
                    float slopeZ = (heights[z + 2, x + 1] - heights[z, x + 1]) / (2f * spacing);
                    normals[index] = new Vector3(-slopeX, 1f, -slopeZ).normalized;
                    uv[index] = new Vector2(worldX * 0.055f, worldZ * 0.055f);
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

            var mesh = new Mesh { name = "RedX terrain tile" };
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        public static float SampleHeight(float x, float z)
        {
            float lateralDistance = Mathf.Abs(x - RedXRoadPath.CenterX(z));
            float corridor = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(72f, 150f, lateralDistance));
            float broad = (Mathf.PerlinNoise((x + 731f) * 0.00072f, (z + 419f) * 0.00072f) - 0.48f) * 82f;
            float rolling = (Mathf.PerlinNoise((x + 91f) * 0.0034f, (z + 227f) * 0.0034f) - 0.5f) * 17f;
            float detail = (Mathf.PerlinNoise((x + 17f) * 0.018f, (z + 63f) * 0.018f) - 0.5f) * 1.8f;
            float height = Mathf.Max(-3f, broad + rolling + detail) * corridor;

            // A broad mountain massif creates a distinct highland region west of the highway.
            float mountainX = (x + 1450f) / 760f;
            float mountainZ = (z - 120f) / 2050f;
            float massif = Mathf.Exp(-0.5f * (mountainX * mountainX + mountainZ * mountainZ));
            float ridgeNoise = Mathf.PerlinNoise((x + 2400f) * 0.0018f, (z + 900f) * 0.0015f);
            height += massif * (175f + ridgeNoise * 105f);

            // The eastern coast gently levels into a low sandy shoreline.
            float coast = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(3050f, 3850f, x));
            height = Mathf.Lerp(height, 1.25f + (Mathf.PerlinNoise(z * 0.0018f, 0.4f) - 0.5f) * 0.35f, coast);
            return height;
        }

        private static Material MakeGrass()
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = new Color(0.20f, 0.34f, 0.17f);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.12f);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.12f);
            return material;
        }
    }
}