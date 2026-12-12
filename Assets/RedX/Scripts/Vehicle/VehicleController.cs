using UnityEngine;

namespace RedX
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleController : MonoBehaviour
    {
        [SerializeField] private float engineForce = 14500f;
        [SerializeField] private float maxSteerAngle = 32f;
        [SerializeField] private float brakeForce = 9000f;
        [SerializeField] private float maxSpeedKph = 190f;
        [SerializeField] private float downforce = 35f;

        private Rigidbody body;
        private float throttle;
        private float steering;
        private bool braking;

        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;

        private void Awake() => body = GetComponent<Rigidbody>();

        public void Configure(float force, float steer, float brake)
        {
            engineForce = force;
            maxSteerAngle = steer;
            brakeForce = brake;
        }

        public void SetMobileInput(float drive, float turn, bool brake)
        {
            throttle = Mathf.Clamp(drive, -1f, 1f);
            steering = Mathf.Clamp(turn, -1f, 1f);
            braking = brake;
        }

        private void Update()
        {
            if (Application.isMobilePlatform)
            {
                if (Input.touchCount == 0) return;
                // On-screen controls are added in the mobile HUD milestone.
            }
            else
            {
                throttle = Input.GetAxisRaw("Vertical");
                steering = Input.GetAxisRaw("Horizontal");
                braking = Input.GetKey(KeyCode.Space);
            }
        }

        private void FixedUpdate()
        {
            if (body == null) return;

            float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
            if (Mathf.Abs(forwardSpeed) < maxSpeedKph / 3.6f || Mathf.Sign(throttle) != Mathf.Sign(forwardSpeed))
                body.AddForce(transform.forward * (throttle * engineForce), ForceMode.Force);

            float speedFactor = Mathf.Clamp01(body.velocity.magnitude / 8f);
            float steer = steering * maxSteerAngle * Mathf.Lerp(1f, 0.45f, speedFactor);
            transform.Rotate(0f, steer * (body.velocity.magnitude / 18f) * Time.fixedDeltaTime, 0f);

            if (braking)
                body.AddForce(-body.velocity.normalized * brakeForce, ForceMode.Force);

            body.AddForce(-transform.up * (downforce * body.velocity.sqrMagnitude), ForceMode.Force);
        }
    }
}