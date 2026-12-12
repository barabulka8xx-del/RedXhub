using UnityEngine;

namespace RedX
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [SerializeField] private float engineTorque = 4200f;
        [SerializeField] private float maxSteerAngle = 30f;
        [SerializeField] private float brakeTorque = 4200f;
        [SerializeField] private float maxSpeedKph = 190f;
        [SerializeField] private float downforce = 45f;

        private Rigidbody body;
        private WheelCollider[] wheels;
        private float throttle;
        private float steering;
        private bool braking;

        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            wheels = GetComponentsInChildren<WheelCollider>();
        }

        public void Configure(float torque, float steer, float brake)
        {
            engineTorque = torque;
            maxSteerAngle = steer;
            brakeTorque = brake;
        }

        public void SetMobileInput(float drive, float turn, bool brake)
        {
            throttle = Mathf.Clamp(drive, -1f, 1f);
            steering = Mathf.Clamp(turn, -1f, 1f);
            braking = brake;
        }

        private void Update()
        {
            if (!Application.isMobilePlatform)
            {
                throttle = Input.GetAxisRaw("Vertical");
                steering = Input.GetAxisRaw("Horizontal");
                braking = Input.GetKey(KeyCode.Space);
            }

            SyncWheelMeshes();
        }

        private void FixedUpdate()
        {
            if (body == null || wheels == null || wheels.Length == 0) return;

            float speed = body.velocity.magnitude;
            float motor = speed * 3.6f >= maxSpeedKph && throttle > 0f ? 0f : throttle * engineTorque;

            foreach (WheelCollider wheel in wheels)
            {
                bool front = wheel.transform.localPosition.z > 0f;
                wheel.steerAngle = front ? steering * maxSteerAngle : 0f;
                wheel.motorTorque = front ? 0f : motor * 0.5f;
                wheel.brakeTorque = braking ? brakeTorque : 0f;
            }

            body.AddForce(-transform.up * (downforce * speed * speed), ForceMode.Force);
        }

        private void SyncWheelMeshes()
        {
            if (wheels == null) return;
            foreach (WheelCollider wheel in wheels)
            {
                Transform visual = wheel.transform.Find("WheelVisual");
                if (visual == null) continue;
                wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
                visual.position = position;
                visual.rotation = rotation;
            }
        }
    }
}