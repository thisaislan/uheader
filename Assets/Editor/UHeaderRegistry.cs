using System;
using System.Collections.Generic;
using UnityEngine;

namespace Thisaislan.UHeader
{
    public static class UHeaderRegistry
    {
        private static readonly Dictionary<string, UHeaderStyle> _styles =
            new Dictionary<string, UHeaderStyle>(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> _warnedKeys = new HashSet<string>();

        /// <summary>Bumped on every change so drawers know to drop cached styles.</summary>
        internal static int Version { get; private set; }

        static UHeaderRegistry()
        {
            RegisterBuiltins();
        }

        public static void Register(string key, UHeaderStyle style)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Style key cannot be null or empty.", nameof(key));
            if (style == null)
                throw new ArgumentNullException(nameof(style));
            _styles[key] = style;
            _warnedKeys.Remove(key);
            Version++;
        }

        public static bool TryGet(string key, out UHeaderStyle style)
        {
            if (string.IsNullOrEmpty(key)) { style = null; return false; }
            return _styles.TryGetValue(key, out style);
        }

        public static UHeaderStyle GetOrDefault(string key)
        {
            if (TryGet(key, out var s)) return s;
            if (!string.IsNullOrEmpty(key) && _warnedKeys.Add(key))
                Debug.LogWarning($"[UHeader] Style '{key}' not found. Falling back to Default.");
            return UHeaderStyle.Default;
        }

        public static void Unregister(string key)
        {
            if (_styles.Remove(key)) Version++;
        }

        /// <summary>
        /// Restores the built-in styles to their defaults. Styles registered under other keys
        /// are kept; use <see cref="Unregister"/> to remove one.
        /// </summary>
        public static void Clear()
        {
            _warnedKeys.Clear();
            RegisterBuiltins();
        }

