using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Character;
using Potentia.PotentiaCode.Extensions;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Relics;

/// <summary>
/// This is the base class for your mod's relics, which is set up to load the relic's images from your mod's resources.
/// When creating a relic, right click the Relics folder and create a new file with the Custom Relic template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
///
/// The [Pool] annotation marks this relic as being tied to your specific character. Inheriting from this class means
/// that your relics don't need to invidually say which pool they should be in.
/// </summary>
[Pool(typeof(PotentiaRelicPool))]
public abstract class PotentiaRelic : CustomRelicModel
{
    // Base game relic with the original texture that will then be recolored.
    protected abstract RelicModel BaseTextureRelic { get; }
    protected virtual float H => 1.0f; // Hue shift
    protected virtual float S => 1.0f; // Saturation
    protected virtual float V => 1.0f; // Brightness
    protected virtual bool FlipH => false;

    public override string PackedIconPath =>
        TextureRecolorer.GetRecolorPath($"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath(),
            BaseTextureRelic.Icon, H, S, V, FlipH);

    protected override string PackedIconOutlinePath =>
        TextureRecolorer.GetRecolorPath($"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath(),
            BaseTextureRelic.IconOutline, 1, 1, 1, FlipH);

    protected override string BigIconPath =>
        TextureRecolorer.GetRecolorPath($"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath(),
            BaseTextureRelic.BigIcon, H, S, V, FlipH);
}