using System;
using System.Collections.Generic;
using EFT.CameraControl;
using HollywoodGraphics.Components;
using Il2CppInterop.Runtime;
using RenderStackStructure.Core;
using RenderStackStructure.DetailsStructure;
using RenderStackStructure.HbaoStructure;
using RenderStackStructure.ImageEffects.MotionBlurStructure;
using RenderStackStructure.ImageEffects.NightVisionStructure;
using RenderStackStructure.ImageEffects.UltimateBloomStructure;

namespace HollywoodGraphics;

/// <summary>Finds the raid camera's effects in the game's renderer and keeps the mod's values on them.</summary>
public static class GraphicsController
{
    private const int MaxErrors = 3;

    private static CameraRenderer _renderer;
    private static Bloom _bloom;
    private static AmbientOcclusion _ambientOcclusion;
    private static HfxMotionBlur _motionBlur;
    private static bool _inRaid;
    private static bool _mapLoading;
    private static int _errors;

    /// <summary>Before the map loads, so that the density is in place when the grass is built.</summary>
    public static void PrepareRaid()
    {
        _mapLoading = true;
        UpdateTerrainDetails();
    }

    public static void StartRaid()
    {
        StopRaid();
        _mapLoading = false;
        _errors = 0;
        _inRaid = true;
        UpdateTerrainDetails();
    }

    public static void StopRaid()
    {
        if (!_inRaid)
            return;
        _inRaid = false;
        Release();
        // The hideout goes away while the raid's map is already loading: its end must not undo what was prepared for it
        if (!_mapLoading)
            TerrainDetails.Restore();
    }

    /// <summary>Runs right after the renderer blended the map's zones into its effects, before anything is drawn.</summary>
    public static void AfterVolumes(RenderStack stack)
    {
        if (!_inRaid || _errors >= MaxErrors)
            return;

        try
        {
            var camera = CameraManager.Instance?.Camera;
            if (stack == null || camera == null || !stack.TryGetCameraType(camera, out var type))
                return;
            var renderer = stack.FindRenderer(type);
            if (renderer == null)
                return;
            if (!Il2.Same(renderer, _renderer))
                Attach(stack, renderer);

            _bloom?.Apply();
            _ambientOcclusion?.Apply();
            _motionBlur?.Apply();
        }
        catch (Exception error)
        {
            _errors++;
            Plugin.Log.LogError($"Graphics update failed ({_errors}/{MaxErrors}): {error}");
        }
    }

    public static void UpdateBloomSettings() => _bloom?.UpdateSettings();

    public static void UpdateLensDust() => _bloom?.UpdateLensDust();

    public static void UpdateAmbientOcclusionSettings() => _ambientOcclusion?.UpdateSettings();

    public static void UpdateTerrainDetails()
    {
        if (!RenderStackInstance.IsInitialized)
            return;
        var details = FindFeature<Details>(RenderStackInstance.Instance);
        if (details == null)
            Plugin.Log.LogWarning("Terrain details: the renderer has no details feature, grass settings are off");
        else
            TerrainDetails.Apply(details.Profile, Plugin.GraphicsConfig.Current);
    }

    /// <summary>What the game itself wants right now: the blended zones when there are any, its base value otherwise.</summary>
    internal static T GameValue<T>(VolumeValue<T> value) where T : new() =>
        value._bindings > 0 && value._applied ? value.Staged : value._baseline;

    internal static void ResetToGame<T>(VolumeValue<T> value) where T : new() => value._current = GameValue(value);

    private static void Attach(RenderStack stack, CameraRenderer renderer)
    {
        Release();
        _renderer = renderer;
        Plugin.Debug($"Camera {renderer.Camera.name}, effects: {string.Join(", ", EffectNames(renderer))}");

        // One failing effect must not take the others down with it
        Try("Bloom", () =>
        {
            var effect = Effect<BloomEffect>(renderer);
            if (effect == null) return false;
            Plugin.Debug($"Bloom before: {Describe(effect._value._current)}");
            _bloom = new Bloom(effect);
            return true;
        });
        Try("Ambient occlusion", () =>
        {
            var feature = FindFeature<HbaoFeature>(stack);
            if (feature == null) return false;
            var ao = feature._value._current;
            Plugin.Debug($"Ambient occlusion before: enabled {ao.Enabled}, intensity {ao.Intensity}, radius {ao.Radius}, quality {feature._qualityPreset}");
            _ambientOcclusion = new AmbientOcclusion(feature, FeatureRenderer<HbaoRenderer>(renderer), Effect<NightVision>(renderer));
            return true;
        });
        Try("Motion blur", () =>
        {
            var effect = Effect<MotionBlur>(renderer);
            if (effect == null) return false;
            _motionBlur = new HfxMotionBlur(effect);
            return true;
        });
    }

    private static void Release()
    {
        Try("Restore", () =>
        {
            _bloom?.Restore();
            _ambientOcclusion?.Restore();
            return true;
        });
        _bloom = null;
        _ambientOcclusion = null;
        _motionBlur = null;
        _renderer = null;
    }

    private static void Try(string name, Func<bool> start)
    {
        try
        {
            if (start())
                Plugin.Debug($"{name}: ready");
            else
                Plugin.Log.LogWarning($"{name}: not present on this camera, its settings are off");
        }
        catch (Exception error)
        {
            Plugin.Log.LogError($"{name} failed, continuing without it: {error}");
        }
    }

    private static T Effect<T>(CameraRenderer renderer) where T : Il2CppSystem.Object =>
        Il2.As<T>(renderer.GetImageEffect(Il2CppType.Of<T>()));

    private static T FindFeature<T>(RenderStack stack) where T : Il2CppSystem.Object
    {
        foreach (var feature in stack._features._features)
            if (Il2.Is<T>(feature, out var found))
                return found;
        return null;
    }

    private static T FeatureRenderer<T>(CameraRenderer renderer) where T : Il2CppSystem.Object
    {
        foreach (var candidate in renderer._renderers)
            if (Il2.Is<T>(candidate, out var found))
                return found;
        return null;
    }

    private static IEnumerable<string> EffectNames(CameraRenderer renderer)
    {
        foreach (var effect in renderer._imageEffects._imageEffects)
            yield return $"{Il2.As<Il2CppSystem.Object>(effect).GetIl2CppType().Name}={effect.IsEnabled}";
    }

    private static string Describe(UltimateBloomSettings value) =>
        $"enabled {value.Enabled}, intensity {value.Intensity}, threshold {value.Threshold}, anamorphic {value.AnamorphicEnabled}/{value.AnamorphicIntensity}/{value.Stretch}, dirt {value.DirtIntensity}/{value.DirtLightIntensity}";
}