        private static void RegisterBuiltins()
        {
            var D = UHeaderStyle.Default;

            UHeaderRegistry.Register(UHeaderStyles.Simple, D);
            UHeaderRegistry.Register(UHeaderStyles.Centered, D with { DrawStyle = UHeaderDrawStyle.Centered });
            UHeaderRegistry.Register(UHeaderStyles.Banner, D with { DrawStyle = UHeaderDrawStyle.Banner });
            UHeaderRegistry.Register(UHeaderStyles.BannerOutlined, D with { DrawStyle = UHeaderDrawStyle.BannerOutlined });
            UHeaderRegistry.Register(UHeaderStyles.Split, D with { DrawStyle = UHeaderDrawStyle.Split });
            UHeaderRegistry.Register(UHeaderStyles.Accent, D with { DrawStyle = UHeaderDrawStyle.Accent });
            UHeaderRegistry.Register(UHeaderStyles.Underlined, D with { DrawStyle = UHeaderDrawStyle.Underlined });
            UHeaderRegistry.Register(UHeaderStyles.Boxed, D with { DrawStyle = UHeaderDrawStyle.Boxed });
            UHeaderRegistry.Register(UHeaderStyles.Subtle, D with
            {
                DrawStyle = UHeaderDrawStyle.Subtle,
                TextColor = C(UHeaderPalette.Muted),
            });
            UHeaderRegistry.Register(UHeaderStyles.Fancy, D with { DrawStyle = UHeaderDrawStyle.Fancy });

            UHeaderRegistry.Register(UHeaderStyles.Info, D with
            {
                DrawStyle = UHeaderDrawStyle.Banner,
                Background = C(UHeaderPalette.BgBlue),
                TextColor = C(UHeaderPalette.Info),
                Icon = UHeaderIcons.Info,
            });
            UHeaderRegistry.Register(UHeaderStyles.Warning, D with
            {
                DrawStyle = UHeaderDrawStyle.Banner,
                Background = C(UHeaderPalette.BgAmber),
                TextColor = C(UHeaderPalette.Warning),
                Icon = UHeaderIcons.Warning,
            });
            UHeaderRegistry.Register(UHeaderStyles.Danger, D with
            {
                DrawStyle = UHeaderDrawStyle.Banner,
                Background = C(UHeaderPalette.BgRed),
                TextColor = C(UHeaderPalette.Danger),
                Icon = UHeaderIcons.Danger,
            });
            UHeaderRegistry.Register(UHeaderStyles.Success, D with
            {
                DrawStyle = UHeaderDrawStyle.Banner,
                Background = C(UHeaderPalette.BgGreen),
                TextColor = C(UHeaderPalette.Success),
                Icon = UHeaderIcons.Success,
            });
            UHeaderRegistry.Register(UHeaderStyles.Debug, D with
            {
                DrawStyle = UHeaderDrawStyle.Banner,
                Background = C(UHeaderPalette.BgCyan),
                TextColor = C(UHeaderPalette.Cyan),
                Icon = UHeaderIcons.Bolt,
            });

            UHeaderRegistry.Register(UHeaderStyles.Health, D with { DrawStyle = UHeaderDrawStyle.Accent, TextColor = C(UHeaderPalette.Health), Icon = UHeaderIcons.Heart });
            UHeaderRegistry.Register(UHeaderStyles.Mana, D with { DrawStyle = UHeaderDrawStyle.Accent, TextColor = C(UHeaderPalette.Mana), Icon = UHeaderIcons.Drop });
            UHeaderRegistry.Register(UHeaderStyles.Stamina, D with { DrawStyle = UHeaderDrawStyle.Accent, TextColor = C(UHeaderPalette.Stamina), Icon = UHeaderIcons.Bolt });
            UHeaderRegistry.Register(UHeaderStyles.Gold, D with { DrawStyle = UHeaderDrawStyle.Accent, TextColor = C(UHeaderPalette.Gold), Icon = UHeaderIcons.Coins });
            UHeaderRegistry.Register(UHeaderStyles.XP, D with { DrawStyle = UHeaderDrawStyle.Accent, TextColor = C(UHeaderPalette.XP), Icon = UHeaderIcons.Star });

            UHeaderRegistry.Register(UHeaderStyles.Movement, D with { DrawStyle = UHeaderDrawStyle.Banner, Background = C(UHeaderPalette.BgBlue), TextColor = C(UHeaderPalette.SoftBlue), Icon = UHeaderIcons.ArrowRight });
            UHeaderRegistry.Register(UHeaderStyles.Combat, D with { DrawStyle = UHeaderDrawStyle.Banner, Background = C(UHeaderPalette.BgRed), TextColor = C(UHeaderPalette.SoftRed), Icon = UHeaderIcons.Sword });
            UHeaderRegistry.Register(UHeaderStyles.Audio, D with { DrawStyle = UHeaderDrawStyle.Banner, Background = C(UHeaderPalette.BgPurple), TextColor = C(UHeaderPalette.SoftPurple), Icon = UHeaderIcons.Command });
            UHeaderRegistry.Register(UHeaderStyles.UI, D with { DrawStyle = UHeaderDrawStyle.Banner, Background = C(UHeaderPalette.BgCyan), TextColor = C(UHeaderPalette.SoftCyan), Icon = UHeaderIcons.Diamond });
            UHeaderRegistry.Register(UHeaderStyles.Data, D with { DrawStyle = UHeaderDrawStyle.Banner, Background = C(UHeaderPalette.BgTeal), TextColor = C(UHeaderPalette.SoftTeal), Icon = UHeaderIcons.Book });
            UHeaderRegistry.Register(UHeaderStyles.Config, D with { DrawStyle = UHeaderDrawStyle.Banner, Background = C(UHeaderPalette.BgGray), TextColor = C(UHeaderPalette.Gray), Icon = UHeaderIcons.Gear });
            UHeaderRegistry.Register(UHeaderStyles.References, D with { DrawStyle = UHeaderDrawStyle.Banner, Background = C(UHeaderPalette.BgIndigo), TextColor = C(UHeaderPalette.SoftIndigo), Icon = UHeaderIcons.Diamond });
        }

        private static Color C(string hex)
            => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.white;
    }
}
