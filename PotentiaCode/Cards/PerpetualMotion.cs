using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Potentia.PotentiaCode.Patches;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Cards;

public class PerpetualMotion() : PotentiaCard(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(12, ValueProp.Move), new("Recharge", 1), new("RechargeThreshold", 2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        PotentiaHoverTips.Recharge(), HoverTipFactory.FromCard<Dissipate>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        int xValue = ResolveEnergyXValue();
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .WithHitCount(xValue)
            .FromCard(this, play)
            .Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (RechargeTracker.RechargeAmount[this] + RechargeTracker.RechargeAmountUntilPlayed[this] +
            RechargeTracker.RechargeAmountThisTurnOrUntilPlayed[this] <= DynamicVars["RechargeThreshold"].IntValue)
            RechargeTracker.RechargeAmount[this] += DynamicVars["Recharge"].IntValue;
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}