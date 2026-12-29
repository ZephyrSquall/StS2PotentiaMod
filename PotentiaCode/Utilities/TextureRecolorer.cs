using Godot;
using Potentia.PotentiaCode.Extensions;

namespace Potentia.PotentiaCode.Utilities;

// This class is used to recolor base game relics, potions, and energy icons, so assets can be taken directly from the
// base game and don't need to be distributed with this mod. (Card art is recolored too, but this is more complicated
// and already solved by the Art Roller mod).
internal static class TextureRecolorer
{
    private const float AlphaThreshold = 0.7f;

    private static readonly Shader HsvWithAlphaMaskShader =
        GD.Load<Shader>("hsv_with_alpha_mask.gdshader".ShaderPath());

    // Ultimately, textures are loaded from a path to a Godot Resource. Since we're recoloring base-game assets, we
    // don't bundle our own assets in the mod, so these paths initially point to nothing. This function handles applying
    // the recolor and saving it to the path the first time this mod tries to load a recolor, and simply skips straight
    // to loading the already-saved recolor on every subsequent load. Note that applying the recolor only the first time
    // is important to prevent a memory leak, as the process of applying the recolor adds new nodes to the scene tree.
    internal static string GetRecolorPath(string path, Texture2D sourceTexture, float hueShift, float satMult,
        float valMult, bool flipH)
    {
        if (!ResourceLoader.Exists(path))
        {
            Texture2D texture = GetRecolor(sourceTexture, hueShift, satMult, valMult, flipH);
            texture.TakeOverPath(path);
        }

        return path;
    }

    private static Texture2D GetRecolor(Texture2D sourceTexture, float hueShift, float satMult, float valMult,
        bool flipH)
    {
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

        ViewportTexture viewportTexture = subViewport.GetTexture();
        return viewportTexture;
    }
}