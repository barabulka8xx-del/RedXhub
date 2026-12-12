using UnityEngine;

namespace RedX
{
    public sealed class ChaseCamera : MonoBehaviour
    {
        [SerializeField] private float distance = 8.6f;
        [SerializeField] private float height = 3.6f;
        [SerializeField] private float positionSmooth = 5.5f;
        [SerializeField] private float rotationSmooth = 5f;
        [SerializeField] private float lookAhead = 4.2f;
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
            Vector3 velocity = targetBody != null ? targetBody.velocity : Vector3.zero;
            Vector3 forward = velocity.sqrMagnitude > 9f
                ? Vector3.Slerp(target.forward, velocity.normalized, 0.35f)
                : target.forward;

            Vector3 focus = target.position + forward * lookAhead + Vector3.up * 0.75f;
            Vector3 desired = target.position - forward * distance + Vector3.up * height;
            Vector3 ray = desired - focus;
            if (Physics.SphereCast(focus, 0.28f, ray.normalized, out RaycastHit hit, ray.magnitude, ~(1 << 2), QueryTriggerInteraction.Ignore))
                desired = focus + ray.normalized * Mathf.Max(1.2f, hit.distance - 0.18f);

            float smooth = 1f - Mathf.Exp(-positionSmooth * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, smooth);
            Quaternion rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 1f - Mathf.Exp(-rotationSmooth * Time.deltaTime));
        }
    }
}