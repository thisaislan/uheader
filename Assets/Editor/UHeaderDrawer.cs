using UnityEditor;
using UnityEngine;

namespace Thisaislan.UHeader.Editor
{
    [CustomPropertyDrawer(typeof(UHeaderAttribute))]
    public sealed class UHeaderDrawer : DecoratorDrawer
    {
        // Cached until the registry changes, so GUI events don't rebuild them.
        private UHeaderStyle _resolved;
        private GUIStyle _titleStyle;
        private GUIStyle _subtitleStyle;
        private int _registryVersion = -1;

        private UHeaderStyle Resolve()
        {
            if (_resolved == null || _registryVersion != UHeaderRegistry.Version)
            {
                _resolved = UHeaderResolver.Resolve((UHeaderAttribute)attribute);
                _registryVersion = UHeaderRegistry.Version;
                _titleStyle = null;
                _subtitleStyle = null;
            }
            return _resolved;
        }

        public override float GetHeight()
        {
            var attr = (UHeaderAttribute)attribute;
            var s = Resolve();
            float total = s.SpaceBefore + s.Height + s.SpaceAfter;
            if (!string.IsNullOrEmpty(attr.Subtitle))
                total += s.FontSize * 1.2f;
            return total;
        }

        public override void OnGUI(Rect position)
        {
            var attr = (UHeaderAttribute)attribute;
            var s = Resolve();

            string text = s.Uppercase ? attr.Text.ToUpperInvariant() : attr.Text;
            if (!string.IsNullOrEmpty(s.Icon))
                text = s.Icon + "  " + text;

            var style = _titleStyle ??= BuildStyle(s);
            var mainRect = new Rect(position.x, position.y + s.SpaceBefore, position.width, s.Height);

            switch (s.DrawStyle)
            {
                case UHeaderDrawStyle.Centered:       DrawCentered(mainRect, s, style, text); break;
                case UHeaderDrawStyle.Banner:         DrawBanner(mainRect, s, style, text, outlined: false); break;
                case UHeaderDrawStyle.BannerOutlined: DrawBanner(mainRect, s, style, text, outlined: true); break;
                case UHeaderDrawStyle.Split:          DrawSplit(mainRect, s, style, text); break;
                case UHeaderDrawStyle.Accent:         DrawAccent(mainRect, s, style, text); break;
                case UHeaderDrawStyle.Underlined:     DrawUnderlined(mainRect, s, style, text); break;
                case UHeaderDrawStyle.Boxed:          DrawBoxed(mainRect, s, style, text); break;
                case UHeaderDrawStyle.Subtle:         DrawSubtle(mainRect, s, style, text); break;
                case UHeaderDrawStyle.Fancy:          DrawFancy(mainRect, s, style, text); break;
                case UHeaderDrawStyle.Simple:
                default:                              DrawSimple(mainRect, s, style, text); break;
            }

            if (!string.IsNullOrEmpty(attr.Subtitle))
            {
                var subRect = new Rect(position.x, mainRect.yMax, position.width, s.FontSize * 1.2f);
                DrawSubtitle(subRect, s, attr.Subtitle);
            }
        }

        private static GUIStyle BuildStyle(UHeaderStyle s)
        {
            var style = new GUIStyle
            {
                // Unity drops the bold weight from FontStyle.BoldAndItalic, so slant the bold font.
                font = s.Bold && s.Italic ? EditorStyles.boldFont : EditorStyles.boldLabel.font,
                fontSize = Mathf.Max(8, (int)s.FontSize),
                fontStyle = s.Italic ? FontStyle.Italic : s.Bold ? FontStyle.Bold : FontStyle.Normal,
                richText = false,
                wordWrap = false,
                clipping = TextClipping.Clip,
                alignment = MapAlign(s.Align),
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0),
            };
            style.normal.textColor = s.TextColor;
            return style;
        }

        private static TextAnchor MapAlign(UHeaderAlign a)
        {
            switch (a)
            {
                case UHeaderAlign.Center: return TextAnchor.MiddleCenter;
                case UHeaderAlign.Right:  return TextAnchor.MiddleRight;
                default:                  return TextAnchor.MiddleLeft;
            }
        }

        private static void DrawSimple(Rect r, UHeaderStyle s, GUIStyle style, string text)
            => GUI.Label(r, text, style);

