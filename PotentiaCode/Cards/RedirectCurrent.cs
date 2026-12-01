using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Potentia.PotentiaCode.Patches;
using Potentia.PotentiaCode.Powers;

namespace Potentia.PotentiaCode.Cards;

public class RedirectCurrent : PotentiaCard
{
    public RedirectCurrent() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        RechargeTracker.IsRechargeIncreasedOnUpgrade[this] = true;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RedirectCurrentPower>(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<EnergyVolley>(true)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await PowerCmd.Apply<RedirectCurrentPower>(choiceContext, Owner.Creature,
            DynamicVars.Power<RedirectCurrentPower>().BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => RechargeTracker.RechargeAmount[this] += 2;
    protected override void AfterDowngraded() => RechargeTracker.RechargeAmount[this] -= 2;
}