using UnityEngine;

namespace RedX
{
    /// <summary>Stable chase camera that keeps the car's heading while reversing or sliding.</summary>
    public sealed class ChaseCamera : MonoBehaviour
    {
        [SerializeField] private float distance = 8.6f;
        [SerializeField] private float height = 3.6f;
        [SerializeField] private float positionSmooth = 5.5f;
        [SerializeField] private float rotationSmooth = 5f;
        [SerializeField] private float lookAhead = 4.2f;
        [SerializeField] private float collisionRadius = 0.28f;
        private Transform target;
        private Rigidbody targetBody;

        public void SetTarget(Transform value)
        {
            target = value;
            targetBody = value != null ? value.GetComponent<Rigidbody>() : null;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 forward = target.forward;
            if (targetBody != null && targetBody.velocity.sqrMagnitude > 9f)
            {
                Vector3 travelDirection = targetBody.velocity.normalized;
                // Never let reverse velocity turn the camera around to face the front of the car.
                if (Vector3.Dot(travelDirection, target.forward) < 0f)
                    travelDirection = -travelDirection;
                forward = Vector3.Slerp(target.forward, travelDirection, 0.22f).normalized;
            }

            Vector3 focus = target.position + forward * lookAhead + Vector3.up * 0.75f;
            Vector3 desired = target.position - forward * distance + Vector3.up * height;
            Vector3 ray = desired - focus;
            float rayLength = ray.magnitude;
            if (rayLength > 0.001f &&
                Physics.SphereCast(focus, collisionRadius, ray / rayLength, out RaycastHit hit,
                    rayLength, ~(1 << 2), QueryTriggerInteraction.Ignore))
            {
                desired = focus + ray / rayLength * Mathf.Max(1.2f, hit.distance - 0.18f);
            }

            float positionBlend = 1f - Mathf.Exp(-positionSmooth * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, positionBlend);
            Quaternion rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
            float rotationBlend = 1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationBlend);
        }
    }
}