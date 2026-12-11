using System.IO;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using RenderStackStructure.ImageEffects.UltimateBloomStructure;
using UnityEngine;

namespace HollywoodGraphics.Components;

/// <summary>
/// The raid camera's Ultimate Bloom. The renderer blends map zones into the effect's current value once per frame, so the
/// mod's values are written right after that, on top of whatever the zone asked for.
/// </summary>
public sealed class Bloom
{
    private readonly BloomEffect _effect;
    private readonly Texture2D _defaultDust;
    private UltimateBloomSettings _wanted;
    private float _nightFactor = -1f;

    public Bloom(BloomEffect effect)
    {
        _effect = effect;
        _defaultDust = effect._profile.DirtTexture;

        effect.m_IntensityManagement = BloomCurveMode.FilmicCurve;
        effect.m_SamplingMode = BloomSampling.HeightRelative;
        effect.m_SamplingMinHeight = 384;
        // Reduces flicker
        effect.m_AnamorphicSmallVerticalBlur = true;

        // The arrays and the curve belong to the shared profile, which the scope camera reads too: give this camera its own
        effect.m_BloomIntensities = Ones(effect.m_BloomIntensities.Length);
        effect.m_AnamorphicBloomIntensities = Ones(effect.m_AnamorphicBloomIntensities.Length);

        // Turn these off as they form the "blob" part of the bloom and can oversaturate things.
        var usages = Copy(effect.m_BloomUsages);
        for (var i = 0; i < usages.Length && i < 2; i++)
            usages[i] = false;
        effect.m_BloomUsages = usages;

        usages = Copy(effect.m_AnamorphicBloomUsages);
        if (usages.Length > 0) usages[0] = false;
        if (usages.Length > 1) usages[1] = true;
        effect.m_AnamorphicBloomUsages = usages;

        var shared = effect.m_BloomCurve;
        effect.m_BloomCurve = new BloomCurve
        {
            m_BlackPoint = shared.m_BlackPoint,
            m_WhitePoint = shared.m_WhitePoint
        };

        UpdateSettings();
        UpdateLensDust();
    }

    /// <summary>Called each frame after the renderer applied its zones.</summary>
    public void Apply()
    {
        var night = NightFactor();
        if (Mathf.Abs(night - _nightFactor) >= 0.05f)
        {
            _nightFactor = night;
            UpdateSettings();
        }

        var value = _effect.VolumeValue;
        var current = value._current;
        if (current.Enabled == _wanted.Enabled && current.Intensity == _wanted.Intensity &&
            current.AnamorphicEnabled == _wanted.AnamorphicEnabled &&
            current.AnamorphicIntensity == _wanted.AnamorphicIntensity && current.Stretch == _wanted.Stretch &&
            current.DirtIntensity == _wanted.DirtIntensity && current.DirtLightIntensity == _wanted.DirtLightIntensity)
            return;

        // Threshold, tint and direction stay the game's
        current.Enabled = _wanted.Enabled;
        current.Intensity = _wanted.Intensity;
        current.AnamorphicEnabled = _wanted.AnamorphicEnabled;
        current.AnamorphicIntensity = _wanted.AnamorphicIntensity;
        current.Stretch = _wanted.Stretch;
        current.DirtIntensity = _wanted.DirtIntensity;
        current.DirtLightIntensity = _wanted.DirtLightIntensity;
        value._current = current;
    }

    public void UpdateSettings()
    {
        var config = Plugin.GraphicsConfig.Bloom;
        var night = Mathf.Max(_nightFactor, 0f);

        _wanted.Enabled = true;
        _wanted.Intensity = config.BloomIntensity.Value;
        _wanted.DirtIntensity = config.UseLensDust.Value ? config.DustIntensity.Value : 0f;
        _wanted.DirtLightIntensity = config.UseLensDust.Value
            ? config.DirtLightIntensity.Value * Plugin.GraphicsConfig.Current.BloomMultiplier.Value + 0.5f * night
            : 0f;
        _wanted.AnamorphicEnabled = config.UseAnamorphicFlare.Value;
        _wanted.AnamorphicIntensity = config.AnamorphicFlareIntensity.Value;
        _wanted.Stretch = config.AnamorphicScale.Value;
        _effect.m_AnamorphicBlurPass = config.AnamorphicBlurPass.Value;

        var curve = _effect.m_BloomCurve;
        curve.m_ToeStrength = -config.BloomDark.Value;
        curve.m_ShoulderStrength = config.BloomBright.Value;
        curve.m_Highlights = config.BloomHighlight.Value * (1f + 0.1f * night);
        curve.m_CrossOverPoint = config.BloomMid.Value;
        curve.UpdateCoefficients();
    }

    public void UpdateLensDust()
    {
        var file = Plugin.GraphicsConfig.Bloom.LensDust.Value;
        var folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var path = string.IsNullOrEmpty(file) || folder == null ? null : Path.Combine(folder, "bloom", file);

        if (path == null || !File.Exists(path))
        {
            _effect._profile.DirtTexture = _defaultDust;
            return;
        }

        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true) { hideFlags = HideFlags.HideAndDontSave };
        texture.LoadImage(File.ReadAllBytes(path));
        ReleaseDust();
        _effect._profile.DirtTexture = texture;
    }

    /// <summary>The profile outlives the raid, so the game gets its own texture back.</summary>
    public void Restore()
    {
        ReleaseDust();
        _effect._profile.DirtTexture = _defaultDust;
    }

    private void ReleaseDust()
    {
        var loaded = _effect._profile.DirtTexture;
        if (loaded != null && !Il2.Same(loaded, _defaultDust))
            Object.Destroy(loaded);
    }

    /// <summary>0 in daylight, 1 once the sun is well below the horizon. Maps without a real sky stay at 0.</summary>
    private static float NightFactor()
    {
        if (!Plugin.GraphicsConfig.OutdoorMap)
            return 0f;
        var sky = TODSkyProvider.Instance;
        return sky == null ? 0f : Mathf.InverseLerp(0f, -0.1f, sky.SunDirection.y);
    }

    private static Il2CppStructArray<float> Ones(int length)
    {
        var ones = new Il2CppStructArray<float>(length);
        for (var i = 0; i < length; i++)
            ones[i] = 1f;
        return ones;
    }

    private static Il2CppStructArray<bool> Copy(Il2CppStructArray<bool> source)
    {
        var copy = new Il2CppStructArray<bool>(source.Length);
        for (var i = 0; i < copy.Length; i++)
            copy[i] = source[i];
        return copy;
    }
}
