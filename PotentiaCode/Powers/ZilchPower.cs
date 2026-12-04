using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Potentia.PotentiaCode.Powers;

public class ZilchPower() : PotentiaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        Decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (amount != 0 && power.GetTypeForAmount(amount) == PowerType.Debuff && power.Owner == Owner &&
            applier == Applier && Applier != null && power is not ITemporaryPower)
        {
            // Zilch should not trigger on itself being applied. However, if the enemy already had Zilch, the amount it
            // had already should still give Block, but not the extra amount being applied right now. We handle this by
            // checking if the applied power is Zilch, and if so, subtract the amount getting applied right now.
            decimal actualZilchAmount = Amount;
            if (power is ZilchPower) actualZilchAmount -= amount;
            if (actualZilchAmount > 0)
            {
                Flash();
                await CreatureCmd.GainBlock(Applier, actualZilchAmount, ValueProp.Unpowered, null);
            }
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (Owner.Side == side) await PowerCmd.Remove(this);
    }
}