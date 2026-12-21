using BaseLib.Abstracts;
using Potentia.PotentiaCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Character;

public class PotentiaCardPool : CustomCardPoolModel
{
    public override string Title => Potentia.CharacterId; //This is not a display name.

    /* These HSV values will determine the color of your card back.
    They are applied as a shader onto an already colored image,
    so it may take some experimentation to find a color you like.
    Generally they should be values between 0 and 1. */
    public override float H => 0.17f; //Hue; changes the color.
    public override float S => 0.9f; //Saturation
    public override float V => 1.4f; //Brightness

    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load Potentia/images/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
    }*/

    //Color of small card icons
    public override Color DeckEntryCardColor => new("ffff00");
    
    public override Color EnergyOutlineColor => new Color("015a1e");

    public override bool IsColorless => false;
    
    
    // The following handles recoloring the energy icon.
    private const float EnergyIconH = 0.83f;
    private const float EnergyIconS = 1.3f;
    private const float EnergyIconV = 1.0f;
    private const bool EnergyIconFlipH = false;

    private static string BigIconVirtualPath => "charui/big_energy.png".ImagePath();
    private static string TextIconVirtualPath => "charui/text_energy.png".ImagePath();

    private static Texture2D BaseBigEnergyIcon => ResourceLoader.Load<Texture2D>(EnergyIconHelper.GetPath("defect"));

    private static Texture2D BaseTextEnergyIcon =>
        ResourceLoader.Load<Texture2D>("res://images/packed/sprite_fonts/defect_energy_icon.png");

    // As we're recoloring a base-game energy icon, we don't have our own energy icon asset that we bundle with this
    // mod. However, BigEnergyIconPath and TextEnergyIconPath don't return a Texture2D directly, they return a path to
    // load a Texture2D from. In order for this to work, we need to somehow provide a path to load the energy icon from
    // despite not having one. To solve this, after applying the recolor for the first time (when it's not cached), use
    // TakeOverPath to store the texture somewhere so it can be accessed with a path.
    public override string? BigEnergyIconPath
    {
        get
        {
            Texture2D texture = TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.BigIcon,
                BaseBigEnergyIcon, EnergyIconH, EnergyIconS, EnergyIconV, EnergyIconFlipH, out bool wasCached);
            if (!wasCached) texture.TakeOverPath(BigIconVirtualPath);
            return BigIconVirtualPath;
        }
    }

    public override string? TextEnergyIconPath
    {
        get
        {
            Texture2D texture = TextureRecolorer.GetRecolor(GetType(), TextureRecolorer.TextureType.Icon,
                BaseTextEnergyIcon, EnergyIconH, EnergyIconS, EnergyIconV, EnergyIconFlipH, out bool wasCached);
            if (!wasCached) texture.TakeOverPath(TextIconVirtualPath);
            return TextIconVirtualPath;
        }
    }
}