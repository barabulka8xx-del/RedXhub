using System.Collections.Generic;
using UnityEngine;

namespace RedX
{
    /// <summary>Lightweight lane-following traffic with cars, vans, buses and articulated-looking trucks.</summary>
    public sealed class RedXTrafficPass : MonoBehaviour
    {
        private static Material[] paintMaterials;
        private static Material glassMaterial;
        private static Material tyreMaterial;
        private static Material metalMaterial;
        private static Material trailerMaterial;

        private static readonly Color[] Paints =
        {
            new Color(0.78f, 0.79f, 0.76f), new Color(0.045f, 0.16f, 0.25f),
            new Color(0.58f, 0.075f, 0.045f), new Color(0.12f, 0.14f, 0.15f),
            new Color(0.68f, 0.52f, 0.16f), new Color(0.12f, 0.29f, 0.18f),
            new Color(0.035f, 0.22f, 0.34f)
        };

        private void Start()
        {
            paintMaterials = new Material[Paints.Length];
            for (int i = 0; i < Paints.Length; i++) paintMaterials[i] = Make(Paints[i], 0.72f);
            glassMaterial = Make(new Color(0.025f, 0.065f, 0.085f), 0.78f);
            tyreMaterial = Make(new Color(0.018f, 0.02f, 0.022f), 0.12f);
            metalMaterial = Make(new Color(0.48f, 0.51f, 0.52f), 0.68f);
            trailerMaterial = Make(new Color(0.72f, 0.74f, 0.72f), 0.42f);
            for (int i = 0; i < 14; i++)
            {
                int type = i % 7;
                float z = -1250f + i * 270f;
                float lane = (i % 2 == 0) ? -2.0f : 2.0f;
                float speed = type >= 4 ? 18f + (i % 3) * 2.5f : 25f + (i % 4) * 4f;
                CreateTrafficVehicle(type, z, lane, speed);
            }
        }

        private void CreateTrafficVehicle(int type, float z, float laneOffset, float speed)
        {
            float length = type == 5 ? 10.8f : (type == 4 ? 8.2f : (type == 6 ? 9.5f : (type == 3 ? 5.1f : 4.35f)));
            float width = type >= 4 ? (type == 6 ? 2.5f : 2.45f) : (type == 2 ? 1.95f : 1.82f);
            float height = type == 5 ? 3.35f : (type == 4 ? 3.0f : (type == 6 ? 3.2f : (type == 3 ? 2.0f : 1.45f)));
            var root = new GameObject(type == 5 ? "Traffic semi truck" :
                type == 4 ? "Traffic delivery truck" : type == 6 ? "Traffic city bus" :
                type == 3 ? "Traffic van" : type == 2 ? "Traffic SUV" : "Traffic passenger car");
            root.transform.SetParent(transform, false);
            Vector3 start = RedXRoadPath.Offset(z, 0f, 0f, 0.12f) +
                RedXRoadPath.Right(z) * laneOffset;
            root.transform.position = start;
            root.transform.rotation = Quaternion.LookRotation(RedXRoadPath.Forward(z), Vector3.up);
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, height * 0.48f, 0f);
            collider.size = new Vector3(width, height, length);

            Material paint = paintMaterials[type];
            Material glass = glassMaterial;
            Material tyre = tyreMaterial;
            Material metal = metalMaterial;

