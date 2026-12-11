using System;
using System.Collections.Generic;
using RenderStackStructure.DetailsStructure;

namespace HollywoodGraphics.Components;

/// <summary>Grass, bushes and small rocks: draw distance and density, from the renderer's shared details profile.</summary>
public static unsafe class TerrainDetails
{
    private static DetailsProfile _profile;
    private static float _distance, _density;
    private static readonly List<float> CameraDistances = [];

    public static void Apply(DetailsProfile profile, MapConfig map)
    {
        if (!Il2.Same(profile, _profile))
        {
            Restore();
            _profile = profile;
            _distance = profile._defaultMaxDrawDistance;
            _density = profile._terrainDensityScale;
            CameraDistances.Clear();
            for (var i = 0; i < CameraCount; i++)
                CameraDistances.Add(*CameraDistance(i));
        }

        var on = map.LodEnabled.Value;
        var scale = on ? map.DetailDistance.Value : 1f;
        profile._defaultMaxDrawDistance = _distance * scale;
        for (var i = 0; i < CameraDistances.Count; i++)
            *CameraDistance(i) = CameraDistances[i] * scale;
        // The renderer never draws more than what the map was built with, so this can only go up to 1
        profile._terrainDensityScale = on ? Math.Min(_density * map.DetailDensity.Value, 1f) : _density;

        Plugin.Debug($"Terrain details: {map.Name} override {on}, distance {_distance} x{scale}, cameras [{string.Join(", ", CameraDistances)}], density {_density} -> {profile._terrainDensityScale}");
    }

    /// <summary>The profile outlives the raid, so the game gets its own values back.</summary>
    public static void Restore()
    {
        if (_profile == null)
            return;
        _profile._defaultMaxDrawDistance = _distance;
        _profile._terrainDensityScale = _density;
        for (var i = 0; i < CameraDistances.Count; i++)
            *CameraDistance(i) = CameraDistances[i];
        _profile = null;
    }

    private static int CameraCount => _profile._cameraDistances?.Length ?? 0;

    /// <summary>An array of { camera type, distance } pairs: the elements start at 32, each is 16 bytes, the distance is its second half.</summary>
    private static float* CameraDistance(int index) =>
        (float*)(_profile._cameraDistances.Pointer + 32 + index * 16 + 8);
}
