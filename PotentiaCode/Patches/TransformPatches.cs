using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Random;
using Potentia.PotentiaCode.CombatHistoryEntries;
using Potentia.PotentiaCode.Hooks;

namespace Potentia.PotentiaCode.Patches;

[HarmonyPatch]
internal class AddTransformHookPatch
{
    // There are multiple overloads of Transform, which all ultimately call through to one particular Transform overload
    // that handles every possible overload. Get that particular handle-everything overload.
    private static readonly MethodInfo transformOverload = AccessTools.Method(typeof(CardCmd),
        nameof(CardCmd.Transform), [typeof(IEnumerable<CardTransformation>), typeof(Rng), typeof(CardPreviewStyle)]);

    private static MethodBase TargetMethod()
    {
        return AccessTools.AsyncMoveNext(transformOverload);
    }

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> TransformTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo combinedMethod = AccessTools.Method(typeof(AddTransformHookPatch), nameof(TranspilerAddedCode));

        CodeMatcher codeMatcher = new CodeMatcher(instructions);

        // To get the game to run our added method asynchronously, bundle it together with an already-existing async
        // method call, in this case Hook.AfterCardGeneratedForCombat. This is pretty much exactly the hook we want,
        // except we want the AfterCardTransformedForCombat hook to run exclusively here and not for any other way of
        // creating cards.
        codeMatcher
            .MatchStartForward(CodeMatch.Calls(() => Hook.AfterCardGeneratedForCombat(default!, default!, default)))
            .ThrowIfInvalid("Could not find call to Hook.AfterCardGeneratedForCombat")
            // Advance to just before the awaiter.
            .MatchStartForward(CodeMatch.Calls(() => default(Task)!.GetAwaiter()))
            .ThrowIfInvalid("Could not find Hook.AfterCardGeneratedForCombat's awaiter")
            // Load cardPileAddResult onto the stack.
            .InsertAndAdvance(CodeInstruction.LoadLocal(37))
            // The Task returned from Hook.AfterCardGeneratedForCombat is on the stack, ready to be used by the awaiter.
            // But first, use this Task along with the cardPileAddResult to create a new Task that wraps the original
            // Task, so that is used by the awaiter instead. We intentionally do not await TranspilerAddedCode right
            // here in the transpiler, so disable the warning about not doing so.
#pragma warning disable CS4014
            .InsertAndAdvance(CodeInstruction.Call(() => TranspilerAddedCode(default!, default)));
#pragma warning restore CS4014

        return codeMatcher.Instructions();
    }

    public static async Task TranspilerAddedCode(Task originalTask, CardPileAddResult cardPileAddResult)
    {
        // Finish performing the original Task
        await originalTask;

        // In the Transform method, owner is simply calculated from cardAdded.Owner. Presumably this is because there is
        // no way in the base game for a player to Transform a card owned by another player, so the Transform method
        // assumes the card owner is the one who must have caused the Transformation. Hence, to avoid giving the false
        // impression that the one responsible for Transforming the card can be different from cardAdded.Owner, the
        // owner argument is intentionally omitted from CardTransformedEntry and AfterCardTransformedForCombat.
        if (cardPileAddResult.cardAdded.CombatState == null)
            throw new InvalidOperationException("cardPileAddResult.cardAdded.CombatState is null");
        ICombatState combatState = cardPileAddResult.cardAdded.CombatState;
        CardModel cardAdded = cardPileAddResult.cardAdded;

        CombatManager.Instance.History.CardTransformed(combatState, cardAdded);
        await PotentiaHooks.AfterCardTransformedForCombat(combatState, cardAdded);
    }
}