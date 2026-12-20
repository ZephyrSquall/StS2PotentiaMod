using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using Potentia.PotentiaCode.Character;
using Potentia.PotentiaCode.Extensions;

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
    private const float AlphaThreshold = 0.7f;

    private enum TextureType
    {
        Icon,
        Outline,
        BigIcon
    };

    private static readonly Dictionary<(Type RelicType, TextureType textureType), Texture2D> TextureCache = new();

    private static readonly Shader HsvWithAlphaMaskShader =
        GD.Load<Shader>("hsv_with_alpha_mask.gdshader".ShaderPath());

    // RelicModel.Icon, RelicModel.IconOutline, and RelicModel.BigIcon are not virtual, so they cannot be overridden.
    // However, IconBaseName can be overridden, so this is done to make these three method return the icon, outline, and
    // big icon for a base game relic. We then apply a postfix patch to these getters that call the following functions
    // if it is a PotentiaRelic, so we can then apply our custom shader to recolor the base game relic assets.
    internal Texture2D GetRecoloredIcon(Texture2D baseIcon) => GetRecolor(TextureType.Icon, baseIcon, H, S, V, FlipH);

    internal Texture2D GetFlippedOutline(Texture2D baseOutline) =>
        FlipH
            ? GetRecolor(TextureType.Outline, baseOutline, hueShift: 1, satMult: 1, valMult: 1, flipH: true)
            : baseOutline;

    internal Texture2D GetRecoloredBigIcon(Texture2D baseBigIcon) =>
        GetRecolor(TextureType.BigIcon, baseBigIcon, H, S, V, FlipH);

    private Texture2D GetRecolor(TextureType textureType, Texture2D sourceTexture, float hueShift, float satMult,
        float valMult, bool flipH)
    {
        // If we've already applied this recolor before, it will be in the cache, so just get it from there.
        (Type RelicType, TextureType textureType) key = (GetType(), textureType);
        if (TextureCache.TryGetValue(key, out Texture2D? cachedTexture)) return cachedTexture;

        Vector2I size = (Vector2I)sourceTexture.GetSize();

        ShaderMaterial material = new ShaderMaterial { Shader = HsvWithAlphaMaskShader };
        material.SetShaderParameter("h", hueShift);
        material.SetShaderParameter("s", satMult);
        material.SetShaderParameter("v", valMult);
        material.SetShaderParameter("alpha_threshold", AlphaThreshold);

        // To get the new icon, we create a new SubViewport with a TextureRect, load the original texture in it, apply
        // the shader, and read the resulting texture.
        TextureRect textureRect = new TextureRect
        {
            Texture = sourceTexture, Size = size, FlipH = flipH, Material = material
        };

        SubViewport subViewport = new SubViewport
        {
            Size = size, TransparentBg = true, RenderTargetUpdateMode = SubViewport.UpdateMode.Once
        };

        subViewport.AddChild(textureRect);
        ((SceneTree)Engine.GetMainLoop()).Root.AddChild(subViewport);

        // Cache the ViewportTexture according to the relic type, so these SubViewports are only instantiated once as
        // each canonical Potentia relic is initialized in ModelDB. Mutable copies then get the cached Viewport, and
        // thus don't create their own SubViewports. This prevents a memory leak where the game keeps creating more
        // SubViewport nodes without clearing any.
        ViewportTexture viewportTexture = subViewport.GetTexture();
        TextureCache[key] = viewportTexture;
        return viewportTexture;
    }
}