using UnityEngine;

namespace RedX
{
    /// <summary>Safe-area aware multi-touch driving HUD for phones and tablets.</summary>
    public sealed class MobileDrivingHUD : MonoBehaviour
    {
        private VehicleController vehicle;
        private GUIStyle buttonStyle, pressedButtonStyle, speedPanelStyle, speedStyle, unitStyle, gearStyle;
        private Rect leftRect, rightRect, gasRect, brakeRect;
        private bool leftHeld, rightHeld, gasHeld, brakeHeld;

        private void Awake() => vehicle = GetComponent<VehicleController>();

        private void Update()
        {
            if (vehicle == null || !Application.isMobilePlatform) return;
            CalculateRects();

            leftHeld = rightHeld = gasHeld = brakeHeld = false;
            Touch[] touches = Input.touches;
            for (int i = 0; i < touches.Length; i++)
            {
                Touch touch = touches[i];
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
                Vector2 guiPoint = new Vector2(touch.position.x, Screen.height - touch.position.y);
                if (leftRect.Contains(guiPoint)) leftHeld = true;
                if (rightRect.Contains(guiPoint)) rightHeld = true;
                if (gasRect.Contains(guiPoint)) gasHeld = true;
                if (brakeRect.Contains(guiPoint)) brakeHeld = true;
            }

            float steer = (leftHeld ? -1f : 0f) + (rightHeld ? 1f : 0f);
            vehicle.SetMobileInput(gasHeld ? 1f : 0f, steer, brakeHeld);
        }

        private void OnGUI()
        {
            if (!Application.isMobilePlatform) return;
            EnsureStyles();
            CalculateRects();

            float center = Screen.width * 0.5f;
            Rect panel = new Rect(center - 88f, 20f, 176f, 88f);
            GUI.Box(panel, GUIContent.none, speedPanelStyle);
            GUI.Label(new Rect(panel.x + 6f, panel.y + 4f, panel.width - 12f, 58f),
                vehicle != null ? Mathf.RoundToInt(vehicle.SpeedKph).ToString() : "0", speedStyle);
            GUI.Label(new Rect(panel.x + 12f, panel.y + 59f, panel.width - 24f, 22f), "KM/H", unitStyle);
            string gear = vehicle != null && vehicle.SignedSpeedKph < -1f ? "R" : "D";
            GUI.Label(new Rect(panel.x + 12f, panel.y + 7f, 26f, 28f), gear, gearStyle);

            DrawTouchButton(leftRect, "◀", leftHeld);
            DrawTouchButton(rightRect, "▶", rightHeld);
            DrawTouchButton(gasRect, "ACCEL", gasHeld);
            DrawTouchButton(brakeRect, "BRAKE", brakeHeld);
        }

        private void CalculateRects()
        {
            Rect safe = Screen.safeArea;
            float left = safe.xMin + 22f;
            float right = Screen.width - safe.xMax + 22f;
            float bottom = Screen.height - safe.yMax + 22f;
            float w = Mathf.Clamp(Screen.width * 0.16f, 104f, 184f);
            float h = Mathf.Clamp(Screen.height * 0.115f, 76f, 112f);
            float y = Screen.height - bottom - h;
            leftRect = new Rect(left, y, w, h);
            rightRect = new Rect(left + w + 12f, y, w, h);
            gasRect = new Rect(Screen.width - right - w, y - h - 12f, w, h);
            brakeRect = new Rect(Screen.width - right - w, y, w, h);
        }

        private void DrawTouchButton(Rect rect, string text, bool held)
        {
            GUI.Box(rect, text, held ? pressedButtonStyle : buttonStyle);
        }

        private void EnsureStyles()
        {
            if (buttonStyle != null) return;

            Texture2D normal = SolidTexture(new Color(0.035f, 0.055f, 0.075f, 0.72f));
            Texture2D pressed = SolidTexture(new Color(0.12f, 0.32f, 0.43f, 0.92f));
            Texture2D panel = SolidTexture(new Color(0.018f, 0.028f, 0.04f, 0.78f));

            buttonStyle = new GUIStyle(GUI.skin.box);
            buttonStyle.alignment = TextAnchor.MiddleCenter;
            buttonStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(Screen.width * 0.031f, 18f, 30f));
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.normal.background = normal;
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.border = new RectOffset(12, 12, 12, 12);
            buttonStyle.padding = new RectOffset(8, 8, 6, 6);

            pressedButtonStyle = new GUIStyle(buttonStyle);
            pressedButtonStyle.normal.background = pressed;
            pressedButtonStyle.normal.textColor = new Color(1f, 0.91f, 0.68f);

            speedPanelStyle = new GUIStyle(GUI.skin.box);
            speedPanelStyle.normal.background = panel;
            speedPanelStyle.border = new RectOffset(12, 12, 12, 12);

            speedStyle = new GUIStyle(GUI.skin.label);
            speedStyle.alignment = TextAnchor.MiddleCenter;
            speedStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(Screen.width * 0.061f, 32f, 54f));
            speedStyle.fontStyle = FontStyle.Bold;
            speedStyle.normal.textColor = Color.white;

            unitStyle = new GUIStyle(GUI.skin.label);
            unitStyle.alignment = TextAnchor.MiddleCenter;
            unitStyle.fontSize = 13;
            unitStyle.fontStyle = FontStyle.Bold;
            unitStyle.normal.textColor = new Color(0.68f, 0.79f, 0.85f);

            gearStyle = new GUIStyle(GUI.skin.label);
            gearStyle.alignment = TextAnchor.MiddleCenter;
            gearStyle.fontSize = 18;
            gearStyle.fontStyle = FontStyle.Bold;
            gearStyle.normal.textColor = new Color(0.48f, 0.84f, 1f);
        }

        private static Texture2D SolidTexture(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.name = "RedX HUD tint";
            texture.hideFlags = HideFlags.HideAndDontSave;
            texture.SetPixel(0, 0, color);
            texture.Apply(false, true);
            return texture;
        }

        private void OnDisable()
        {
            if (vehicle != null) vehicle.SetMobileInput(0f, 0f, false);
        }
    }
}