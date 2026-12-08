using System.Diagnostics;
using System.Reflection;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.TextEffects;
using Potentia.PotentiaCode.Cards;
using Potentia.PotentiaCode.CombatHistoryEntries;
using Potentia.PotentiaCode.Hooks;
using Potentia.PotentiaCode.Utilities;
using Hook = MegaCrit.Sts2.Core.Hooks.Hook;

namespace Potentia.PotentiaCode.Patches;

[HarmonyPatch]
internal class RechargeDescriptionPatch
{
    private static MethodBase TargetMethod()
    {
        MethodInfo method =
            typeof(CardModel).GetMethod("GetDescriptionForPile", BindingFlags.NonPublic | BindingFlags.Instance) ??
            throw new MissingMethodException("Could not find GetDescriptionForPile method");
        return method;
    }

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> GetDescriptionForPileTranspiler(
        IEnumerable<CodeInstruction> instructions)
    {
        CodeMatcher codeMatcher = new CodeMatcher(instructions);

        // Add modifier text immediately before where added "Replay" text would go if the card also had Replay.
        codeMatcher.MatchStartForward(CodeMatch.Calls(() => default(CardModel)!.GetEnchantedReplayCount()))
            .ThrowIfInvalid("Could not find call to GetEnchantedReplayCount")
            // Load the "source" local variable onto the stack, which is index 5 in the raw IL.
            // Note the cardModel happens to already be the last thing on the stack before this instruction, so no need
            // to load that again.
            .InsertAndAdvance(CodeInstruction.LoadLocal(5))
            // Load the "previewType" argument onto the stack, which is index 2 in the raw IL (note that since this is
            // an instance method, argument 0 is "this", so the rest of the arguments are shifted down one index).
            .InsertAndAdvance(CodeInstruction.LoadArgument(2))
            // Load the "target" argument onto the stack, which is index 3 in the raw IL.
            .InsertAndAdvance(CodeInstruction.LoadArgument(3))
            .InsertAndAdvance(CodeInstruction.Call(() => TranspilerAddedCode(default!, default!, default, default)))
            // Store the top of the stack into the "source" local variable.
            .InsertAndAdvance(CodeInstruction.StoreLocal(5))
            // Load the cardModel onto the stack again to restore its original state before this patch.
            .InsertAndAdvance(CodeInstruction.LoadArgument(0));

        return codeMatcher.Instructions();
    }

    private static List<string> TranspilerAddedCode(CardModel cardModel, List<string> source,
        CardModel.DescriptionPreviewType previewType, Creature? target)
    {
        int recharge = PotentiaQueries.GetRecharge(cardModel, target);
        if (recharge > 0)
        {
            string formattedRechargeValue;
            if ((previewType == CardModel.DescriptionPreviewType.Upgrade || cardModel.UpgradePreviewType.IsPreview()) &&
                RechargeTracker.IsRechargeIncreasedOnUpgrade[cardModel])
                formattedRechargeValue = $"[green]{recharge}[/green]";
            else
            {
                int comparison = recharge - RechargeTracker.RechargeAmount[cardModel];
                formattedRechargeValue = StsTextUtilities.HighlightChangeText(recharge.ToString(), comparison);
            }

            LocString locString;
            if (cardModel.IsInCombat || cardModel.UpgradePreviewType == CardUpgradePreviewType.Combat)
            {
                locString = new LocString("static_hover_tips", "POTENTIA-RECHARGE.extraTextInCombat");
                locString.Add("Recharge", formattedRechargeValue);
                // Intentional integer division to ensure fractional amounts are rounded down, as is always supposed to
                // be the case in Slay the Spire 2.
                locString.Add("Energy", cardModel.EnergyCost.GetAmountToSpend() * recharge / 3);
            }
            else
            {
                locString = new LocString("static_hover_tips", "POTENTIA-RECHARGE.extraText");
                locString.Add("Recharge", formattedRechargeValue);
            }

            source.Add(locString.GetFormattedText());
        }

        return source;
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.HoverTips), MethodType.Getter)]
public class RechargeHoverTipPatch
{
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> HoverTipsGetterTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codeMatcher = new CodeMatcher(instructions);

