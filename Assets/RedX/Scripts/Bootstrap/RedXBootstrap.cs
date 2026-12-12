using UnityEngine;

namespace RedX
{
    /// <summary>
    /// Creates the first art-directed driving slice from reusable procedural meshes.
    /// These are original runtime assets, not placeholders copied from another project.
    /// </summary>
    public sealed class RedXBootstrap : MonoBehaviour
    {
        [SerializeField] private bool buildOnStart = true;
        private static Material grass, asphalt, line, redPaint, glass, rubber, metal, leaf, bark, rock, white, lamp;

        private void Start()
        {
            if (buildOnStart) BuildWorld();
        }

        private void BuildWorld()
        {
            grass = Mat(new Color(0.19f, 0.31f, 0.16f), 0.92f);
            asphalt = Mat(new Color(0.075f, 0.085f, 0.095f), 0.96f);
            line = Mat(new Color(0.92f, 0.82f, 0.57f), 0.55f);
            redPaint = Mat(new Color(0.62f, 0.018f, 0.025f), 0.28f);
            glass = Mat(new Color(0.025f, 0.075f, 0.10f), 0.12f);
            rubber = Mat(new Color(0.018f, 0.021f, 0.024f), 0.98f);
            metal = Mat(new Color(0.42f, 0.46f, 0.49f), 0.24f);
            leaf = Mat(new Color(0.12f, 0.27f, 0.12f), 0.95f);
            bark = Mat(new Color(0.22f, 0.12f, 0.065f), 1f);
            rock = Mat(new Color(0.27f, 0.30f, 0.31f), 1f);
            white = Mat(new Color(0.82f, 0.84f, 0.82f), 0.3f);
            lamp = Mat(new Color(1f, 0.78f, 0.42f), 0.18f);
            lamp.EnableKeyword("_EMISSION");
            lamp.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.18f) * 1.8f);

            RenderSettings.ambientLight = new Color(0.58f, 0.62f, 0.67f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.62f, 0.72f, 0.79f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 180f;
            RenderSettings.fogEndDistance = 760f;
            CreateLighting();
            CreateSky();
            CreateLandscape();
            gameObject.AddComponent<RedXLandscapePass>();
            gameObject.AddComponent<RedXSurfaceMaterialPass>();
            gameObject.AddComponent<RedXWorldDetailPass>();
            gameObject.AddComponent<RedXCityDistrictPass>();
            gameObject.AddComponent<RedXLandmarkPass>();
            gameObject.AddComponent<RedXRouteNetworkPass>();
            gameObject.AddComponent<RedXTrafficPass>();
            CreateRoad();
            CreateRoadside();
            CreateVehicle();
            GameObject.Find("RedX GT - player car").AddComponent<RedXVehicleArtPass>();
            CreateCamera();
        }

        private static void CreateSky()
        {
            Shader skyShader = Shader.Find("Skybox/Procedural");
            if (skyShader == null) return;
            var sky = new Material(skyShader);
            if (sky.HasProperty("_SunSize")) sky.SetFloat("_SunSize", 0.035f);
            if (sky.HasProperty("_SunSizeConvergence")) sky.SetFloat("_SunSizeConvergence", 6f);
            if (sky.HasProperty("_AtmosphereThickness")) sky.SetFloat("_AtmosphereThickness", 1.15f);
            if (sky.HasProperty("_SkyTint")) sky.SetColor("_SkyTint", new Color(0.48f, 0.62f, 0.78f));
            if (sky.HasProperty("_GroundColor")) sky.SetColor("_GroundColor", new Color(0.30f, 0.29f, 0.25f));
            if (sky.HasProperty("_Exposure")) sky.SetFloat("_Exposure", 1.05f);
            RenderSettings.skybox = sky;
            if (RenderSettings.sun == null)
                RenderSettings.sun = Object.FindObjectOfType<Light>();
        }

