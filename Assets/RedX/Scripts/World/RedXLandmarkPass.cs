using UnityEngine;

namespace RedX
{
    /// <summary>Creates a compact roadside service stop with recognizable silhouettes.</summary>
    public sealed class RedXLandmarkPass : MonoBehaviour
    {
        private void Start()
        {
            Material concrete = Mat(new Color(0.34f, 0.36f, 0.36f));
            Material canopy = Mat(new Color(0.88f, 0.88f, 0.82f));
            Material red = Mat(new Color(0.68f, 0.035f, 0.025f));
            Material dark = Mat(new Color(0.055f, 0.065f, 0.07f));
            Material glass = Mat(new Color(0.08f, 0.20f, 0.24f));
            Material white = Mat(new Color(0.86f, 0.87f, 0.82f));
            Material yellow = Mat(new Color(0.95f, 0.66f, 0.12f));

            // A broad paved entrance connects the station to the highway shoulder.
            Box("Service station entrance", new Vector3(19f, 0.015f, 58f),
                new Vector3(25f, 0.08f, 17f), concrete, true);
            Box("Station forecourt", new Vector3(39f, 0.035f, 58f),
                new Vector3(34f, 0.12f, 31f), dark, true);

            // Low building, storefront glazing and a bright fascia.
            Box("Roadside service shop", new Vector3(51f, 2.2f, 70f),
                new Vector3(19f, 4.4f, 10f), white, true);
            Box("Shop front glazing", new Vector3(51f, 2.35f, 64.88f),
                new Vector3(13f, 2.35f, 0.08f), glass, false);
            Box("Shop red fascia", new Vector3(51f, 4.0f, 64.7f),
                new Vector3(19.2f, 0.42f, 0.35f), red, false);
            Box("Shop roof cap", new Vector3(51f, 4.55f, 70f),
                new Vector3(20f, 0.3f, 11f), concrete, false);

            // Canopy roof and four supports create a visible landmark from the road.
            Box("Fuel canopy roof", new Vector3(31f, 5.2f, 48f),
                new Vector3(22f, 0.55f, 15f), canopy, true);
            Box("Canopy red trim", new Vector3(31f, 4.88f, 40.55f),
                new Vector3(22f, 0.22f, 0.28f), red, false);
            for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Box("Canopy support", new Vector3(31f + x * 9.4f, 2.55f, 48f + z * 5.8f),
                    new Vector3(0.38f, 5.1f, 0.38f), white, true);

            // Three simplified dispensers with dark screens and hose details.
            for (int i = 0; i < 3; i++)
            {
                float x = 24f + i * 7f;
                Box("Fuel dispenser", new Vector3(x, 1.25f, 48f),
                    new Vector3(1.05f, 2.35f, 0.82f), white, true);
                Box("Fuel display", new Vector3(x, 1.72f, 47.56f),
                    new Vector3(0.68f, 0.52f, 0.035f), dark, false);
                Box("Fuel grade stripe", new Vector3(x, 0.75f, 47.56f),
                    new Vector3(0.78f, 0.16f, 0.045f), red, false);
                Box("Hose", new Vector3(x + 0.57f, 1.05f, 48f),
                    new Vector3(0.08f, 0.9f, 0.08f), dark, false);
            }

            // A small roadside sign gives the stop a readable silhouette.
            Box("Station sign post", new Vector3(54f, 3.2f, 37f),
                new Vector3(0.32f, 6.4f, 0.32f), concrete, true);
            Box("Station sign panel", new Vector3(54f, 6.3f, 37f),
                new Vector3(5.8f, 2.0f, 0.3f), red, false);
            Box("Station sign inset", new Vector3(54f, 6.3f, 36.82f),
                new Vector3(5.2f, 1.4f, 0.08f), white, false);

            // Parking bays are thin painted strips, not colliders.
            for (int i = 0; i < 5; i++)
                Box("Parking bay marking", new Vector3(43f + i * 3.1f, 0.105f, 80f),
                    new Vector3(0.10f, 0.025f, 7f), yellow, false);
        }

        private static Material Mat(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.28f);
            return material;
        }

        private static GameObject Box(string name, Vector3 position, Vector3 scale, Material material, bool collider)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.position = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            if (!collider)
            {
                Collider shape = item.GetComponent<Collider>();
                if (shape != null) Object.Destroy(shape);
            }
            return item;
        }
    }
}