using UnityEngine;

namespace RedX
{
    /// <summary>Touch controls and compact speed display for Android.</summary>
    public sealed class MobileDrivingHUD : MonoBehaviour
    {
        private VehicleController vehicle;
        private bool left, right, accelerate, brake;
        private GUIStyle buttonStyle, speedStyle, unitStyle;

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
            EnsureStyles();

            float w = Mathf.Clamp(Screen.width * 0.17f, 100f, 190f);
            float h = Mathf.Clamp(Screen.height * 0.14f, 72f, 118f);
            float y = Screen.height - h - 26f;

            GUI.Box(new Rect(Screen.width * 0.5f - 78f, 22f, 156f, 78f), GUIContent.none);
            GUI.Label(new Rect(Screen.width * 0.5f - 70f, 23f, 140f, 55f),
                vehicle != null ? Mathf.RoundToInt(vehicle.SpeedKph).ToString() : "0", speedStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 45f, 72f, 90f, 20f), "KM/H", unitStyle);

            left = GUI.RepeatButton(new Rect(24f, y, w, h), "◀", buttonStyle);
            right = GUI.RepeatButton(new Rect(36f + w, y, w, h), "▶", buttonStyle);
            accelerate = GUI.RepeatButton(new Rect(Screen.width - w - 24f, y - h - 14f, w, h), "GAS", buttonStyle);
            brake = GUI.RepeatButton(new Rect(Screen.width - w - 24f, y, w, h), "BRAKE", buttonStyle);
        }

        private void EnsureStyles()
        {
            if (buttonStyle != null) return;
            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(Screen.width * 0.035f, 20f, 34f));
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.textColor = Color.white;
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