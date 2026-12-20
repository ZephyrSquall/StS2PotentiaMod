using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using Potentia.PotentiaCode.Character;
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
    // Rather than include custom assets for relics, we load base game relic assets and recolor them. The following
    // properties can be overridden to control the recolor.
    protected virtual float H => 1.0f; // Hue shift
    protected virtual float S => 1.0f; // Saturation
    protected virtual float V => 1.0f; // Brightness
    protected virtual bool FlipH => false;

    // RelicModel.Icon, RelicModel.IconOutline, and RelicModel.BigIcon are not virtual, so they cannot be overridden.
    // However, IconBaseName can be overridden, so this is done to make these three method return the icon, outline, and
    // big icon for a base game relic. We then apply a postfix patch to these getters that call the following functions
    // if it is a PotentiaRelic, so we can then apply our custom shader to recolor the base game relic assets.
    internal Texture2D GetRecoloredIcon(Texture2D baseIcon) =>
        TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.Icon, baseIcon, H, S, V, FlipH);

    internal Texture2D GetFlippedOutline(Texture2D baseOutline) =>
        FlipH
            ? TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.Outline, baseOutline, hueShift: 1,
                satMult: 1, valMult: 1, flipH: true)
            : baseOutline;

    internal Texture2D GetRecoloredBigIcon(Texture2D baseBigIcon) =>
        TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.BigIcon, baseBigIcon, H, S, V, FlipH);
}