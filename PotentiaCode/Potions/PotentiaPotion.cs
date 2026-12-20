using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Character;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Potions;

[Pool(typeof(PotentiaPotionPool))]
public abstract class PotentiaPotion : CustomPotionModel
{
    // Potions are recolored in a very similar way to relics. See Potentia.PotentiaCode.Relics.PotentiaRelic for more
    // info.
    
    // Base game potion with the original texture that will then be recolored.
    protected abstract PotionModel BaseTexturePotion { get; }

    protected virtual float H => 1.0f; // Hue shift
    protected virtual float S => 1.0f; // Saturation
    protected virtual float V => 1.0f; // Brightness
    protected virtual bool FlipH => false;

    internal Texture2D GetRecoloredImage() =>
        TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.Icon, BaseTexturePotion.Image, H, S, V,
            FlipH);

    internal Texture2D? GetRecoloredOutline()
    {
        Texture2D? baseOutline = BaseTexturePotion.Outline;
        return baseOutline != null && FlipH
            ? TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.Outline, baseOutline, 1, 1, 1,
                flipH: true)
            : baseOutline;
    }

    internal Texture2D GetRecoloredLargeImage() =>
        TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.BigIcon, BaseTexturePotion.LargeImage, H, S,
            V, FlipH);
}