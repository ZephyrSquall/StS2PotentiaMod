using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Relics;

namespace Potentia.PotentiaCode.Patches;

// See Potentia.PotentiaCode.Relics.PotentiaRelic for why these patches are needed.
[HarmonyPatch(typeof(RelicModel))]
public static class CustomRelicIconPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(RelicModel.Icon), MethodType.Getter)]
    public static void IconPostfix(RelicModel __instance, ref Texture2D __result)
    {
        if (__instance is PotentiaRelic potentiaRelic) __result = potentiaRelic.GetRecoloredIcon(__result);
    }

    [HarmonyPatch(nameof(RelicModel.IconOutline), MethodType.Getter)]
    [HarmonyPostfix]
    public static void IconOutlinePostfix(RelicModel __instance, ref Texture2D __result)
    {
        if (__instance is PotentiaRelic potentiaRelic) __result = potentiaRelic.GetFlippedOutline(__result);
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(RelicModel.BigIcon), MethodType.Getter)]
    public static void BigIconPostfix(RelicModel __instance, ref Texture2D __result)
    {
        if (__instance is PotentiaRelic potentiaRelic) __result = potentiaRelic.GetRecoloredBigIcon(__result);
    }
}