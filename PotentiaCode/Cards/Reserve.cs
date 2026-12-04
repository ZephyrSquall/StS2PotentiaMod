using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Potentia.PotentiaCode.Patches;

namespace Potentia.PotentiaCode.Cards;

public class Reserve : PotentiaCard
{
    public Reserve() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        RechargeTracker.IsRechargeIncreasedOnUpgrade[this] = true;
    }

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int xValue = ResolveEnergyXValue();
        for (int i = 0; i < xValue; i++)
            await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, DynamicVars.Energy.BaseValue,
                Owner.Creature, this);
    }

    protected override void OnUpgrade() => RechargeTracker.RechargeAmount[this] += 1;

    protected override void AfterDowngraded() => RechargeTracker.RechargeAmount[this] -= 1;
}