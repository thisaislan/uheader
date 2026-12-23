using UnityEngine;

namespace Thisaislan.UHeader
{
    /// <summary>
    /// Immutable bundle of header properties. Derive variants with <c>with { ... }</c>.
    /// Negative values on Height/Padding/SpaceBefore/SpaceAfter mean "auto from DrawStyle".
    /// </summary>
    public sealed record UHeaderStyle
    {
        public UHeaderDrawStyle DrawStyle { get; init; } = UHeaderDrawStyle.Simple;
        public UHeaderAlign Align { get; init; } = UHeaderAlign.Left;

        public Color TextColor { get; init; } = Color.white;
        public Color Background { get; init; } = new Color(0.18f, 0.18f, 0.18f, 1f);
        public Color BorderColor { get; init; } = new Color(0.5f, 0.5f, 0.5f, 1f);

        public string Icon { get; init; } = "";
        public float FontSize { get; init; } = 12f;
        public float Height { get; init; } = -1f;
        public float Padding { get; init; } = -1f;
        public float BorderWidth { get; init; } = 1f;
        public float SpaceBefore { get; init; } = -1f;
        public float SpaceAfter { get; init; } = -1f;

        public bool Bold { get; init; } = true;
        public bool Italic { get; init; } = false;
        public bool Uppercase { get; init; } = false;

        public static readonly UHeaderStyle Default = new();
    }
}
