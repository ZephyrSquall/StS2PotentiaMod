using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Character;
using Potentia.PotentiaCode.Extensions;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Potions;

[Pool(typeof(PotentiaPotionPool))]
public abstract class PotentiaPotion : CustomPotionModel
{
    // Base game potion with the original texture that will then be recolored.
    protected abstract PotionModel BaseTexturePotion { get; }

    protected virtual float H => 1.0f; // Hue shift
    protected virtual float S => 1.0f; // Saturation
    protected virtual float V => 1.0f; // Brightness
    protected virtual bool FlipH => false;

    public override string CustomPackedImagePath =>
        TextureRecolorer.GetRecolorPath($"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath(),
            BaseTexturePotion.Image, H, S, V, FlipH);

    public override string CustomPackedOutlinePath =>
        TextureRecolorer.GetRecolorPath($"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath(),
            BaseTexturePotion.Outline, 1, 1, 1, FlipH);

    public override string CustomLargeImagePath =>
        TextureRecolorer.GetRecolorPath($"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".LargePotionImagePath(),
            BaseTexturePotion.LargeImage, H, S, V, FlipH);
}