        private static void DrawCentered(Rect r, UHeaderStyle s, GUIStyle style, string text)
        {
            var line = new Color(s.TextColor.r, s.TextColor.g, s.TextColor.b, 0.35f);
            float y = r.y + r.height * 0.5f;

            var content = new GUIContent(text);
            float textW = style.CalcSize(content).x;
            float textX = r.x + (r.width - textW) * 0.5f;

            float leftEnd = textX - 10f;
            if (leftEnd > r.x)
                EditorGUI.DrawRect(new Rect(r.x, y, leftEnd - r.x, 1f), line);

            float rightStart = textX + textW + 10f;
            if (rightStart < r.xMax)
                EditorGUI.DrawRect(new Rect(rightStart, y, r.xMax - rightStart, 1f), line);

            // The resolver forces Center alignment for this draw style.
            GUI.Label(r, text, style);
        }

        private static void DrawBanner(Rect r, UHeaderStyle s, GUIStyle style, string text, bool outlined)
        {
            EditorGUI.DrawRect(r, s.Background);
            if (outlined && s.BorderWidth > 0f)
            {
                float b = s.BorderWidth;
                EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, b), s.BorderColor);
                EditorGUI.DrawRect(new Rect(r.x, r.yMax - b, r.width, b), s.BorderColor);
                EditorGUI.DrawRect(new Rect(r.x, r.y, b, r.height), s.BorderColor);
                EditorGUI.DrawRect(new Rect(r.xMax - b, r.y, b, r.height), s.BorderColor);
            }
            var padded = new Rect(r.x + s.Padding, r.y, r.width - s.Padding * 2f, r.height);
            GUI.Label(padded, text, style);
        }

        private static void DrawSplit(Rect r, UHeaderStyle s, GUIStyle style, string text)
        {
            float textW = style.CalcSize(new GUIContent(text)).x;
            var textRect = new Rect(r.x, r.y, Mathf.Min(textW + 4f, r.width), r.height);
            GUI.Label(textRect, text, style);

            float lineStart = textRect.xMax + 6f;
            if (lineStart < r.xMax)
            {
                float y = r.y + r.height * 0.5f;
                var line = new Color(s.TextColor.r, s.TextColor.g, s.TextColor.b, 0.35f);
                EditorGUI.DrawRect(new Rect(lineStart, y, r.xMax - lineStart, 1f), line);
            }
        }

        private static void DrawAccent(Rect r, UHeaderStyle s, GUIStyle style, string text)
        {
            const float barW = 3f;
            EditorGUI.DrawRect(new Rect(r.x, r.y, barW, r.height), s.TextColor);
            float textX = r.x + barW + s.Padding;
            GUI.Label(new Rect(textX, r.y, r.xMax - textX, r.height), text, style);
        }

        private static void DrawUnderlined(Rect r, UHeaderStyle s, GUIStyle style, string text)
        {
            const float h = 1f;
            GUI.Label(new Rect(r.x, r.y, r.width, r.height - h - 2f), text, style);
            var line = new Color(s.TextColor.r, s.TextColor.g, s.TextColor.b, 0.55f);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - h, r.width, h), line);
        }

        private static void DrawBoxed(Rect r, UHeaderStyle s, GUIStyle style, string text)
        {
            float b = s.BorderWidth > 0f ? s.BorderWidth : 1f;
            EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, b), s.BorderColor);
            EditorGUI.DrawRect(new Rect(r.x, r.yMax - b, r.width, b), s.BorderColor);
            EditorGUI.DrawRect(new Rect(r.x, r.y, b, r.height), s.BorderColor);
            EditorGUI.DrawRect(new Rect(r.xMax - b, r.y, b, r.height), s.BorderColor);
            var padded = new Rect(r.x + s.Padding, r.y, r.width - s.Padding * 2f, r.height);
            GUI.Label(padded, text, style);
        }

        private static void DrawSubtle(Rect r, UHeaderStyle s, GUIStyle style, string text)
        {
            var muted = new Color(s.TextColor.r, s.TextColor.g, s.TextColor.b, 0.7f);
            var prev = style.normal.textColor;
            style.normal.textColor = muted;
            GUI.Label(r, text, style);
            style.normal.textColor = prev;
        }

        private static void DrawFancy(Rect r, UHeaderStyle s, GUIStyle style, string text)
            => GUI.Label(r, "✦  " + text + "  ✦", style);

        private void DrawSubtitle(Rect r, UHeaderStyle s, string subtitle)
            => GUI.Label(r, subtitle, _subtitleStyle ??= BuildSubtitleStyle(s));

        private static GUIStyle BuildSubtitleStyle(UHeaderStyle s)
        {
            var style = new GUIStyle(EditorStyles.label)
            {
                fontSize = Mathf.Max(8, (int)(s.FontSize * 0.8f)),
                fontStyle = FontStyle.Italic,
                alignment = MapAlign(s.Align),
            };
            style.normal.textColor = new Color(s.TextColor.r, s.TextColor.g, s.TextColor.b, 0.7f);
            return style;
        }
    }
}
