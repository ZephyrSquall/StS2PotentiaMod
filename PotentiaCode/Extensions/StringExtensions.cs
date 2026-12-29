using Godot;

namespace Potentia.PotentiaCode.Extensions;

//Mostly utilities to get asset paths.
public static class StringExtensions
{
    public static string ImagePath(this string path)
    {
        return Path.Join(MainFile.ResPath, "images", path);
    }

    public static string CardImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "card_portraits", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find card image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "card_portraits", "card.png");
    }

    public static string BigCardImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "card_portraits", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find big card image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "card_portraits", "big", "card.png");
    }

    public static string PowerImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "powers", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find power image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "powers", "power.png");
    }

    public static string BigPowerImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "powers", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find big power image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "powers", "big", "power.png");
    }

    public static string RelicImagePath(this string path)
    {
        // We intentionally return this path despite not finding the relic image, as we're recoloring an existing relic
        // image instead and using this path to determine where to cache the recolored relic.
        return path = Path.Join(MainFile.ResPath, "images", "relics", path);
    }

    public static string BigRelicImagePath(this string path)
    {
        // Intentionally returning missing big relic image path.
        return path = Path.Join(MainFile.ResPath, "images", "relics", "big", path);
    }

    public static string PotionImagePath(this string path)
    {
        // Intentionally returning missing potion image path.
        return Path.Join(MainFile.ResPath, "images", "potions", path);
    }

    public static string PotionOutlineImagePath(this string path)
    {
        // Intentionally returning missing potion outline image path.
        return Path.Join(MainFile.ResPath, "images", "potions", "outline", path);
    }
    
    public static string LargePotionImagePath(this string path)
    {
        // Intentionally returning missing large potion image path.
        return Path.Join(MainFile.ResPath, "images", "potions", "large", path);
    }

    public static string CharacterUiPath(this string path)
    {
        return Path.Join(MainFile.ResPath, "images", "charui", path);
    }
    
    public static string ShaderPath(this string path)
    {
        return Path.Join(MainFile.ResPath, "shaders", path);
    }
}