using UnityEngine;

namespace RedX
{
    /// <summary>Creates compact tiled road and terrain materials at runtime.</summary>
    public sealed class RedXSurfaceMaterialPass : MonoBehaviour
    {
        private System.Collections.IEnumerator Start()
        {
            // Bootstrap creates the road and terrain during Start; wait one frame for both passes.
            yield return null;

            GameObject road = GameObject.Find("Smooth asphalt highway");
            if (road != null)
            {
                Renderer renderer = road.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Material asphalt = MakeMaterial(new Color(0.22f, 0.23f, 0.24f), 0.28f);
                    asphalt.mainTexture = BuildTexture(256, 256, 0.22f, 0.035f, 0.12f);
                    asphalt.mainTextureScale = new Vector2(2f, 800f);
                    renderer.sharedMaterial = asphalt;
                }
            }

            GameObject terrainRoot = GameObject.Find("RedX rolling terrain mesh");
            if (terrainRoot != null)
            {
                Material grass = MakeMaterial(new Color(0.72f, 0.82f, 0.68f), 0.08f);
                grass.mainTexture = BuildTexture(256, 256, 0.31f, 0.12f, 0.08f);
                grass.mainTextureScale = Vector2.one;
                Renderer[] renderers = terrainRoot.GetComponentsInChildren<Renderer>();
                foreach (Renderer renderer in renderers)
                    renderer.sharedMaterial = grass;
            }
        }

        private static Material MakeMaterial(Color tint, float smoothness)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = tint;
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private static Texture2D BuildTexture(int width, int height, float baseValue, float contrast, float grain)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGB24, true);
            texture.name = "RedX procedural surface";
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Trilinear;
            texture.anisoLevel = 4;
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float broad = Mathf.PerlinNoise(x * 0.035f, y * 0.035f) - 0.5f;
                    float fine = Mathf.PerlinNoise(x * 0.31f + 13f, y * 0.31f + 7f) - 0.5f;
                    float speckle = Mathf.PerlinNoise(x * 0.91f + 3f, y * 0.91f + 19f) - 0.5f;
                    float value = Mathf.Clamp01(baseValue + broad * contrast + fine * grain + speckle * grain * 0.32f);
                    pixels[y * width + x] = new Color(value, value, value, 1f);
                }
            }
            texture.SetPixels(pixels);
            texture.Apply(true, true);
            return texture;
        }
    }
}