using UnityEngine;

namespace RedX
{
    /// <summary>Simple touch HUD for the first Android driving test.</summary>
    public sealed class MobileDrivingHUD : MonoBehaviour
    {
        private VehicleController vehicle;
        private bool left;
        private bool right;
        private bool accelerate;
        private bool brake;

        private void Awake() => vehicle = GetComponent<VehicleController>();

        private void Update()
        {
            if (vehicle == null || !Application.isMobilePlatform) return;
            float steer = (left ? -1f : 0f) + (right ? 1f : 0f);
            vehicle.SetMobileInput(accelerate ? 1f : 0f, steer, brake);
        }

        private void OnGUI()
        {
            if (!Application.isMobilePlatform) return;

            float w = Mathf.Clamp(Screen.width * 0.17f, 100f, 190f);
            float h = Mathf.Clamp(Screen.height * 0.15f, 72f, 120f);
            float y = Screen.height - h - 24f;

            left = GUI.RepeatButton(new Rect(24f, y, w, h), "LEFT");
            right = GUI.RepeatButton(new Rect(36f + w, y, w, h), "RIGHT");
            accelerate = GUI.RepeatButton(new Rect(Screen.width - w - 24f, y - h - 16f, w, h), "GAS");
            brake = GUI.RepeatButton(new Rect(Screen.width - w - 24f, y, w, h), "BRAKE");
        }
    }
}