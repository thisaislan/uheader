using UnityEngine;

namespace Thisaislan.UHeader
{
    /// <summary>Three-layer merge: registry style -> inline overrides -> draw-style defaults.</summary>
    public static class UHeaderResolver
    {
        public static UHeaderStyle Resolve(UHeaderAttribute attr)
        {
            var s = UHeaderRegistry.GetOrDefault(attr.Style);

            if (attr.ColorHex != null) s = s with { TextColor = ParseColor(attr.ColorHex, s.TextColor) };
            if (attr.BackgroundHex != null) s = s with { Background = ParseColor(attr.BackgroundHex, s.Background) };
            if (attr.BorderHex != null) s = s with { BorderColor = ParseColor(attr.BorderHex, s.BorderColor) };
            if (attr.Icon != null) s = s with { Icon = attr.Icon };

            if (attr.FontSize >= 0f) s = s with { FontSize = attr.FontSize };
            if (attr.Height >= 0f) s = s with { Height = attr.Height };
            if (attr.Padding >= 0f) s = s with { Padding = attr.Padding };
            if (attr.BorderWidth >= 0f) s = s with { BorderWidth = attr.BorderWidth };
            if (attr.SpaceBefore >= 0f) s = s with { SpaceBefore = attr.SpaceBefore };
            if (attr.SpaceAfter >= 0f) s = s with { SpaceAfter = attr.SpaceAfter };

            if (attr.Align != UHeaderAlign.Inherit) s = s with { Align = attr.Align };

            return ApplyDrawStyleDefaults(s);
        }

        private static UHeaderStyle ApplyDrawStyleDefaults(UHeaderStyle s)
        {
            if (s.DrawStyle == UHeaderDrawStyle.Centered)
                s = s with { Align = UHeaderAlign.Center };

            ComputeDefaults(s.DrawStyle, s.FontSize,
                out var autoHeight, out var autoPad, out var autoBefore, out var autoAfter);

            return s with
            {
                Height = s.Height >= 0f ? s.Height : autoHeight,
                Padding = s.Padding >= 0f ? s.Padding : autoPad,
                SpaceBefore = s.SpaceBefore >= 0f ? s.SpaceBefore : autoBefore,
                SpaceAfter = s.SpaceAfter >= 0f ? s.SpaceAfter : autoAfter,
            };
        }

        private static void ComputeDefaults(UHeaderDrawStyle style, float fs,
            out float height, out float padding, out float spaceBefore, out float spaceAfter)
        {
            switch (style)
            {
                case UHeaderDrawStyle.Simple:
                    height = fs * 1.4f; padding = 0f; spaceBefore = UHeaderSpacing.Large; spaceAfter = UHeaderSpacing.Small; return;
                case UHeaderDrawStyle.Centered:
                    height = fs * 1.6f; padding = 0f; spaceBefore = UHeaderSpacing.Medium; spaceAfter = UHeaderSpacing.Small; return;
                case UHeaderDrawStyle.Banner:
                case UHeaderDrawStyle.BannerOutlined:
                case UHeaderDrawStyle.Boxed:
                    height = fs * 1.2f + 14f; padding = 6f; spaceBefore = UHeaderSpacing.Medium; spaceAfter = UHeaderSpacing.Small; return;
                case UHeaderDrawStyle.Split:
                    height = fs * 1.8f; padding = 0f; spaceBefore = UHeaderSpacing.Medium; spaceAfter = UHeaderSpacing.Small; return;
                case UHeaderDrawStyle.Accent:
                    height = fs * 1.5f + 4f; padding = 8f; spaceBefore = UHeaderSpacing.Medium; spaceAfter = UHeaderSpacing.Small; return;
                case UHeaderDrawStyle.Underlined:
                    height = fs * 1.8f; padding = 0f; spaceBefore = UHeaderSpacing.Medium; spaceAfter = UHeaderSpacing.Small; return;
                case UHeaderDrawStyle.Subtle:
                    height = fs * 1.2f; padding = 0f; spaceBefore = UHeaderSpacing.Small; spaceAfter = UHeaderSpacing.Tiny; return;
                case UHeaderDrawStyle.Fancy:
                    height = fs * 1.7f; padding = 0f; spaceBefore = UHeaderSpacing.Medium; spaceAfter = UHeaderSpacing.Small; return;
                default:
                    height = fs * 1.5f; padding = 0f; spaceBefore = UHeaderSpacing.Medium; spaceAfter = UHeaderSpacing.Small; return;
            }
        }

        private static Color ParseColor(string hex, Color fallback)
            => ColorUtility.TryParseHtmlString(hex, out var c) ? c : fallback;
    }
}
