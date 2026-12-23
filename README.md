<h1 style="font-size: 50px" align ="center">
  UHeader  
  <h4  align ="center">
    I just don't want to type `[Header("Scriptables")]` anymore.
    <br>
  </h4>
</h1>

<p align="center">
    <a href="https://unity3d.com/get-unity/download">
        <img src="https://img.shields.io/badge/unity-tools-blue" alt="Unity Download Link"></a>
    <a href="https://github.com/thisaislan/uheader/blob/main/LICENSE.md">
        <img src="https://img.shields.io/badge/License-MIT-brightgreen.svg" alt="License MIT"></a>
    <a href="https://chat.deepseek.com">
        <img src="https://img.shields.io/badge/%F0%9F%92%AC-DeepSeek%20AI-blue" alt="DeepSeek"></a>
</p>

A custom Unity Inspector header library that replaces the standard Unity Header with a fully customizable, style-driven rendering system. Built around C# 9 records and a string-keyed registry, it lets you define reusable styles, derive new looks with `with` expressions, and keep your Inspector clean without typing the same strings repeatedly.

# Table of Contents
- [Features](#-features)
- [Why UHeader?](#-why-uheader)
- [Install](#-install)
- [Quick Start](#-quick-start)
- [Creating a New Style](#-creating-a-new-style)
- [Presets & Palette](#-presets--palette)
- [Build Footprint: Runtime vs. Editor](#-build-footprint-runtime-vs-editor)
- [Thanks](#-thanks)
- [License](#-license)

## ✨ Features
- **Style-as-Object**: Styles are immutable data objects. You derive new ones from existing styles using C# `record` `with` expressions.
- **10+ Built-in Draw Styles**: Simple, Centered, Banner, BannerOutlined, Split, Accent, Underlined, Boxed, Subtle, Fancy.
- **Semantic Presets**: Health, Mana, Combat, Movement, Debug, Danger, Success, Info, and more — pre-configured with matching colors and icons.
- **String-Keyed Registry**: Styles are referenced by `const string` keys, giving you autocomplete and compile-time safety without passing objects in attributes.
- **Guaranteed Build Stripping**: `[UHeader]` uses `[Conditional("UNITY_EDITOR")]`. The attribute application is stripped from player builds before compilation completes.
- **Two-Assembly Architecture**: Runtime and Editor are separated by `.asmdef` files. Only the tiny constant classes and attribute definition survive into the player build.

<br>

<div align="center">
  <table>
    <tr>
      <td><img src="https://github.com/thisaislan/just-images/raw/main/images/uheader/uheader_1.png" alt="Image 1" width="300"></td>
      <td><img src="https://github.com/thisaislan/just-images/raw/main/images/uheader/uheader_2.png" alt="Image 2" width="300"></td>
      <td><img src="https://github.com/thisaislan/just-images/raw/main/images/uheader/uheader_3.png" alt="Image 3" width="300"></td>
    </tr>
  </table>
</div>

## 🎨 Why UHeader?
Unity's built-in `[Header]` is limited to a single bold label. If you want colors, icons, banners, or consistent spacing, you end up either writing custom property drawers from scratch or repeating the same header strings across dozens of scripts.

UHeader treats headers as **data**. You define a style once, register it, and reference it by key. Need a new look? Copy an existing style and change its properties.

## 📦 Install

1. Copy the git URL: `https://github.com/thisaislan/uheader.git`

2. In Unity Editor, click **Window > Package Manager**

3. Click the **+** button and select **Add package from git URL...**

4. Paste the URL and click **Add**

## 🚀 Quick Start
```csharp
using UnityEngine;
using UHeaderSystem;

public sealed class PlayerController : MonoBehaviour
{
    [UHeader(Headers.Movement, UHeaderStyles.Movement)]
    [SerializeField] private float moveSpeed = 5f;

    [UHeader(Headers.Combat, UHeaderStyles.Danger, Icon = UHeaderIcons.Sword)]
    [SerializeField] private float damage = 10f;

    [UHeader(Headers.Debug, UHeaderStyles.Subtle, SpaceBefore = UHeaderSpacing.XLarge)]
    [SerializeField] private bool drawGizmos;
}
```

![Add package button](https://github.com/thisaislan/just-images/raw/main/images/uheader/player_controller.png)

The Headers class provides lots of labels, but if you want you can create your own labels to use.

```csharp
// Outside of a Editor folder
public static class ProjectHeaders
{
    public const string Bigboss = "Big Boss";
}
```

Usage:

```csharp
[UHeader(ProjectHeaders.Bigboss, UHeaderStyles.Warning)]
[SerializeField] private float fireDamage = 50f;
```

## 🧩 Creating a New Style

The library uses a three-layer resolution model:

Registry Style: The base style looked up by key.

Inline Overrides: Named arguments on [UHeader] override specific properties.

Draw Defaults: Auto-calculated spacing and sizing based on the DrawStyle.

To create a new style, derive from an existing one using with:

```csharp
using UnityEditor;
using UnityEngine;
using UHeaderSystem;

// You can put that class in a Editor folder
public static class MyProjectStylesRegistrar
{
    public const string Boss = "MyProject.Boss";

    [InitializeOnLoadMethod]
    static void Register()
    {
        UHeaderRegistry.Register(Boss,
            UHeaderRegistry.GetOrDefault(UHeaderStyles.Combat) with
            {
                DrawStyle = UHeaderDrawStyle.BannerOutlined,
                Background = new Color(0.2f, 0.05f, 0.05f),
                BorderColor = new Color(1f, 0.2f, 0.2f),
                TextColor = new Color(1f, 0.85f, 0.5f),
                Icon = UHeaderIcons.Skull,
                Uppercase = true,
                FontSize = 14f,
                Height = 36f,
            });
    }
}
```

```csharp
// That one in outside of the Editor folder
public static class MyProjectStyles
{
    public const string Boss = "MyProject.Boss";
}
```

Then use it:

```csharp
[UHeader("Boss Phase 1", MyProjectStyles.Boss)]
[SerializeField] private float bossHealth = 1000f;
```

![Add package button](https://github.com/thisaislan/just-images/raw/main/images/uheader/boss_health.png) 

More examples:

```csharp
UHeaderRegistry.Register(MyProjectStyles.FancyPants,
UHeaderRegistry.GetOrDefault(UHeaderStyles.Danger) with
{
    DrawStyle = UHeaderDrawStyle.Centered,
    TextColor = Color.yellow,
    FontSize = 16f,
    Icon = UHeaderIcons.Sparkle,
    Uppercase = true,
});
```
```csharp
UHeaderRegistry.Register(MyProjectStyles.StickyNote,
    UHeaderStyle.Default with
    {
        DrawStyle = UHeaderDrawStyle.Accent,
        TextColor = new Color(0.95f, 0.9f, 0.7f),
        Italic = true,
    });
```

## 🎯 Presets & Palette

UHeader ships with pre-made palette colors, icons, labals, and spacing constants that stay in sync with the styles.

    Palette: UHeaderPalette.SoftRed, UHeaderPalette.BgBlue, UHeaderPalette.Health, etc.

    Icons: UHeaderIcons.Sword, UHeaderIcons.Heart, UHeaderIcons.Bolt, etc.

    Labels: Headers.Scriptables, Headers.Movement, Headers.Debug, etc.

    Spacing: UHeaderSpacing.Tiny, UHeaderSpacing.Medium, UHeaderSpacing.XXLarge, etc.

## 📦 Build Footprint: Runtime vs. Editor

A common concern is whether Inspector-only tooling leaks into the final player build. **UHeader** is designed to stay out of your way.

### What Actually Ships?

| Assembly | Included in Player? | Contents | Runtime Cost |
| --- | --- | --- | --- |
| `UHeader.Runtime` | ✅ Yes | Attribute type, const string keys, palette, icons, spacing enum | Zero executable bytes. Constants are inlined at compile time. |
| `UHeader.Editor` | ❌ No | `UHeaderStyle` record, registry, resolver, drawer | Not included. |

#### How It Stays Out

`[Conditional("UNITY_EDITOR")]` on `UHeaderAttribute` ensures the `[UHeader(...)]` application is stripped from player builds. The compiler does not emit the attribute metadata.

**Assembly Definitions:** The Editor-specific logic (drawer, registry, resolver, record) lives in UHeader.Editor.asmdef with "includePlatforms": ["Editor"]. Unity excludes this entire assembly from player builds.

**const Inlining:** All UHeaderStyles, UHeaderPalette, UHeaderIcons, and UHeaderSpacing values are compile-time constants. The C# compiler inlines their literal values directly into the attribute arguments. The classes themselves remain as metadata, but no runtime code references them.

#### Real-World Footprint

**Player Build Size:** Adds roughly ~500 bytes of metadata (the attribute type definition and the empty const-holder classes). Zero runtime object allocations. Zero per-frame cost.

**Editor Performance:** Styles are resolved on demand and cached by the registry. Draw calls use EditorGUI.DrawRect and GUI.Label with minimal allocations.

This mirrors the approach used by packages like Scriptables: keep the runtime surface as small as possible while pushing all editor-only tooling into editor-only assemblies and conditional attributes.

## 💖 Thanks
My friends and family, and you for having come here! 😀

## 📄 License
Copyright (c) 2024-present Aislan Tavares (@thisaislan) and Contributors. UHeader is free and open-source software licensed under the [MIT License](https://github.com/thisaislan/uheader/blob/main/LICENSE.md).


> Note: This is my first library written 100% by an AI agent. If this helped you, thank Deepseek — it's the one who did it for real.

<!--
  ko-fi donation button 
 -->
<br>
<br>
<br>
<br>
<h4 align="center" style="text-align:center;">
  <a href="https://ko-fi.com/thisaislan">
    <img src="https://github.com/thisaislan/just-images/raw/main/images/ko-fi/ko-fi_donation_banner.gif" style="width: 460px">
  </a>
</h4>
<br>
<br>
<br>
<br>