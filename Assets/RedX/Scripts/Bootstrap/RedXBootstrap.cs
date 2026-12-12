using UnityEngine;

namespace RedX
{
    /// <summary>
    /// Temporary entry point for the first playable environment.
    /// Builds a safe, grounded test space at runtime so the project never starts over an empty void.
    /// Replace generated test geometry with authored assets as the world-production milestone advances.
    /// </summary>
    public sealed class RedXBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;

        private void Start()
        {
            if (buildOnStart) BuildTestWorld();
        }

        private void BuildTestWorld()
        {
            RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.58f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.66f, 0.73f, 0.80f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 90f;
            RenderSettings.fogEndDistance = 420f;

            var sun = new GameObject("Sun");
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            CreateGround();
            CreateRoad();
            CreateVehicle();
            CreateCamera();
        }

        private static void CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground - collision enabled";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(45f, 1f, 45f);
            var renderer = ground.GetComponent<Renderer>();
            renderer.material = MakeMaterial(new Color(0.22f, 0.34f, 0.20f));
        }

        private static void CreateRoad()
        {
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Asphalt test road";
            road.transform.position = new Vector3(0f, 0.035f, 0f);
            road.transform.localScale = new Vector3(10f, 0.12f, 520f);
            road.GetComponent<Renderer>().material = MakeMaterial(new Color(0.12f, 0.13f, 0.14f));

            for (int z = -250; z <= 250; z += 18)
            {
                var mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mark.name = "Road centre marking";
                mark.transform.position = new Vector3(0f, 0.105f, z);
                mark.transform.localScale = new Vector3(0.18f, 0.025f, 7f);
                mark.GetComponent<Collider>().enabled = false;
                mark.GetComponent<Renderer>().material = MakeMaterial(new Color(0.88f, 0.82f, 0.58f));
            }
        }

        private static void CreateVehicle()
        {
            var car = new GameObject("RedX test vehicle");
            car.transform.position = new Vector3(0f, 1.1f, -8f);
            car.AddComponent<Rigidbody>().mass = 1350f;
            car.GetComponent<Rigidbody>().centerOfMass = new Vector3(0f, -0.45f, 0f);
            car.AddComponent<BoxCollider>().size = new Vector3(1.9f, 0.75f, 4.2f);

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Vehicle body";
            body.transform.SetParent(car.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            body.transform.localScale = new Vector3(1.9f, 0.55f, 4.2f);
            Object.Destroy(body.GetComponent<Collider>());
            body.GetComponent<Renderer>().material = MakeMaterial(new Color(0.62f, 0.035f, 0.025f));

            var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabin.name = "Vehicle cabin";
            cabin.transform.SetParent(car.transform, false);
            cabin.transform.localPosition = new Vector3(0f, 0.68f, -0.35f);
            cabin.transform.localScale = new Vector3(1.55f, 0.62f, 1.9f);
            Object.Destroy(cabin.GetComponent<Collider>());
            cabin.GetComponent<Renderer>().material = MakeMaterial(new Color(0.055f, 0.09f, 0.12f));

            var controller = car.AddComponent<VehicleController>();
            controller.Configure(14500f, 32f, 7.5f);
            car.AddComponent<MobileDrivingHUD>();
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Chase Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 68f;
            cameraObject.AddComponent<AudioListener>();
            var follow = cameraObject.AddComponent<ChaseCamera>();
            var vehicle = GameObject.Find("RedX test vehicle");
            follow.SetTarget(vehicle.transform);
            cameraObject.transform.position = vehicle.transform.position + new Vector3(0f, 4f, -8f);
        }

        private static Material MakeMaterial(Color color)
        {
            var shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}