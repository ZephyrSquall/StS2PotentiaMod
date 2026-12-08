using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Potentia.PotentiaCode.Powers;

public class OverchargedPower() : PotentiaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object InitInternalData() => new Data();

    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        if (amount > 0 && card.EnergyCost.CostsX && card.Owner.Creature == Owner)
        {
            int damage = amount * Amount;
            GetInternalData<Data>().damageAmountsForPlayedCards.Add(card, damage);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.IsLastInSeries &&
            GetInternalData<Data>().damageAmountsForPlayedCards.Remove(cardPlay.Card, out int damage))
        {
            Flash();
            await CreatureCmd.Damage(choiceContext, CombatState.HittableEnemies, damage, ValueProp.Unpowered, Owner);
        }
    }

    private class Data
    {
        public readonly Dictionary<CardModel, int> damageAmountsForPlayedCards = new();
    }
}