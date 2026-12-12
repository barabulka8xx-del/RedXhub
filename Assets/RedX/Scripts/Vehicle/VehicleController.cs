using UnityEngine;

namespace RedX
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Header("Powertrain")]
        [SerializeField] private float engineTorque = 18500f;
        [SerializeField] private float reverseTorque = 7800f;
        [SerializeField] private float maxSpeedKph = 190f;
        [SerializeField] private float maxReverseSpeedKph = 28f;
        [SerializeField] private float brakeTorque = 10500f;

        [Header("Handling")]
        [SerializeField] private float maxSteerAngle = 30f;
        [SerializeField] private float highSpeedSteerMultiplier = 0.48f;
        [SerializeField] private float downforce = 12f;
        [SerializeField] private float frontAntiRoll = 6200f;
        [SerializeField] private float rearAntiRoll = 5200f;
        [SerializeField] private float reverseEngageSpeed = 0.35f;

        private Rigidbody body;
        private WheelCollider[] wheels;
        private float throttle;
        private float steering;
        private bool brakeRequested;

        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
        public float SignedSpeedKph => body == null ? 0f : Vector3.Dot(body.velocity, transform.forward) * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            wheels = GetComponentsInChildren<WheelCollider>(true);
            body.maxAngularVelocity = 7f;
            body.solverIterations = Mathf.Max(body.solverIterations, 12);
            body.solverVelocityIterations = Mathf.Max(body.solverVelocityIterations, 8);

            // Extra vehicle substeps improve suspension and tyre stability at speed.
            foreach (WheelCollider wheel in wheels)
                wheel.ConfigureVehicleSubsteps(5f, 12, 15);
        }

        public void Configure(float torque, float steer, float brake)
        {
            engineTorque = Mathf.Max(0f, torque);
            maxSteerAngle = Mathf.Clamp(steer, 5f, 45f);
            brakeTorque = Mathf.Max(0f, brake);
        }

        public void SetMobileInput(float drive, float turn, bool brake)
        {
            throttle = Mathf.Clamp(drive, -1f, 1f);
            steering = Mathf.Clamp(turn, -1f, 1f);
            brakeRequested = brake;
        }

        private void Update()
        {
            if (!Application.isMobilePlatform)
            {
                throttle = Input.GetAxisRaw("Vertical");
                steering = Input.GetAxisRaw("Horizontal");
                brakeRequested = Input.GetKey(KeyCode.Space);
            }

            SyncWheelMeshes();
        }

        private void FixedUpdate()
        {
            if (body == null || wheels == null || wheels.Length == 0) return;

            float speedKph = body.velocity.magnitude * 3.6f;
            float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
            // The brake pedal only changes to reverse after the car has almost stopped.
            bool selectingReverse = brakeRequested &&
                Mathf.Abs(forwardSpeed) <= reverseEngageSpeed && throttle < 0.1f;

            float steerFade = Mathf.Lerp(1f, highSpeedSteerMultiplier,
                Mathf.InverseLerp(35f, 170f, speedKph));
            float steerAngle = steering * maxSteerAngle * steerFade;

            float driveTorque = 0f;
            float serviceBrake = 0f;
            if (selectingReverse)
            {
                if (-forwardSpeed * 3.6f < maxReverseSpeedKph)
                    driveTorque = -reverseTorque;
                else
                    serviceBrake = brakeTorque;
            }
            else if (brakeRequested)
            {
                serviceBrake = brakeTorque;
            }
            else if (throttle > 0f && forwardSpeed * 3.6f < maxSpeedKph)
            {
                float torqueFade = 1f - 0.38f * Mathf.InverseLerp(90f, maxSpeedKph, speedKph);
                driveTorque = throttle * engineTorque * torqueFade;
            }
            else if (throttle > 0f && forwardSpeed * 3.6f >= maxSpeedKph)
            {
                // A mild speed governor also controls downhill overspeed instead of only cutting torque.
                serviceBrake = brakeTorque * 0.16f;
            }

            // Gentle traction limiting prevents a spinning rear axle from receiving full torque.
            float rearSlip = 0f;
            int rearGrounded = 0;
            foreach (WheelCollider wheel in wheels)
            {
                if (wheel.transform.localPosition.z > 0f) continue;
                if (wheel.GetGroundHit(out WheelHit hit))
                {
                    rearSlip = Mathf.Max(rearSlip, Mathf.Abs(hit.forwardSlip));
                    rearGrounded++;
                }
            }
            if (rearGrounded > 0)
                driveTorque *= Mathf.Lerp(1f, 0.42f, Mathf.InverseLerp(0.32f, 1.05f, rearSlip));

            foreach (WheelCollider wheel in wheels)
            {
                bool front = wheel.transform.localPosition.z > 0f;
                wheel.steerAngle = front ? steerAngle : 0f;
                wheel.motorTorque = front ? 0f : driveTorque * 0.5f;
                wheel.brakeTorque = serviceBrake;
            }

            ApplyAntiRoll(true, frontAntiRoll);
            ApplyAntiRoll(false, rearAntiRoll);

            float aeroForce = Mathf.Min(downforce * body.velocity.sqrMagnitude, 9500f);
            body.AddForce(-transform.up * aeroForce, ForceMode.Force);
        }

        private void ApplyAntiRoll(bool frontAxle, float antiRoll)
        {
            WheelCollider left = null;
            WheelCollider right = null;
            foreach (WheelCollider wheel in wheels)
            {
                bool isFront = wheel.transform.localPosition.z > 0f;
                if (isFront != frontAxle) continue;
                if (wheel.transform.localPosition.x < 0f) left = wheel;
                else right = wheel;
            }
            if (left == null || right == null) return;

            WheelHit hit;
            float leftTravel = 1f;
            float rightTravel = 1f;
            bool leftGrounded = left.GetGroundHit(out hit);
            if (leftGrounded && left.suspensionDistance > 0.001f)
                leftTravel = (-left.transform.InverseTransformPoint(hit.point).y - left.radius) / left.suspensionDistance;
            bool rightGrounded = right.GetGroundHit(out hit);
            if (rightGrounded && right.suspensionDistance > 0.001f)
                rightTravel = (-right.transform.InverseTransformPoint(hit.point).y - right.radius) / right.suspensionDistance;

            float force = (leftTravel - rightTravel) * antiRoll;
            if (leftGrounded)
                body.AddForceAtPosition(left.transform.up * -force, left.transform.position);
            if (rightGrounded)
                body.AddForceAtPosition(right.transform.up * force, right.transform.position);
        }

        private void SyncWheelMeshes()
        {
            if (wheels == null) return;
            foreach (WheelCollider wheel in wheels)
            {
                Transform visual = wheel.transform.Find("WheelVisual");
                if (visual == null) continue;
                wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
                visual.SetPositionAndRotation(position, rotation);
            }
        }

        private void OnDisable()
        {
            throttle = 0f;
            steering = 0f;
            brakeRequested = false;
            if (wheels == null) return;
            foreach (WheelCollider wheel in wheels)
            {
                wheel.motorTorque = 0f;
                wheel.brakeTorque = 0f;
                wheel.steerAngle = 0f;
            }
        }
    }
}