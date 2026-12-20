using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Potions;

namespace Potentia.PotentiaCode.Patches;

// See Potentia.PotentiaCode.Relics.PotentiaRelic for why these patches are needed.
[HarmonyPatch(typeof(PotionModel))]
public static class CustomPotionImagePatches
{
    [HarmonyPatch(nameof(PotionModel.Image), MethodType.Getter)]
    [HarmonyPostfix]
    public static void ImagePostfix(PotionModel __instance, ref Texture2D __result)
    {
        if (__instance is PotentiaPotion potentiaPotion) __result = potentiaPotion.GetRecoloredImage();
    }

    [HarmonyPatch(nameof(PotionModel.Outline), MethodType.Getter)]
    [HarmonyPostfix]
    public static void OutlinePostfix(PotionModel __instance, ref Texture2D? __result)
    {
        if (__instance is PotentiaPotion potentiaPotion) __result = potentiaPotion.GetRecoloredOutline();
    }

    [HarmonyPatch(nameof(PotionModel.LargeImage), MethodType.Getter)]
    [HarmonyPostfix]
    public static void LargeImagePostfix(PotionModel __instance, ref Texture2D __result)
    {
        if (__instance is PotentiaPotion potentiaPotion) __result = potentiaPotion.GetRecoloredLargeImage();
    }
}