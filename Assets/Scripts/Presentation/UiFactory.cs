using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LaserTrace.Presentation
{
    /// <summary>
    /// Small helpers for building uGUI by code. Used both at runtime (board cells, level buttons) and by the
    /// editor scene builder, so the static screens and the dynamic bits share one look.
    /// </summary>
    public static class UiFactory
    {
        public static Font FallbackFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        public static RectTransform Create(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>Positions a rect with a single anchor point (min == max).</summary>
        public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 anchoredPosition, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPosition;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt, float inset = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
            return rt;
        }

        public static Image AddImage(RectTransform rt, Color color, Sprite sprite = null, bool raycast = false)
        {
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        public static Image Panel(Transform parent, string name, Color color, Vector2 anchor, Vector2 position, Vector2 size)
        {
            RectTransform rt = Place(Create(name, parent), anchor, position, size);
            return AddImage(rt, color);
        }

        public static Text Label(Transform parent, string name, string text, int fontSize, Color color, Font font,
            Vector2 anchor, Vector2 position, Vector2 size, TextAnchor alignment = TextAnchor.MiddleCenter, bool wrap = false)
        {
            RectTransform rt = Place(Create(name, parent), anchor, position, size);
            var label = rt.gameObject.AddComponent<Text>();
            label.font = font != null ? font : FallbackFont();
            label.text = text;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = alignment;
            label.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.supportRichText = false;
            label.raycastTarget = false;
            return label;
        }

        public static void AddGlow(Text label, Color color)
        {
            var shadow = label.gameObject.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = new Vector2(3f, -3f);
        }

        /// <summary>A flat coloured button with a centred label.</summary>
        public static Button MakeButton(Transform parent, string name, string label, Font font, int fontSize, Color background,
            Vector2 anchor, Vector2 position, Vector2 size, out Text labelText)
        {
            RectTransform rt = Place(Create(name, parent), anchor, position, size);
            Image image = AddImage(rt, background, null, true);

            var outline = rt.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 1f, 1f, 0.25f);
            outline.effectDistance = new Vector2(2f, -2f);

            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.75f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            labelText = Label(rt, "Label", label, fontSize, Color.white, font, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            Stretch(labelText.rectTransform);
            return button;
        }

        /// <summary>Replaces a button's click handler. Null-safe so scenes built before a button existed keep working.</summary>
        public static void SetOnClick(Button button, UnityAction action)
        {
            if (button == null) return;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(SoundPlayer.PlayClick); // every button clicks
            if (action != null) button.onClick.AddListener(action);
        }

        public static void DestroyChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform child = parent.GetChild(i);
                child.SetParent(null, false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
        }

        /// <summary>Fills <paramref name="parent"/> with a centred row of 0-3 stars (filled ones lit).</summary>
        public static void BuildStars(RectTransform parent, int earned, float starSize, float spacing, int total = 3)
        {
            DestroyChildren(parent);
            float width = total * starSize + (total - 1) * spacing;
            for (int i = 0; i < total; i++)
            {
                RectTransform rt = Place(Create("Star" + i, parent), new Vector2(0.5f, 0.5f),
                    new Vector2(-width / 2f + starSize / 2f + i * (starSize + spacing), 0f), new Vector2(starSize, starSize));
                AddImage(rt, i < earned ? Theme.Yellow : new Color(0.25f, 0.28f, 0.36f, 1f), ProceduralSprites.Star);
            }
        }
    }
}
