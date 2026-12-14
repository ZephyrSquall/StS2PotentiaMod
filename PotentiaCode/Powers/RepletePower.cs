using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Cards;
using Potentia.PotentiaCode.Hooks;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Powers;

public class RepletePower() : PotentiaPower, IModifyRecharge
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // This is a constant to ensure the value is synced with the Replete card.
    public const int EnergyThreshold = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(EnergyThreshold)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        PotentiaHoverTips.Recharge(), HoverTipFactory.FromCard<Dissipate>()
    ];

    private bool HasSpentRequiredEnergyOnCardThisTurn =>
        CombatManager.Instance.History.CardPlaysStarted.Any(e =>
            e.HappenedThisTurn(Owner.CombatState) && e.CardPlay.Player.Creature == Owner &&
            e.CardPlay.Resources.EnergySpent >= DynamicVars.Energy.IntValue);

    // The amount to Recharge is locked in before the card play, so this power doesn't have to worry about modifying the
    // Recharge of the Replete card that applied it if that Replete somehow cost 3 or more Energy.
    public int ModifyRecharge(CardModel card, int energySpent, int recharge, Creature? target)
    {
        return card.Owner.Creature == Owner && energySpent >= DynamicVars.Energy.IntValue &&
               !HasSpentRequiredEnergyOnCardThisTurn
            ? recharge + Amount
            : recharge;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (!HasSpentRequiredEnergyOnCardThisTurn) StartPulsing();
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.IsLastInSeries && HasSpentRequiredEnergyOnCardThisTurn) StopPulsing();
        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner)) StartPulsing();
        return Task.CompletedTask;
    }
}