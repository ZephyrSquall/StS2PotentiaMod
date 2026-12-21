using Godot;
using Potentia.PotentiaCode.Extensions;

namespace Potentia.PotentiaCode.Utilities;

// This class is used to recolor base game relics, potions, and energy icons, so assets can be taken directly from the
// base game and don't need to be distributed with this mod. (Card art is recolored too, but this is more complicated
// and already solved by the Art Roller mod).
internal static class TextureRecolorer
{
    private const float AlphaThreshold = 0.7f;

    internal enum TextureType
    {
        Icon,
        Outline,
        BigIcon
    }

    private static readonly Dictionary<(Type ModelType, TextureType textureType), Texture2D> TextureCache = new();

    private static readonly Shader HsvWithAlphaMaskShader =
        GD.Load<Shader>("hsv_with_alpha_mask.gdshader".ShaderPath());

    internal static Texture2D GetRecolor(Type modelType, TextureType textureType, Texture2D sourceTexture,
        float hueShift, float satMult, float valMult, bool flipH)
    {
        return GetRecolor(modelType, textureType, sourceTexture, hueShift, satMult, valMult, flipH, out _);
    }

    internal static Texture2D GetRecolor(Type modelType, TextureType textureType, Texture2D sourceTexture,
        float hueShift, float satMult, float valMult, bool flipH, out bool wasCached)
    {
        // If we've already applied this recolor before, it will be in the cache, so just get it from there.
        (Type ModelType, TextureType textureType) key = (modelType, textureType);
        if (TextureCache.TryGetValue(key, out Texture2D? cachedTexture))
        {
            wasCached = true;
            return cachedTexture;
        }

        wasCached = false;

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

        // Cache the ViewportTexture according to the model type, so these SubViewports are only instantiated once as
        // each canonical model is initialized in ModelDB. Mutable copies then get the cached Viewport, and thus don't
        // create their own SubViewports. This prevents a memory leak where the game keeps creating more SubViewport
        // nodes without clearing any.
        ViewportTexture viewportTexture = subViewport.GetTexture();
        TextureCache[key] = viewportTexture;
        return viewportTexture;
    }
}