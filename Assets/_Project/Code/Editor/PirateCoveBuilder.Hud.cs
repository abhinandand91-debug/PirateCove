using PirateCove.Game;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace PirateCove.Editor
{
    // The flat part of the screen: balance, win, bet, messages and the chest win banner
    public static partial class PirateCoveBuilder
    {
        private static readonly Color PanelColour = new Color(0.10f, 0.045f, 0.02f, 1f);
        private static readonly Color Gold = new Color(1f, 0.77f, 0.30f);
        private static readonly Color Cream = new Color(1f, 0.94f, 0.81f);

        private static HudView BuildHud(Transform parent, Camera camera, TweenRunner tweens)
        {
            var canvas = AddGroup(parent, "Hud_canvas").gameObject.AddComponent<Canvas>();
            // Adding a canvas swaps the plain transform for a RectTransform, so take it afterwards
            Transform holder = canvas.transform;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            var scaler = holder.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0f;
            holder.gameObject.AddComponent<GraphicRaycaster>();

            TMP_Text balance = AddReadout(holder, "Balance", "BALANCE", -740f, 330f);
            TMP_Text win = AddReadout(holder, "Win", "WIN", -60f, 380f);
            win.color = Gold;
            TMP_Text bet = AddReadout(holder, "Bet", "TOTAL BET", 440f, 230f);
            Button down = AddRoundButton(holder, "BetDown_btn", "-", 278f);
            Button up = AddRoundButton(holder, "BetUp_btn", "+", 602f);
            TMP_Text message = AddText(holder, "Message_txt", string.Empty, 30f, Cream, new Vector2(-60f, 138f), new Vector2(900f, 44f));

            var hud = holder.gameObject.AddComponent<HudView>();
            hud.Setup(balance, win, bet, message, down, up);
            BuildBanner(holder, hud, tweens);
            return hud;
        }

        private static void BuildBanner(Transform parent, HudView hud, TweenRunner tweens)
        {
            Image panel = AddPanel(parent, "ChestBanner_panel", new Vector2(0f, 965f), new Vector2(800f, 200f));
            var group = panel.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            AddText(panel.transform, "Title_txt", "TREASURE!", 62f, Gold, new Vector2(0f, 146f), new Vector2(880f, 90f));
            TMP_Text amount = AddText(panel.transform, "Amount_txt", "0", 84f, Cream, new Vector2(0f, 62f), new Vector2(880f, 110f));
            hud.SetupBanner(group, amount, tweens);
        }

        private static TMP_Text AddReadout(Transform parent, string name, string caption, float left, float width)
        {
            Image panel = AddPanel(parent, name + "_panel", new Vector2(left, 60f), new Vector2(width, 96f));
            AddText(panel.transform, "Caption_txt", caption, 22f, Gold, new Vector2(0f, 72f), new Vector2(width, 28f));
            return AddText(panel.transform, "Value_txt", "0", 44f, Cream, new Vector2(0f, 34f), new Vector2(width - 20f, 54f));
        }

        private static Button AddRoundButton(Transform parent, string name, string label, float left)
        {
            Image image = AddPanel(parent, name, new Vector2(left, 60f), new Vector2(74f, 74f));
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colours = button.colors;
            colours.disabledColor = new Color(0.55f, 0.55f, 0.55f, 1f);
            button.colors = colours;
            AddText(image.transform, "Label_txt", label, 50f, Gold, new Vector2(0f, 38f), new Vector2(74f, 74f));
            return button;
        }

        private static Image AddPanel(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var image = AddRect(parent, name, position, size).gameObject.AddComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 0.35f;
            image.color = PanelColour;
            image.raycastTarget = false;
            var edge = image.gameObject.AddComponent<Outline>();
            edge.effectColor = new Color(Gold.r, Gold.g, Gold.b, 0.85f);
            edge.effectDistance = new Vector2(2.5f, 2.5f);
            return image;
        }

        private static TMP_Text AddText(Transform parent, string name, string content, float size, Color colour, Vector2 position, Vector2 area)
        {
            var text = AddRect(parent, name, position, area).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.color = colour;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        // Positions are measured from the middle of the parent's bottom edge
        private static RectTransform AddRect(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }
    }
}