            if (type == 5)
            {
                Part(root.transform, "Truck tractor cab", new Vector3(0f, height * 0.39f, length * 0.34f),
                    new Vector3(width * 0.9f, height * 0.76f, length * 0.30f), paint);
                Part(root.transform, "Truck windshield", new Vector3(0f, height * 0.68f, length * 0.495f),
                    new Vector3(width * 0.76f, height * 0.25f, 0.045f), glass);
                Part(root.transform, "Long freight trailer", new Vector3(0f, height * 0.53f, -length * 0.17f),
                    new Vector3(width * 0.94f, height * 0.83f, length * 0.68f), trailerMaterial);
                Part(root.transform, "Trailer lower chassis", new Vector3(0f, 0.38f, -length * 0.17f),
                    new Vector3(width * 0.98f, 0.25f, length * 0.72f), tyre);
                for (int axle = 0; axle < 3; axle++)
                    AddWheels(root.transform, width, -length * 0.40f + axle * 1.05f, tyre, metal);
                AddWheels(root.transform, width, length * 0.34f, tyre, metal);
            }
            else if (type == 4)
            {
                Part(root.transform, "Delivery truck cargo box", new Vector3(0f, height * 0.62f, -length * 0.10f),
                    new Vector3(width * 0.94f, height * 0.70f, length * 0.66f), paint);
                Part(root.transform, "Delivery truck cab", new Vector3(0f, height * 0.36f, length * 0.37f),
                    new Vector3(width * 0.88f, height * 0.68f, length * 0.25f), paint);
                Part(root.transform, "Truck windshield", new Vector3(0f, height * 0.59f, length * 0.505f),
                    new Vector3(width * 0.73f, height * 0.23f, 0.04f), glass);
                AddWheels(root.transform, width, -length * 0.32f, tyre, metal);
                AddWheels(root.transform, width, length * 0.34f, tyre, metal);
            }
            else if (type == 6)
            {
                Part(root.transform, "City bus lower body", new Vector3(0f, height * 0.48f, 0f),
                    new Vector3(width * 0.96f, height * 0.82f, length * 0.94f), paint);
                Part(root.transform, "Bus front windscreen", new Vector3(0f, height * 0.70f, length * 0.475f),
                    new Vector3(width * 0.82f, height * 0.36f, 0.045f), glass);
                Part(root.transform, "Bus rear window", new Vector3(0f, height * 0.70f, -length * 0.475f),
                    new Vector3(width * 0.78f, height * 0.34f, 0.045f), glass);
                for (int side = -1; side <= 1; side += 2)
                {
                    for (int window = 0; window < 5; window++)
                    {
                        float windowZ = -length * 0.37f + window * (length * 0.185f);
                        Part(root.transform, "Passenger panoramic bus window",
                            new Vector3(side * width * 0.485f, height * 0.70f, windowZ),
                            new Vector3(0.045f, height * 0.30f, length * 0.145f), glass);
                    }
                }
                AddWheels(root.transform, width, -length * 0.34f, tyre, metal);
                AddWheels(root.transform, width, length * 0.34f, tyre, metal);
                AddWheels(root.transform, width, -length * 0.05f, tyre, metal);
            }
            else
            {
                Part(root.transform, "Vehicle lower body", new Vector3(0f, height * 0.34f, 0f),
                    new Vector3(width, height * 0.46f, length * 0.92f), paint);
                Part(root.transform, "Vehicle cabin", new Vector3(0f, height * 0.70f, -length * 0.04f),
                    new Vector3(width * 0.78f, height * 0.43f, length * 0.48f), glass);
                if (type == 3)
                    Part(root.transform, "Van cargo roof", new Vector3(0f, height * 0.86f, -length * 0.08f),
                        new Vector3(width * 0.84f, height * 0.18f, length * 0.42f), paint);
                AddWheels(root.transform, width, -length * 0.31f, tyre, metal);
                AddWheels(root.transform, width, length * 0.31f, tyre, metal);
            }

            Part(root.transform, "Front bumper", new Vector3(0f, 0.28f, length * 0.49f),
                new Vector3(width * 0.9f, 0.16f, 0.12f), metal);
            Part(root.transform, "Rear bumper", new Vector3(0f, 0.28f, -length * 0.49f),
                new Vector3(width * 0.9f, 0.16f, 0.12f), metal);

            CombineVehicleMeshes(root.transform);
            root.AddComponent<RedXTrafficVehicle>().Initialize(speed, laneOffset, z);
        }

