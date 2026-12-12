using UnityEngine;

namespace RedX
{
    /// <summary>Shared centreline used by road, terrain and roadside placement.</summary>
    public static class RedXRoadPath
    {
        public static float CenterX(float z)
        {
            return 105f * Mathf.Sin(z / 1450f) + 32f * Mathf.Sin(z / 470f);
        }

        public static Vector3 Forward(float z)
        {
            float dx = (CenterX(z + 1f) - CenterX(z - 1f)) * 0.5f;
            return new Vector3(dx, 0f, 1f).normalized;
        }

        public static Vector3 Right(float z)
        {
            return Vector3.Cross(Vector3.up, Forward(z)).normalized;
        }

        public static Vector3 Offset(float z, float side, float lateral, float height = 0f)
        {
            return new Vector3(CenterX(z), height, z) + Right(z) * (side * lateral);
        }
    }
}