        // Add modifier hover tip immediately before "Replay" hover tip.
        codeMatcher.MatchStartForward(CodeMatch.Calls(() => default(CardModel)!.GetEnchantedReplayCount()))
            .ThrowIfInvalid("Could not find call to GetEnchantedReplayCount")
            // Load the "list" local variable onto the stack, which is index 0 in the raw IL.
            // Note the cardModel happens to already be the last thing on the stack before this instruction, so no need
            // to load that again.
            .InsertAndAdvance(CodeInstruction.LoadLocal(0))
            .InsertAndAdvance(CodeInstruction.Call(() => TranspilerAddedCode(default!, default!)))
            // Store the top of the stack into the "list" local variable.
            .InsertAndAdvance(CodeInstruction.StoreLocal(0))
            // Load the cardModel onto the stack again to restore its original state before this patch.
            .InsertAndAdvance(CodeInstruction.LoadArgument(0));

        return codeMatcher.Instructions();
    }

    public static List<IHoverTip> TranspilerAddedCode(CardModel cardModel, List<IHoverTip> list)
    {
        int recharge = PotentiaQueries.GetRecharge(cardModel);
        if (recharge > 0)
        {
            LocString title = new LocString("static_hover_tips", "POTENTIA-RECHARGE_DYNAMIC.title");
            LocString description = new LocString("static_hover_tips", "POTENTIA-RECHARGE_DYNAMIC.description");
            description.Add("Recharge", recharge);
            list.Add(new HoverTip(title, description));

            // If the model already has 3 or more card Hover Tips, don't add a fourth as this will cause the Hover Tips
            // to scroll off the top of the screen. This is particularly relevant for Potentia cards that can add either
            // an Energy Volley, Quicksilver, or Choking Cloud to combat and thus preview all three cards.
            if (list.Count(h => h is CardHoverTip) < 3) list.Add(HoverTipFactory.FromCard<Dissipate>());
        }

        return list;
    }
}

// To help keep the actual Recharge amount identical to the preview value, we calculate and store the Recharge amount
// just before the card is played, then use this stored value just after the card is played. This prevents the Recharge
// amount from changing from its preview value due to things that happen during the card play, such as the enemy gaining
// the Conserve debuff.
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCardPlayed))]
internal class StoreRechargePatch
{
    [HarmonyPostfix]
    private static void BeforeCardPlayedPostfix(ref Task __result, ICombatState combatState, CardPlay cardPlay)
    {
        __result = AsyncWrapper(__result, combatState, cardPlay);
    }

