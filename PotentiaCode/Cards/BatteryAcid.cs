using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Potentia.PotentiaCode.Patches;
using Potentia.PotentiaCode.Powers;

namespace Potentia.PotentiaCode.Cards;

public class BatteryAcid : PotentiaCard
{
    public BatteryAcid() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
        RechargeTracker.IsRechargeIncreasedOnUpgrade[this] = true;
    }

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ShockPower>(2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ShockPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int xValue = ResolveEnergyXValue();
        for (int i = 0; i < xValue; i++)
        {
            if (CombatState == null) throw new InvalidOperationException("CombatState is null");
            Creature? target = Owner.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
            if (target != null)
                await PowerCmd.Apply<ShockPower>(choiceContext, target, DynamicVars.Power<ShockPower>().BaseValue,
                    Owner.Creature, this);
        }
    }

    protected override void OnUpgrade() => RechargeTracker.RechargeAmount[this] += 1;

    protected override void AfterDowngraded() => RechargeTracker.RechargeAmount[this] -= 1;
}