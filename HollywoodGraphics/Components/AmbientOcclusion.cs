using RenderStackStructure.HbaoStructure;
using RenderStackStructure.ImageEffects.NightVisionStructure;

namespace HollywoodGraphics.Components;

public sealed class AmbientOcclusion
{
    private readonly HbaoFeature _feature;
    private readonly HbaoRenderer _renderer;
    private readonly NightVision _nightVision;
    private readonly AOSettings _defaultAOSettings;
    private readonly ColorBleedingSettings _defaultColorBleeding;

    private Settings _quality;
    private bool _defaultBleedingEnabled;
    private bool _overridden;

    public AmbientOcclusion(HbaoFeature feature, HbaoRenderer renderer, NightVision nightVision)
    {
        _feature = feature;
        _renderer = renderer;
        _nightVision = nightVision;
        _defaultAOSettings = feature.Profile.m_AOSettings;
        _defaultColorBleeding = feature.Profile.m_ColorBleedingSettings;
        UpdateSettings();
    }

    /// <summary>The parts that live in the shared profile. Strength and radius go into the per-frame value, see <see cref="Apply"/>.</summary>
    public void UpdateSettings()
    {
        var config = Plugin.GraphicsConfig;
        if (!config.AOEnabled.Value)
        {
            Restore();
            return;
        }

        var ao = _defaultAOSettings;
        ao.bias = config.AOBias.Value;
        ao.useMultiBounce = config.AOMultiBounceEnabled.Value;
        ao.multiBounceInfluence = config.AOMultiBounceInfluence.Value;
        _feature.Profile.m_AOSettings = ao;

        var bleeding = _defaultColorBleeding;
        bleeding.saturation = config.AOColorBleedSaturation.Value;
        bleeding.albedoMultiplier = config.AOColorBleedAlbedoMul.Value;
        _feature.Profile.m_ColorBleedingSettings = bleeding;

        _overridden = true;
        FollowQuality();
    }

    /// <summary>Called each frame after the renderer applied its zones.</summary>
    public void Apply()
    {
        // Ambient occlusion darkens the frame before night vision amplifies it, which leaves the goggles with less to
        // work with: switch it off while they are on.
        var goggles = _nightVision != null && _nightVision._isEnabled;
        if (!_overridden && !goggles)
            return;

        FollowQuality();
        var value = _feature._value;
        var current = value._current;
        var enabled = !goggles && (_overridden || current.Enabled);
        if (!_overridden)
        {
            if (current.Enabled == enabled)
                return;
            current.Enabled = enabled;
            value._current = current;
            return;
        }

        var intensity = Plugin.GraphicsConfig.AOIntensity.Value;
        var radius = System.Math.Max(Plugin.GraphicsConfig.AORadius.Value, 0.01f);
        if (current.Enabled == enabled && current.Intensity == intensity && current.Radius == radius)
            return;
        current.Enabled = enabled;
        current.Intensity = intensity;
        current.Radius = radius;
        value._current = current;
    }

    /// <summary>Color bleeding is switched per quality level, so it has to follow the game's SSAO setting.</summary>
    private void FollowQuality()
    {
        var quality = _renderer?._activeSettings;
        if (quality == null)
            return;
        if (!Il2.Same(quality, _quality))
        {
            RestoreBleeding();
            _quality = quality;
            _defaultBleedingEnabled = quality._colorBleedingEnabled;
        }

        if (_overridden)
            quality._colorBleedingEnabled = Plugin.GraphicsConfig.AOColorBleedEnabled.Value;
    }

    private void RestoreBleeding()
    {
        if (_quality != null)
            _quality._colorBleedingEnabled = _defaultBleedingEnabled;
    }

    /// <summary>The profile outlives the raid, so everything written into it goes back to the game's own values.</summary>
    public void Restore()
    {
        if (!_overridden)
            return;
        _overridden = false;
        RestoreBleeding();
        _feature.Profile.m_AOSettings = _defaultAOSettings;
        _feature.Profile.m_ColorBleedingSettings = _defaultColorBleeding;
        GraphicsController.ResetToGame(_feature._value);
    }
}