        private static Material Mat(Color color, float smooth)
        {
            Shader s = Shader.Find("Standard");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Lit");
            var m = new Material(s);
            m.color = color;
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 1f - smooth);
            return m;
        }

        private static void CreateLighting()
        {
            var sun = new GameObject("Warm afternoon sun");
            sun.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
            var l = sun.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.25f;
            l.color = new Color(1f, 0.91f, 0.78f);
            l.shadows = LightShadows.Soft;
            l.shadowStrength = 0.78f;
        }

        private static void CreateLandscape()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Continuous grassy landscape";
            ground.transform.localScale = new Vector3(90f, 1f, 100f);
            ground.GetComponent<Renderer>().material = grass;

            // The tiled landscape pass supplies the distant rolling hills across the full map.
        }

        private static void CreateRoad()
        {
            Mesh roadMesh = BuildRoadRibbon(-6.5f, 6.5f, 0.095f, "RedX curved highway");
            var road = new GameObject("Smooth asphalt highway");
            road.AddComponent<MeshFilter>().sharedMesh = roadMesh;
            road.AddComponent<MeshRenderer>().sharedMaterial = asphalt;
            road.AddComponent<MeshCollider>().sharedMesh = roadMesh;

            for (int side = -1; side <= 1; side += 2)
            {
                CreateRoadStrip("Road edge line", side * 5.95f, 0.065f, 0.105f, white);
                CreateRoadStrip("Shoulder gravel strip", side * 7.45f, 1.8f, 0.018f, rock);
            }
            CreateDashedCenterLine();
        }

        private static Mesh BuildRoadRibbon(float innerOffset, float outerOffset, float y, string meshName)
        {
            const float start = -4100f;
            const float end = 4100f;
            const float step = 10f;
            int sections = Mathf.RoundToInt((end - start) / step) + 1;
            var vertices = new Vector3[sections * 2];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[(sections - 1) * 6];

            for (int i = 0; i < sections; i++)
            {
                float z = start + i * step;
                Vector3 center = new Vector3(RedXRoadPath.CenterX(z), y, z);
                Vector3 right = RedXRoadPath.Right(z);
                vertices[i * 2] = center + right * innerOffset;
                vertices[i * 2 + 1] = center + right * outerOffset;
                float distanceUv = (z - start) * 0.1f;
                uv[i * 2] = new Vector2(0f, distanceUv);
                uv[i * 2 + 1] = new Vector2(1f, distanceUv);
            }

            int ti = 0;
            for (int i = 0; i < sections - 1; i++)
            {
                int a = i * 2;
                int b = a + 1;
                int c = a + 2;
                int d = a + 3;
                triangles[ti++] = a; triangles[ti++] = c; triangles[ti++] = b;
                triangles[ti++] = b; triangles[ti++] = c; triangles[ti++] = d;
            }

            var mesh = new Mesh { name = meshName };
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void CreateRoadStrip(string name, float centerOffset, float width, float y, Material material)
        {
            Mesh mesh = BuildRoadRibbon(centerOffset - width * 0.5f, centerOffset + width * 0.5f, y, name + " mesh");
            var strip = new GameObject(name);
            strip.AddComponent<MeshFilter>().sharedMesh = mesh;
            strip.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void CreateDashedCenterLine()
        {
            const float start = -4100f;
            const float end = 4100f;
            const float dashLength = 8f;
            const float dashStep = 20f;
            var vertices = new System.Collections.Generic.List<Vector3>();
            var triangles = new System.Collections.Generic.List<int>();

            for (float z = start; z < end; z += dashStep)
            {
                int first = vertices.Count;
                Vector3 center = new Vector3(RedXRoadPath.CenterX(z), 0.105f, z);
                Vector3 right = RedXRoadPath.Right(z);
                Vector3 farCenter = new Vector3(RedXRoadPath.CenterX(z + dashLength), 0.105f, z + dashLength);
                Vector3 farRight = RedXRoadPath.Right(z + dashLength);
                vertices.Add(center - right * 0.08f);
                vertices.Add(farCenter - farRight * 0.08f);
                vertices.Add(center + right * 0.08f);
                vertices.Add(farCenter + farRight * 0.08f);
                triangles.Add(first); triangles.Add(first + 1); triangles.Add(first + 2);
                triangles.Add(first + 2); triangles.Add(first + 1); triangles.Add(first + 3);
            }

            var mesh = new Mesh { name = "Curved highway centre dash mesh" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var markings = new GameObject("Centre lane dash mesh");
            markings.AddComponent<MeshFilter>().sharedMesh = mesh;
            markings.AddComponent<MeshRenderer>().sharedMaterial = line;
        }

        private static void CreateRoadside()
        {
            int row = 0;
            for (int z = -3900; z <= 3900; z += 180, row++)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 treePosition = RedXRoadPath.Offset(z, side, 18f + (row % 3) * 2.2f);
                    CreateTree(treePosition);
                    if (row % 2 == 0)
                        Cube("Reflective roadside post", RedXRoadPath.Offset(z + 10f, side, 7.1f, 0.55f),
                            new Vector3(0.13f, 1.1f, 0.13f), white, false);
                }
            }
            // Buildings follow the route's changing centreline instead of cutting into the road.
            CreateBuilding(RedXRoadPath.Offset(65f, -1f, 31f), new Vector3(15f, 7f, 13f));
            CreateBuilding(RedXRoadPath.Offset(190f, 1f, 34f), new Vector3(18f, 9f, 16f));
            CreateBuilding(RedXRoadPath.Offset(-185f, -1f, 38f), new Vector3(20f, 8f, 14f));
            CreateBuilding(RedXRoadPath.Offset(1180f, 1f, 42f), new Vector3(22f, 8f, 17f));
            CreateBuilding(RedXRoadPath.Offset(-1420f, -1f, 46f), new Vector3(24f, 10f, 18f));
            CreateBuilding(RedXRoadPath.Offset(2860f, 1f, 37f), new Vector3(20f, 8f, 15f));
            CreateBuilding(RedXRoadPath.Offset(-3180f, -1f, 40f), new Vector3(23f, 9f, 17f));
        }

        private static void CreateTree(Vector3 p)
        {
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Tree trunk";
            trunk.transform.position = p + Vector3.up * 1.5f;
            trunk.transform.localScale = new Vector3(0.34f, 1.5f, 0.34f);
            trunk.GetComponent<Renderer>().material = bark;
            trunk.GetComponent<Collider>().enabled = false;
            for (int i = 0; i < 3; i++)
            {
                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Layered tree canopy";
                crown.transform.position = p + Vector3.up * (3.1f + i * 0.72f);
                crown.transform.localScale = new Vector3(2.2f - i * 0.35f, 2.1f, 2.2f - i * 0.35f);
                crown.GetComponent<Renderer>().material = leaf;
                crown.GetComponent<Collider>().enabled = false;
            }
        }

        private static void CreateBuilding(Vector3 p, Vector3 size)
        {
            Cube("Roadside service building", p + Vector3.up * size.y * 0.5f, size, Mat(new Color(0.62f, 0.56f, 0.43f), 0.9f), true);
            for (int x = -1; x <= 1; x += 2)
                Cube("Dark shop window", p + new Vector3(x * size.x * 0.23f, size.y * 0.55f, -size.z * 0.505f),
                    new Vector3(size.x * 0.22f, size.y * 0.34f, 0.08f), glass, false);
            Cube("Flat roof", p + Vector3.up * (size.y + 0.18f), new Vector3(size.x + 0.5f, 0.36f, size.z + 0.5f), rock, false);
        }

        private static void CreateVehicle()
        {
            var car = new GameObject("RedX GT - player car");
            car.transform.position = RedXRoadPath.Offset(-18f, 0f, 0f, 1.02f);
            car.transform.rotation = Quaternion.LookRotation(RedXRoadPath.Forward(-18f), Vector3.up);
            var rb = car.AddComponent<Rigidbody>();
            rb.mass = 1420f;
            rb.drag = 0.025f;
            rb.angularDrag = 0.7f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.centerOfMass = new Vector3(0f, -0.38f, 0f);
            car.AddComponent<BoxCollider>().size = new Vector3(1.92f, 0.72f, 4.45f);

            CreateBodyShell(car.transform, redPaint);
            Part(car.transform, "Long front hood", new Vector3(0f, 0.29f, 1.15f), new Vector3(1.78f, 0.18f, 1.55f), redPaint);
            Part(car.transform, "Rear deck", new Vector3(0f, 0.30f, -1.55f), new Vector3(1.78f, 0.18f, 0.8f), redPaint);
            Part(car.transform, "Panoramic dark cabin", new Vector3(0f, 0.62f, -0.25f), new Vector3(1.48f, 0.65f, 2.05f), glass);
            Part(car.transform, "Front windscreen", new Vector3(0f, 0.78f, 0.77f), new Vector3(1.38f, 0.47f, 0.055f), glass).transform.localRotation = Quaternion.Euler(-20f, 0f, 0f);
            Part(car.transform, "Rear glass", new Vector3(0f, 0.77f, -1.27f), new Vector3(1.35f, 0.42f, 0.055f), glass).transform.localRotation = Quaternion.Euler(20f, 0f, 0f);
            for (int side = -1; side <= 1; side += 2)
            {
                Part(car.transform, "Front side window", new Vector3(side * 0.755f, 0.70f, 0.25f), new Vector3(0.045f, 0.34f, 0.76f), glass);
                Part(car.transform, "Rear side window", new Vector3(side * 0.755f, 0.70f, -0.72f), new Vector3(0.045f, 0.34f, 0.70f), glass);
                Part(car.transform, "Door handle", new Vector3(side * 0.976f, 0.27f, -0.20f), new Vector3(0.025f, 0.045f, 0.24f), metal);
            }
            Part(car.transform, "Front splitter", new Vector3(0f, -0.12f, 2.23f), new Vector3(1.95f, 0.09f, 0.25f), rubber);
            Part(car.transform, "Rear diffuser", new Vector3(0f, -0.12f, -2.23f), new Vector3(1.82f, 0.12f, 0.28f), rubber);
            Part(car.transform, "Rear wing", new Vector3(0f, 0.83f, -1.92f), new Vector3(1.75f, 0.10f, 0.28f), metal);
            for (int side = -1; side <= 1; side += 2)
            {
                Part(car.transform, "Side skirt", new Vector3(side * 0.94f, -0.12f, 0f), new Vector3(0.12f, 0.16f, 2.65f), rubber);
                Part(car.transform, "Side mirror", new Vector3(side * 0.82f, 0.61f, 0.65f), new Vector3(0.28f, 0.14f, 0.24f), redPaint);
                Part(car.transform, "LED headlamp", new Vector3(side * 0.63f, 0.27f, 2.285f), new Vector3(0.48f, 0.16f, 0.035f), lamp);
                Part(car.transform, "Tail lamp", new Vector3(side * 0.63f, 0.25f, -2.29f), new Vector3(0.48f, 0.14f, 0.035f), Mat(new Color(0.75f, 0.015f, 0.01f), 0.2f));
                for (int axle = -1; axle <= 1; axle += 2)
                    CreateWheel(car.transform, side * 0.98f, -0.56f, axle * 1.42f);
            }

            var controller = car.AddComponent<VehicleController>();
            controller.Configure(18500f, 30f, 10500f);
            car.AddComponent<MobileDrivingHUD>();
        }

        private static void CreateWheel(Transform parent, float x, float y, float z)
        {
            var mount = new GameObject("WheelCollider mount");
            mount.transform.SetParent(parent, false);
            mount.transform.localPosition = new Vector3(x, y, z);
            var wc = mount.AddComponent<WheelCollider>();
            wc.radius = 0.36f;
            wc.suspensionDistance = 0.19f;
            wc.mass = 32f;
            wc.wheelDampingRate = 1.2f;
            wc.forceAppPointDistance = 0.12f;
            JointSpring spring = wc.suspensionSpring;
            spring.spring = 32000f;
            spring.damper = 4300f;
            spring.targetPosition = 0.52f;
            wc.suspensionSpring = spring;
            WheelFrictionCurve forward = wc.forwardFriction;
            forward.extremumSlip = 0.38f;
            forward.extremumValue = 1f;
            forward.asymptoteSlip = 0.8f;
            forward.asymptoteValue = 0.72f;
            forward.stiffness = 1.35f;
            wc.forwardFriction = forward;
            WheelFrictionCurve sideways = wc.sidewaysFriction;
            sideways.extremumSlip = 0.22f;
            sideways.extremumValue = 1f;
            sideways.asymptoteSlip = 0.5f;
            sideways.asymptoteValue = 0.78f;
            sideways.stiffness = 1.45f;
            wc.sidewaysFriction = sideways;

            var visual = new GameObject("WheelVisual");
            visual.transform.SetParent(mount.transform, false);
            visual.transform.localPosition = Vector3.zero;
            var tyre = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tyre.name = "Performance tyre";
            tyre.transform.SetParent(visual.transform, false);
            tyre.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            tyre.transform.localScale = new Vector3(0.72f, 0.19f, 0.72f);
            tyre.GetComponent<Renderer>().material = rubber;
            Object.Destroy(tyre.GetComponent<Collider>());

            var rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rim.name = "Machined alloy rim";
            rim.transform.SetParent(visual.transform, false);
            rim.transform.localPosition = new Vector3(Mathf.Sign(x) * 0.07f, 0f, 0f);
            rim.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            rim.transform.localScale = new Vector3(0.48f, 0.13f, 0.48f);
            rim.GetComponent<Renderer>().material = metal;
            Object.Destroy(rim.GetComponent<Collider>());
            for (int spoke = 0; spoke < 5; spoke++)
            {
                float angle = spoke * 72f;
                var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bar.name = "Alloy rim spoke";
                bar.transform.SetParent(visual.transform, false);
                bar.transform.localPosition = new Vector3(Mathf.Sign(x) * 0.145f,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * 0.15f,
                    Mathf.Cos(angle * Mathf.Deg2Rad) * 0.15f);
                bar.transform.localRotation = Quaternion.Euler(angle, 0f, 0f);
                bar.transform.localScale = new Vector3(0.055f, 0.045f, 0.29f);
                bar.GetComponent<Renderer>().material = metal;
                Object.Destroy(bar.GetComponent<Collider>());
            }
        }

        private static void CreateBodyShell(Transform parent, Material material)
        {
            // Eight-point chamfered cross sections create a tapered sports-car silhouette.
            float[] z = { -2.28f, -1.82f, -0.95f, 0.85f, 1.72f, 2.28f };
            float[] width = { 0.72f, 0.91f, 0.96f, 0.96f, 0.86f, 0.70f };
            float[] top = { 0.25f, 0.38f, 0.40f, 0.38f, 0.31f, 0.22f };
            const int sides = 8;
            var vertices = new Vector3[z.Length * sides];
            var uv = new Vector2[vertices.Length];
            for (int r = 0; r < z.Length; r++)
            {
                float w = width[r];
                float t = top[r];
                Vector2[] ring =
                {
                    new Vector2(-w * 0.76f, -0.20f), new Vector2(-w, -0.08f),
                    new Vector2(-w, t - 0.10f), new Vector2(-w * 0.76f, t),
                    new Vector2(w * 0.76f, t), new Vector2(w, t - 0.10f),
                    new Vector2(w, -0.08f), new Vector2(w * 0.76f, -0.20f)
                };
                for (int s = 0; s < sides; s++)
                {
                    int index = r * sides + s;
                    vertices[index] = new Vector3(ring[s].x, ring[s].y, z[r]);
                    uv[index] = new Vector2((float)s / (sides - 1), (float)r / (z.Length - 1));
                }
            }
            var triangles = new int[(z.Length - 1) * sides * 6];
            int ti = 0;
            for (int r = 0; r < z.Length - 1; r++)
            {
                for (int s = 0; s < sides; s++)
                {
                    int a = r * sides + s;
                    int b = r * sides + (s + 1) % sides;
                    int c = (r + 1) * sides + s;
                    int d = (r + 1) * sides + (s + 1) % sides;
                    triangles[ti++] = a; triangles[ti++] = c; triangles[ti++] = b;
                    triangles[ti++] = b; triangles[ti++] = c; triangles[ti++] = d;
                }
            }
            var mesh = new Mesh();
            mesh.name = "RedX sculpted body mesh";
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            var shell = new GameObject("Sculpted GT body");
            shell.transform.SetParent(parent, false);
            shell.AddComponent<MeshFilter>().sharedMesh = mesh;
            shell.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static GameObject Part(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
            o.name = name;
            o.transform.SetParent(parent, false);
            o.transform.localPosition = pos;
            o.transform.localScale = scale;
            o.GetComponent<Renderer>().material = mat;
            Object.Destroy(o.GetComponent<Collider>());
            return o;
        }

        private static GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat, bool collider)
        {
            var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
            o.name = name;
            o.transform.position = pos;
            o.transform.localScale = scale;
            o.GetComponent<Renderer>().material = mat;
            if (!collider) Object.Destroy(o.GetComponent<Collider>());
            return o;
        }

        private static void CreateCamera()
        {
            var go = new GameObject("Smooth cinematic chase camera");
            var camera = go.AddComponent<Camera>();
            camera.fieldOfView = 64f;
            camera.nearClipPlane = 0.08f;
            camera.farClipPlane = 1000f;
            go.AddComponent<AudioListener>();
            var follow = go.AddComponent<ChaseCamera>();
            var target = GameObject.Find("RedX GT - player car");
            follow.SetTarget(target.transform);
            go.transform.position = target.transform.position + new Vector3(0f, 4.2f, -8.8f);
        }
    }
}