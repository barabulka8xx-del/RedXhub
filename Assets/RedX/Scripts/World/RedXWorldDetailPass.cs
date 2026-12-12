using UnityEngine;

namespace RedX
{
    /// <summary>Small, low-cost landmarks to break up the empty roadside silhouette.</summary>
    public sealed class RedXWorldDetailPass : MonoBehaviour
    {
        private void Start()
        {
            Material stone = Mat(new Color(0.30f, 0.32f, 0.31f));
            Material shrub = Mat(new Color(0.10f, 0.22f, 0.095f));
            Material signFace = Mat(new Color(0.055f, 0.12f, 0.16f));
            Material signEdge = Mat(new Color(0.68f, 0.72f, 0.70f));

            for (int i = 0; i < 10; i++)
            {
                float z = -340f + i * 74f;
                float side = (i % 2 == 0) ? -1f : 1f;
                float lateral = 19f + (i % 3) * 5f;
                Vector3 rockPosition = RedXRoadPath.Offset(z, side, lateral, 0.5f);
                Rock(rockPosition, new Vector3(1.8f + (i % 3) * 0.55f, 0.9f + (i % 2) * 0.4f, 1.4f), stone);
                Bush(RedXRoadPath.Offset(z + 2.8f, side, lateral + 3.2f, 0.45f), shrub);
                Bush(RedXRoadPath.Offset(z - 2.5f, side, lateral - 2.4f, 0.35f), shrub);
            }

            for (int i = 0; i < 4; i++)
            {
                float z = -250f + i * 165f;
                float side = i % 2 == 0 ? -1f : 1f;
                Vector3 basePos = RedXRoadPath.Offset(z, side, 8.5f);
                Quaternion faceRoad = Quaternion.LookRotation(-side * RedXRoadPath.Right(z), Vector3.up);
                GameObject post = Primitive(PrimitiveType.Cylinder, "Road sign post", basePos + Vector3.up * 1.65f,
                    new Vector3(0.10f, 1.65f, 0.10f), signEdge);
                post.transform.rotation = faceRoad;
                GameObject sign = Primitive(PrimitiveType.Cube, "Blue route information sign", basePos + Vector3.up * 3.0f,
                    new Vector3(1.35f, 0.78f, 0.10f), signFace);
                sign.transform.rotation = faceRoad;
                GameObject border = Primitive(PrimitiveType.Cube, "Sign border", basePos + Vector3.up * 3.0f + faceRoad * Vector3.forward * 0.08f,
                    new Vector3(1.43f, 0.86f, 0.045f), signEdge);
                border.transform.rotation = faceRoad;
            }
        }

        private static Material Mat(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = color;
            return material;
        }

        private static void Rock(Vector3 position, Vector3 scale, Material material)
        {
            var rock = Primitive(PrimitiveType.Sphere, "Roadside boulder", position, scale, material);
            rock.transform.rotation = Quaternion.Euler(7f, position.z * 0.7f, 13f);
        }

        private static void Bush(Vector3 position, Material material)
        {
            var bush = Primitive(PrimitiveType.Sphere, "Low roadside shrub", position,
                new Vector3(1.5f, 0.75f, 1.15f), material);
            bush.transform.rotation = Quaternion.Euler(0f, position.z * 2f, 0f);
        }

        private static GameObject Primitive(PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material)
        {
            var item = GameObject.CreatePrimitive(type);
            item.name = name;
            item.transform.position = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            var collider = item.GetComponent<Collider>();
            if (collider != null) Object.Destroy(collider);
            return item;
        }
    }
}