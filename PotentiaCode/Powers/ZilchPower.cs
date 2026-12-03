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

    protected override object InitInternalData() => new Data();

    public override Task BeforePowerAmountChanged(PowerModel power, decimal amount, Creature target, Creature? applier,
        CardModel? cardSource)
    {
        if (amount != 0 && power.GetTypeForAmount(amount) == PowerType.Debuff && target == Owner &&
            applier == Applier && power is not ITemporaryPower)
            GetInternalData<Data>().blockAmountsForAppliedDebuffs.Add(power, Amount);

        return Task.CompletedTask;
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        Decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (GetInternalData<Data>().blockAmountsForAppliedDebuffs.Remove(power, out int block) && Applier != null)
        {
            Flash();
            await CreatureCmd.GainBlock(Applier, block, ValueProp.Unpowered, null);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (Owner.Side == side) await PowerCmd.Remove(this);
    }

    private class Data
    {
        public readonly Dictionary<PowerModel, int> blockAmountsForAppliedDebuffs = new();
    }
}