using UnityEngine;

namespace RedX
{
    /// <summary>Multi-touch driving controls: steering and pedals can be held together.</summary>
    public sealed class MobileDrivingHUD : MonoBehaviour
    {
        private VehicleController vehicle;
        private GUIStyle buttonStyle, speedStyle, unitStyle;
        private Rect leftRect, rightRect, gasRect, brakeRect;

        private void Awake() => vehicle = GetComponent<VehicleController>();

        private void Update()
        {
            if (vehicle == null || !Application.isMobilePlatform) return;
            CalculateRects();

            bool left = false, right = false, gas = false, brake = false;
            Touch[] touches = Input.touches;
            for (int i = 0; i < touches.Length; i++)
            {
                Touch touch = touches[i];
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
                Vector2 guiPoint = new Vector2(touch.position.x, Screen.height - touch.position.y);
                if (leftRect.Contains(guiPoint)) left = true;
                if (rightRect.Contains(guiPoint)) right = true;
                if (gasRect.Contains(guiPoint)) gas = true;
                if (brakeRect.Contains(guiPoint)) brake = true;
            }

            float steer = (left ? -1f : 0f) + (right ? 1f : 0f);
            vehicle.SetMobileInput(gas ? 1f : 0f, steer, brake);
        }

        private void OnGUI()
        {
            if (!Application.isMobilePlatform) return;
            EnsureStyles();
            CalculateRects();

            GUI.Box(new Rect(Screen.width * 0.5f - 78f, 22f, 156f, 78f), GUIContent.none);
            GUI.Label(new Rect(Screen.width * 0.5f - 70f, 23f, 140f, 55f),
                vehicle != null ? Mathf.RoundToInt(vehicle.SpeedKph).ToString() : "0", speedStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 45f, 72f, 90f, 20f), "KM/H", unitStyle);

            DrawTouchButton(leftRect, "◀");
            DrawTouchButton(rightRect, "▶");
            DrawTouchButton(gasRect, "GAS");
            DrawTouchButton(brakeRect, "BRAKE / REV");
        }

        private void CalculateRects()
        {
            float w = Mathf.Clamp(Screen.width * 0.17f, 100f, 190f);
            float h = Mathf.Clamp(Screen.height * 0.14f, 72f, 118f);
            float y = Screen.height - h - 26f;
            leftRect = new Rect(24f, y, w, h);
            rightRect = new Rect(36f + w, y, w, h);
            gasRect = new Rect(Screen.width - w - 24f, y - h - 14f, w, h);
            brakeRect = new Rect(Screen.width - w - 24f, y, w, h);
        }

        private void DrawTouchButton(Rect rect, string text)
        {
            // Rendering only. Input is handled independently per finger in Update.
            GUI.Box(rect, text, buttonStyle);
        }

        private void EnsureStyles()
        {
            if (buttonStyle != null) return;
            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(Screen.width * 0.035f, 20f, 34f));
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.textColor = Color.white;
            buttonStyle.active.textColor = new Color(1f, 0.82f, 0.45f);
            speedStyle = new GUIStyle(GUI.skin.label);
            speedStyle.alignment = TextAnchor.MiddleCenter;
            speedStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(Screen.width * 0.065f, 34f, 58f));
            speedStyle.fontStyle = FontStyle.Bold;
            speedStyle.normal.textColor = Color.white;
            unitStyle = new GUIStyle(GUI.skin.label);
            unitStyle.alignment = TextAnchor.MiddleCenter;
            unitStyle.fontSize = 14;
            unitStyle.normal.textColor = new Color(0.75f, 0.82f, 0.88f);
        }
    }
}