    private static async Task AsyncWrapper(Task originalTask, ICombatState combatState, CardPlay cardPlay)
    {
        if (cardPlay.IsFirstInSeries)
            RechargeTracker.ModifiedRechargeAmountForThisCardPlay[cardPlay.Card] = PotentiaQueries.GetRecharge(
            cardPlay.Card, cardPlay.Target, cardPlay.Resources.EnergySpent,
            RechargeTracker.RechargeModifiersForThisCardPlay[cardPlay.Card]);

        await originalTask;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
internal class RegainEnergyPatch
{
    [HarmonyPostfix]
    private static void AfterCardPlayedPostfix(ref Task __result, ICombatState combatState, CardPlay cardPlay)
    {
        __result = AsyncWrapper(__result, combatState, cardPlay);
    }

    private static async Task AsyncWrapper(Task originalTask, ICombatState combatState, CardPlay cardPlay)
    {
        // We must only give the energy back after exactly one card play in a series. Otherwise, if a card with Recharge
        // has its play count increased by an effect like Replay or Echo Form, each individual play would Recharge
        // Energy, which goes against the idea that it's specifically spending Energy that triggers Recharge. We use
        // IsLastInSeries instead of IsFirstInSeries because of the precedent set by BlackHolePower.
        if (cardPlay.IsLastInSeries)
        {
            int recharge = RechargeTracker.ModifiedRechargeAmountForThisCardPlay[cardPlay.Card];
            if (recharge > 0)
            {
                // Intentional integer division to ensure fractional amounts are rounded down, as is always supposed to
                // be the case in Slay the Spire 2.
                int energy = (cardPlay.Resources.EnergySpent * recharge) / 3;
                await PlayerCmd.GainEnergy(energy, cardPlay.Card.Owner);

                if (energy >= 1)
                {
                    Dissipate dissipate = combatState.CreateCard<Dissipate>(cardPlay.Card.Owner);
                    dissipate.SetBaseVulnerable(energy);
                    await CardPileCmd.AddGeneratedCardToCombat(dissipate, PileType.Hand, cardPlay.Card.Owner);
                }

                CombatManager.Instance.History.Recharged(combatState, recharge, energy, cardPlay.Card.Owner);
                await PotentiaHooks.AfterRecharged(cardPlay.Card, recharge, energy);
            }

            // We delay calling AfterModifyingRecharge until after the card play because most models that call this use
            // it to remove themselves after modifying Recharge. We don't want this to happen until after the card play,
            // so effects that care about things like the number of debuffs on the enemy don't have that number suddenly
            // change mid-card play.
            List<IAfterModifyingRecharge> modifiers = RechargeTracker.RechargeModifiersForThisCardPlay[cardPlay.Card] ??
                                                      throw new UnreachableException(
                                                          "RechargeModifiersForThisCardPlay is null");
            foreach (IAfterModifyingRecharge modifier in modifiers)
                await modifier.AfterModifyingRecharge(cardPlay.Card);

            RechargeTracker.ModifiedRechargeAmountForThisCardPlay[cardPlay.Card] = 0;
            (RechargeTracker.RechargeModifiersForThisCardPlay[cardPlay.Card] ??
             throw new UnreachableException("RechargeModifiersForThisCardPlay is null")).Clear();
        }

        await originalTask;
    }
}

[HarmonyPatch(typeof(CardEnergyCost), nameof(CardEnergyCost.AfterCardPlayedCleanup))]
internal class ClearTemporaryRechargeAfterCardPlayed
{
    [HarmonyPrefix]
    private static void AfterCardPlayedCleanupPrefix(CardModel ____card)
    {
        RechargeTracker.RechargeAmountUntilPlayed[____card] = 0;
        RechargeTracker.RechargeAmountThisTurnOrUntilPlayed[____card] = 0;
    }
}

[HarmonyPatch(typeof(CardEnergyCost), nameof(CardEnergyCost.EndOfTurnCleanup))]
internal class ClearTemporaryRechargeAtEndOfTurn
{
    [HarmonyPrefix]
    private static void EndOfTurnCleanupPrefix(CardModel ____card)
    {
        RechargeTracker.RechargeAmountThisTurnOrUntilPlayed[____card] = 0;
    }
}

[HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.MutableClone))]
public class RechargeClonePatch
{
    [HarmonyPostfix]
    private static void MutableClonePostfix(AbstractModel __result, AbstractModel __instance)
    {
        if (__result is CardModel resultCardModel && __instance is CardModel instanceCardModel)
        {
            RechargeTracker.RechargeAmount[resultCardModel] = RechargeTracker.RechargeAmount[instanceCardModel];
            RechargeTracker.RechargeAmountUntilPlayed[resultCardModel] =
                RechargeTracker.RechargeAmountUntilPlayed[instanceCardModel];
            RechargeTracker.RechargeAmountThisTurnOrUntilPlayed[resultCardModel] =
                RechargeTracker.RechargeAmountThisTurnOrUntilPlayed[instanceCardModel];
            RechargeTracker.IsRechargeIncreasedOnUpgrade[resultCardModel] =
                RechargeTracker.IsRechargeIncreasedOnUpgrade[instanceCardModel];
        }
    }
}

public static class RechargeTracker
{
    public static readonly SpireField<CardModel, int> RechargeAmount = new(() => 0);
    public static readonly SpireField<CardModel, int> RechargeAmountUntilPlayed = new(() => 0);
    public static readonly SpireField<CardModel, int> RechargeAmountThisTurnOrUntilPlayed = new(() => 0);
    public static readonly SpireField<CardModel, bool> IsRechargeIncreasedOnUpgrade = new(() => false);

    public static readonly SpireField<CardModel, int> ModifiedRechargeAmountForThisCardPlay = new(() => 0);

    public static readonly SpireField<CardModel, List<IAfterModifyingRecharge>> RechargeModifiersForThisCardPlay =
        new(() => []);
}