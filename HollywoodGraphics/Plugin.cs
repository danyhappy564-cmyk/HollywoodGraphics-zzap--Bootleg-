using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace HollywoodGraphics;

[BepInPlugin("com.janky.hollywoodgraphics", "Janky-HollywoodGraphics", HollywoodGraphicsVersion)]
[BepInDependency("com.sptushonka.core")]
[BepInDependency(AmandsGuid, BepInDependency.DependencyFlags.SoftDependency)]
public class Plugin : BasePlugin
{
    public const string MajorMinorVersion = "4.0";
    public const string HollywoodGraphicsVersion = $"{MajorMinorVersion}.0";
    private const string AmandsGuid = "com.Amanda.Graphics";

    public static new ManualLogSource Log;
    public static GraphicsConfig GraphicsConfig;

    private static ConfigEntry<bool> _loggingEnabled;
    private static bool _amandsDetected;

    // Read by HollywoodFX
    public static ConfigEntry<float> LensDustIntensity => GraphicsConfig.Bloom.DustIntensity;

    internal static void Debug(string message)
    {
        if (_loggingEnabled.Value)
            Log.LogInfo(message);
    }

    public override void Load()
    {
        Log = base.Log;

        // The soft dependency above makes it load first
        _amandsDetected = IL2CPPChainloader.Instance.Plugins.ContainsKey(AmandsGuid);
        if (_amandsDetected)
            Log.LogWarning("Amand's Graphics Mod detected, disabling HollywoodGraphics!");

        ResetOldConfig();
        SetupConfig();

        if (!_amandsDetected)
        {
            new LampFlarePatch().Enable();
            new RaidSettingsPatch().Enable();
            new RaidStartPatch().Enable();
            new RaidEndPatch().Enable();
            new VolumeUpdatePatch().Enable();
        }

        Log.LogInfo($"HollywoodGraphics {HollywoodGraphicsVersion} loaded");
    }

    /// <summary>Values tuned for another version's renderer look wrong on this one, so they start over from the defaults.</summary>
    private void ResetOldConfig()
    {
        var key = new ConfigDefinition("99. Internal", "ConfigVersion");
        var description = new ConfigDescription("Do not modify.", null, new ConfigurationManagerAttributes { Order = 0, IsAdvanced = true });
        var version = Config.Bind(key, "", description);
        if (version.Value != MajorMinorVersion)
        {
            Config.Clear();
            File.WriteAllText(Config.ConfigFilePath, "");
            Config.Reload();
            Log.LogInfo($"Configuration reset for version {MajorMinorVersion}.");
        }
        else
        {
            Config.Remove(key);
        }

        Config.Bind(key, MajorMinorVersion, description).Value = MajorMinorVersion;
    }

    private static void LoadTemplateDrawer(ConfigEntryBase entry)
    {
        if (_amandsDetected)
        {
            GUILayout.Label("Amand's Graphics mod detected, HollywoodGraphics disabled!");
            return;
        }

        if (GUILayout.Button("Janky's Special"))
            ConfigurationTemplates.SetJanky(entry.ConfigFile);
        if (GUILayout.Button("Potato"))
            ConfigurationTemplates.SetPotato(entry.ConfigFile);
        if (GUILayout.Button("Defaults"))
            ConfigurationTemplates.SetDefaults(entry.ConfigFile);
    }

    private void SetupConfig()
    {
        Config.Bind("00. General", "Load Template", "", new ConfigDescription(
            "Use a preset template for the settings.",
            null,
            new ConfigurationManagerAttributes { Order = 1, CustomDrawer = LoadTemplateDrawer }
        ));

        _loggingEnabled = Config.Bind("98. Debug", "Enable Debug Logging", false, new ConfigDescription(
            "Writes what the mod found in the renderer and what it changed to the BepInEx log.",
            null,
            new ConfigurationManagerAttributes { Order = 1 }
        ));

        GraphicsConfig = new GraphicsConfig(Config);

        // Turn everything readonly if Amand's is detected to avoid conflicts
        if (!_amandsDetected)
            return;
        foreach (var pair in Config)
            foreach (var tag in pair.Value.Description.Tags)
                if (tag is ConfigurationManagerAttributes attributes)
                    attributes.ReadOnly = true;
    }
}
