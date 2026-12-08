using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Potentia.PotentiaCode.Powers;

public class ConservationOfEnergyPower() : PotentiaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public const int EnergyThreshold = 1;
    public const int Multiplier = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(EnergyThreshold), new("BoostedAmount", 3)
    ];

    protected override object InitInternalData() => new Data();

    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        if (card.Owner.Creature == Owner && (card.EnergyCost.CostsX || card.HasStarCostX))
            GetInternalData<Data>().energySpentOnPlayedCards.Add(card, amount);

        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature == Owner && (cardPlay.Card.EnergyCost.CostsX || cardPlay.Card.HasStarCostX))
            Flash();

        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.IsLastInSeries) GetInternalData<Data>().energySpentOnPlayedCards.Remove(cardPlay.Card);

        return Task.CompletedTask;
    }

    public override int ModifyXValue(CardModel card, int originalValue)
    {
        if (card.Owner.Creature == Owner)
        {
            int energySpent = GetInternalData<Data>().energySpentOnPlayedCards.GetValueOrDefault(card);
            return energySpent == 1 ? originalValue + DynamicVars["BoostedAmount"].IntValue : originalValue + Amount;
        }

        return originalValue;
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (power == this) DynamicVars["BoostedAmount"].BaseValue = Amount * Multiplier;

        return Task.CompletedTask;
    }

    private class Data
    {
        public readonly Dictionary<CardModel, int> energySpentOnPlayedCards = new();
    }
}