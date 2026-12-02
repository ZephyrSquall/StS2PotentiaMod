using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Powers;

namespace Potentia.PotentiaCode.Patches;

// Getting Runic Battery to behave just like Well-Laid Plans for specific cards cannot be done without a patch. The
// ShouldFlush hook that WellLaidPlansPower uses only lets us choose whether to keep the entire Hand or not, and can't
// be used for specific cards. Having RunicBatteryPower just permanently give all cost X cards Retain is problematic
// when other effects might also modify a cards keywords afterwards. The next simplest option is to do a Postfix patch
// on CardModel.ShouldRetainThisTurn, but the return value from this is also used to determine whether the card should
// display the Retain keyword in its description. Using this Postfix like this to make cost X cards stay in the Hand
// will cause them to erroneously say they have Retain when they don't, which could also be problematic with other
// effects modifying keywords later. This leaves directly patching an additional per-card check into the logic for
// flushing the player's Hand as the only remaining option.
[HarmonyPatch(typeof(CombatManager), "FlushPlayerHand", MethodType.Async)]
internal class RetainCostXCardsPatch
{
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> TransformTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        MethodInfo shouldRetainThisTurnGetter =
            AccessTools.PropertyGetter(typeof(CardModel), nameof(CardModel.ShouldRetainThisTurn));

        CodeMatcher codeMatcher = new(instructions);

        // The return value from CardModel.ShouldRetainThisTurn is immediately used to determine whether to branch to a
        // new line. We intercept this return value and add one additional check for whether Runic Battery should make
        // the card be Retained.
        codeMatcher.MatchStartForward(CodeMatch.Calls(shouldRetainThisTurnGetter))
            .ThrowIfInvalid("Could not find call to CardModel.ShouldRetainThisTurn getter")
            .Advance()
            // Load the "card" local variable onto the stack, which is index 4 in the raw IL. The return value from
            // shouldRetainThisTurnGetter is already on the IL stack, so this gets included too.
            .InsertAndAdvance(CodeInstruction.LoadLocal(4))
            .InsertAndAdvance(CodeInstruction.Call(() => TranspilerAddedCode(default, default!)));
        // No further instructions are needed; TranspilerAddedCode returns a bool so this is immediately placed back
        // onto the IL stack, directly replacing the earlier return value that determines whether to branch to a new
        // line.

        return codeMatcher.Instructions();
    }

    private static bool TranspilerAddedCode(bool shouldRetainThisTurnResult, CardModel card)
    {
        return shouldRetainThisTurnResult || (card.EnergyCost.CostsX &&
                                              card.Owner.Creature.HasPower<RunicBatteryPower>());
    }
}