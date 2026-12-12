using UnityEngine;

namespace RedX
{
    public sealed class ChaseCamera : MonoBehaviour
    {
        [SerializeField] private float distance = 7.5f;
        [SerializeField] private float height = 3.2f;
        [SerializeField] private float positionSmooth = 7f;
        [SerializeField] private float rotationSmooth = 6f;
        private Transform target;

        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desiredPosition = target.position - target.forward * distance + Vector3.up * height;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, positionSmooth * Time.deltaTime);
            Quaternion desiredRotation = Quaternion.LookRotation(target.position + target.forward * 3f + Vector3.up - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
        }
    }
}