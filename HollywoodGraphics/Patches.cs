using System.Reflection;
using EFT;
using EFT.Interactive;
using HarmonyLib;
using RenderStackStructure.Volumes;

namespace HollywoodGraphics;

public class RaidStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));

    [PatchPostfix]
    public static void Postfix() => GraphicsController.StartRaid();
}

public class RaidEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(ClientGameWorld), nameof(ClientGameWorld.OnDestroy));

    [PatchPrefix]
    public static void Prefix() => GraphicsController.StopRaid();
}

/// <summary>Local raid matching: the raid settings are filled in and the map has not loaded yet.</summary>
public class RaidSettingsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(TarkovApplication), nameof(TarkovApplication.LocalGameMatching));

    [PatchPrefix]
    public static void Prefix(TarkovApplication __instance)
    {
        Plugin.GraphicsConfig.SetCurrentMap(__instance._raidSettings.LocationId.ToLowerInvariant());
        GraphicsController.PrepareRaid();
    }
}

public class VolumeUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(RenderStackVolumeSystem), nameof(RenderStackVolumeSystem.Update));

    [PatchPostfix]
    public static void Postfix(RenderStackVolumeSystem __instance) => GraphicsController.AfterVolumes(__instance._renderStack);
}

public class LampFlarePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(LampController), nameof(LampController.Awake));

    [PatchPrefix]
    public static void Prefix(LampController __instance)
    {
        var config = Plugin.GraphicsConfig;
        var flares = __instance.MultiFlareLights;
        if (!config.LightFlareEnabled.Value || flares == null)
            return;

        foreach (var flare in flares)
        {
            if (flare == null)
                continue;
            flare._totalAlpha *= config.LightFlareIntensity.Value;
            flare._totalScale *= config.LightFlareSize.Value;
        }
    }
}