        private static void CombineVehicleMeshes(Transform root)
        {
            var groups = new Dictionary<Material, List<CombineInstance>>();
            MeshFilter[] filters = root.GetComponentsInChildren<MeshFilter>();
            foreach (MeshFilter filter in filters)
            {
                if (filter.transform == root || filter.sharedMesh == null) continue;
                MeshRenderer renderer = filter.GetComponent<MeshRenderer>();
                if (renderer == null || renderer.sharedMaterial == null) continue;
                Material material = renderer.sharedMaterial;
                if (!groups.TryGetValue(material, out List<CombineInstance> list))
                {
                    list = new List<CombineInstance>();
                    groups.Add(material, list);
                }
                list.Add(new CombineInstance
                {
                    mesh = filter.sharedMesh,
                    transform = root.worldToLocalMatrix * filter.transform.localToWorldMatrix
                });
            }

            foreach (KeyValuePair<Material, List<CombineInstance>> group in groups)
            {
                var mesh = new Mesh { name = "Combined traffic vehicle mesh" };
                mesh.CombineMeshes(group.Value.ToArray(), true, true);
                mesh.RecalculateBounds();
                var combined = new GameObject("Combined traffic body and details");
                combined.transform.SetParent(root, false);
                combined.AddComponent<MeshFilter>().sharedMesh = mesh;
                combined.AddComponent<MeshRenderer>().sharedMaterial = group.Key;
            }

            foreach (MeshFilter filter in filters)
                if (filter != null && filter.transform != root) Object.Destroy(filter.gameObject);
        }

        private static void AddWheels(Transform root, float width, float z, Material tyre, Material rim)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Traffic tyre";
                wheel.transform.SetParent(root, false);
                wheel.transform.localPosition = new Vector3(side * (width * 0.51f), 0.32f, z);
                wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                wheel.transform.localScale = new Vector3(0.72f, 0.17f, 0.72f);
                wheel.GetComponent<Renderer>().sharedMaterial = tyre;
                Object.Destroy(wheel.GetComponent<Collider>());
                var hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                hub.name = "Traffic alloy hub";
                hub.transform.SetParent(root, false);
                hub.transform.localPosition = wheel.transform.localPosition + new Vector3(side * 0.12f, 0f, 0f);
                hub.transform.localRotation = wheel.transform.localRotation;
                hub.transform.localScale = new Vector3(0.40f, 0.05f, 0.40f);
                hub.GetComponent<Renderer>().sharedMaterial = rim;
                Object.Destroy(hub.GetComponent<Collider>());
            }
        }

        private static GameObject Part(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = material;
            Object.Destroy(item.GetComponent<Collider>());
            return item;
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

    public sealed class RedXTrafficVehicle : MonoBehaviour
    {
        private static readonly List<RedXTrafficVehicle> Active = new List<RedXTrafficVehicle>();
        private Rigidbody body;
        private float speed;
        private float currentSpeed;
        private float lane;
        private float progress;
        private float direction;

        public void Initialize(float speedKph, float laneOffset, float startZ)
        {
            body = GetComponent<Rigidbody>();
            speed = speedKph / 3.6f;
            currentSpeed = speed;
            Active.Add(this);
            lane = laneOffset;
            progress = startZ;
            direction = laneOffset > 0f ? -1f : 1f;
        }

        private void FixedUpdate()
        {
            if (body == null) return;
            float nearestAhead = 10000f;
            foreach (RedXTrafficVehicle other in Active)
            {
                if (other == null || other == this || Mathf.Abs(other.lane - lane) > 0.1f ||
                    other.direction != direction) continue;
                float gap = Mathf.Repeat((other.progress - progress) * direction, 8100f);
                if (gap > 0.5f) nearestAhead = Mathf.Min(nearestAhead, gap);
            }
            float targetSpeed = speed;
            if (nearestAhead < 55f)
                targetSpeed *= Mathf.Clamp01((nearestAhead - 11f) / 44f);
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, 12f * Time.fixedDeltaTime);
            progress += currentSpeed * direction * Time.fixedDeltaTime;
            if (progress > 4050f) progress = -4050f;
            if (progress < -4050f) progress = 4050f;
            Vector3 position = RedXRoadPath.Offset(progress, 0f, 0f, 0.12f) +
                RedXRoadPath.Right(progress) * lane;
            Quaternion rotation = Quaternion.LookRotation(RedXRoadPath.Forward(progress) * direction, Vector3.up);
            body.MovePosition(position);
            body.MoveRotation(rotation);
        }

        private void OnDestroy()
        {
            Active.Remove(this);
        }
    }
}