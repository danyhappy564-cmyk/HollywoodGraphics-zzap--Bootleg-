using System;
using RenderStackStructure.ImageEffects.MotionBlurStructure;

namespace HollywoodGraphics.Components;

/// <summary>
/// The game's own frame-accumulation blur, the one it uses for contusions and stims. The mod only raises it, so those
/// effects still look the way the game wants when they are stronger.
/// </summary>
public sealed class HfxMotionBlur
{
    private readonly MotionBlur _effect;
    private bool _applied;

    public HfxMotionBlur(MotionBlur effect)
    {
        _effect = effect;
    }

    /// <summary>Called each frame after the renderer applied its zones.</summary>
    public void Apply()
    {
        var value = _effect._value;
        if (!Plugin.GraphicsConfig.MotionBlurEnabled.Value)
        {
            if (_applied)
            {
                _applied = false;
                GraphicsController.ResetToGame(value);
                _effect.OnCurrentChanged();
            }
            return;
        }

        // A shutter open for s of a frame blurs over s/2 of a frame on average; so does keeping s/(2+s) of the previous image
        var shutter = Plugin.GraphicsConfig.MotionBlurShutterAngle.Value / 360f;
        var wanted = shutter / (2f + shutter);
        var game = GraphicsController.GameValue(value);
        var amount = game.Enabled ? Math.Max(game.Amount, wanted) : wanted;

        var current = value._current;
        if (current.Enabled && current.Amount == amount)
            return;
        var started = !current.Enabled;
        current.Enabled = true;
        current.Amount = amount;
        value._current = current;
        _applied = true;
        if (started)
            _effect.OnCurrentChanged();
    }
}
