# Changelog
 
#### v1.0.0:
- **`[UHeader]` attribute** — drop-in replacement for Unity's `[Header]`, fully stripped from player builds via `[Conditional("UNITY_EDITOR")]`.
- **Style-as-Object** — headers are immutable C# records. Derive new looks from existing ones with a single `with { ... }` expression.
- **10 built-in draw styles** — `Simple`, `Centered`, `Banner`, `BannerOutlined`, `Split`, `Accent`, `Underlined`, `Boxed`, `Subtle`, `Fancy`.
- **17 semantic presets** — `Danger`, `Warning`, `Success`, `Info`, `Combat`, `Movement`, `Health`, `Mana`, `Stamina`, `Gold`, `XP`, `Debug`, `Audio`, `UI`, `Data`, `Config`, `References`.
- **Pre-made catalogs** — `UHeaderPalette` (hex colors), `UHeaderIcons` (Unicode icons), and `UHeaderSpacing` (layout constants).
- **Inline overrides** — tweak colors, background, border, icon, font size, height, padding, spacing, alignment, or add a subtitle directly on the attribute without creating a new style.
- **Extensible registry** — register your own styles with `UHeaderRegistry.Register(key, style)` and `[InitializeOnLoadMethod]`. No library edits needed.
- **Three-layer resolution** — `Registry Style` → `Inline Overrides` → `DrawStyle Defaults`.
- **Zero player-build bloat** — `UHeader.Runtime` holds only the attribute and compile-time constants; `UHeader.Editor` holds the record, registry, resolver, and drawer, excluded from builds via `.asmdef`.
- **Companion `Headers` class** — a partial class with hundreds of pre-defined strings for standard `[Header]` usage.
- **Samples included** — inspect `UHeaderDemo` and `BossFight` to see every style and override in action.
