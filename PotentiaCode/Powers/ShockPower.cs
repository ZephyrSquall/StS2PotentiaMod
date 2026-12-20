using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace Potentia.PotentiaCode.Powers;

public class ShockPower() : PotentiaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    protected override object InitInternalData() => new Data();

    public override Task AfterEnergySpent(CardModel card, int amount)
    {
        if (amount > 0 && (card.Owner.Creature == Applier ||
                           Owner.Powers.Any(p => p is ShockingGraspPower && p.Applier == Applier)))
        {
            // Each entry in damageAmountsForPlayedCards is a card that has already had energy spent on it but has not
            // yet decremented Shock's Amount yet (e.g. because a card auto-played another card). We want the Shock
            // amount to reflect that each time energy is spent, Shock is decreased, so subtract 1 from the Amount for
            // each card already in damageAmountsForPlayedCards.
            int actualShockAmount = Amount - GetInternalData<Data>().damageAmountsForPlayedCards.Count;
            int damage = amount * actualShockAmount;
            GetInternalData<Data>().damageAmountsForPlayedCards.Add(card, damage);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // If the Applier is dead (possible if Potentia applies Shocking Grasp to an enemy so allies can trigger its
        // Shock, and then dies), the Damage command wouldn't deal any damage anyway because the source of the damage
        // cannot deal damage anymore. But the animations would still play, so this must still be skipped in that case.
        if (cardPlay.IsLastInSeries &&
            GetInternalData<Data>().damageAmountsForPlayedCards.Remove(cardPlay.Card, out int damage) &&
            Applier != null && Applier.IsAlive)
        {
            // Energy Potion effect
            NCombatRoom.Instance?.PlaySplashVfx(Owner, new Color("f2e35c"));
            await Cmd.Wait(0.2f);
            await CreatureCmd.Damage(choiceContext, Owner, damage, ValueProp.Unpowered, Applier);

            if (Owner.IsAlive && (Applier == null || !Applier.HasPower<ShortCircuitPower>()))
                await PowerCmd.Decrement(this);
        }
    }

    private class Data
    {
        public readonly Dictionary<CardModel, int> damageAmountsForPlayedCards = new();
    }
}