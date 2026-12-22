<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** SleepingPills
- **Original Repository:** HollywoodGraphics
- **Original Link:** https://github.com/SleepingPills/HollywoodGraphics
- **License:** MIT
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# HollywoodGraphics

A client mod that adjusts the game's **post-processing**: bloom, ambient occlusion, lens dust and how far grass is drawn, all from F12. There is no server part.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (fix1)](https://github.com/danyhappy564-cmyk/HollywoodGraphics-zzap--Bootleg-/releases/tag/fix1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/HollywoodGraphics-zzap--Bootleg-/tree/refs/heads/4.1).

Original: [SleepingPills/HollywoodGraphics](https://github.com/SleepingPills/HollywoodGraphics) (MIT). The design and the pictures are entirely the original author's; this fork rewrites the parts that touch the game so that they work with the new renderer.

## Features

| Feature | What it changes |
|---|---|
| Bloom | Overall strength, separate strength for dark, mid, bright and highlight ranges, lens dust, horizontal (anamorphic) flares |
| Ambient occlusion | Strength, radius, colour bleeding. Switched off automatically while night vision is on |
| Grass and debris | Draw distance and density, per map |
| Lamp flares | Strength and size of the flares on map lights |
| Motion blur | On/off and strength (shutter angle). Off by default |

Grass distance, grass density and the bloom multiplier are stored per map. They are applied when the raid starts, and changes made during a raid take effect immediately.

## Install

Extract the zip into the game folder.

```
BepInEx/plugins/HollywoodGraphics/HollywoodGraphics.dll
BepInEx/plugins/HollywoodGraphics/bloom/LensDust4A.png and nine more
```

A config file from an earlier version is reset to the defaults once, because the values no longer mean the same thing.

**It cannot be used together with Amand's Graphics.** Both change the same post-processing, so this mod disables itself when that one is installed.

## Settings (F12)

| Section | Commonly used |
|---|---|
| `01. Ambient Occlusion` | `AO Override` (on/off), `AO Intensity`, `AO Color Bleed Enabled` |
| `02. Lights` | `Env. Light Flare Intensity`, `Env. Light Flare Size`. Applied from the next raid |
| `03. Bloom v1` | `Master Bloom Intensity`, `Use Lens Dust`, `Lens Dust Texture` (picture name), `Use Anamorphic Flare` |
| `04. General` | `Motion Blur Enabled`, `Motion Blur Intensity` |
| `04. Map: <map>` | `Enable LOD` (use the grass settings), `Detail Cull` (distance multiplier), `Detail Density`, `Bloom Mult` |

The dust picture is a file name in the `bloom` folder. You can add your own PNG there and enter its name.

## Limits of the new renderer

- Star-shaped flares and the motion blur quality (sample count) settings are gone, because the new renderer has no such feature.
- Grass density is capped at 1 by the game, so values above 1 behave like 1. Draw distance still scales.

## Building

```
dotnet build HollywoodGraphics/HollywoodGraphics.csproj -c Release
```

Only the .NET 10 SDK is needed. The zip is written to `release/`. The dust pictures are too large for the repository; to include them, put the PNG files from the original release into `assets/bloom/` before building.

## License

MIT. Copyright belongs to the original author, SleepingPills. See [LICENSE](LICENSE).
