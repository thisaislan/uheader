using System;
using System.Diagnostics;
using UnityEngine;

namespace Thisaislan.UHeader
{
    /// <summary>
    /// Custom Inspector header. Style is referenced by key (see <see cref="UHeaderStyles"/>
    /// or user-registered styles). All other properties are optional inline overrides.
    /// Stripped from player builds via <see cref="ConditionalAttribute"/>.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class UHeaderAttribute : PropertyAttribute
    {
        // Required
        public string Text;

        // Style lookup key
        public string Style = UHeaderStyles.Simple;

        // Inline overrides. Null / negative / Inherit = use style's value
        public string ColorHex;
        public string BackgroundHex;
        public string BorderHex;
        public string Icon;
        public string Subtitle;

        public float FontSize = -1f;
        public float Height = -1f;
        public float Padding = -1f;
        public float BorderWidth = -1f;
        public float SpaceBefore = -1f;
        public float SpaceAfter = -1f;

        public UHeaderAlign Align = UHeaderAlign.Inherit;

        public UHeaderAttribute(string text)
        {
            Text = text;
        }

        public UHeaderAttribute(string text, string style)
        {
            Text = text;
            Style = style ?? UHeaderStyles.Simple;
        }
    }
}
