using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Potentia.PotentiaCode.Powers;

public class EnergyCyclonePower() : PotentiaPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        Decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (amount != 0 && power.GetTypeForAmount(amount) == PowerType.Debuff && power.Owner == Owner &&
            applier == Applier && Applier != null && power is not ITemporaryPower)
        {
            // Much like Zilch, Energy Cyclone should not trigger on itself being applied. See ZilchPower for more
            // details.
            decimal actualEnergyCycloneAmount = Amount;
            if (power is EnergyCyclonePower) actualEnergyCycloneAmount -= amount;
            if (actualEnergyCycloneAmount > 0)
            {
                Flash();
                await CreatureCmd.Damage(choiceContext, Owner, actualEnergyCycloneAmount, ValueProp.Unpowered, Applier);
            }
        }
    }
}