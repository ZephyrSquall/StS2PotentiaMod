using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Potentia.PotentiaCode.CombatHistoryEntries;
using Potentia.PotentiaCode.Hooks;
using Potentia.PotentiaCode.Patches;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Cards;

public class CriticalMeltdown : PotentiaCard, IAfterRecharged
{
    public CriticalMeltdown() : base(9, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
        RechargeTracker.IsRechargeIncreasedOnUpgrade[this] = true;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(45, ValueProp.Move), new EnergyVar(3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        PotentiaHoverTips.Recharge(), HoverTipFactory.FromCard<Dissipate>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState == null) throw new InvalidOperationException("CombatState is null");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play)
            .TargetingAllOpponents(CombatState)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => RechargeTracker.RechargeAmount[this] += 2;

    protected override void AfterDowngraded() => RechargeTracker.RechargeAmount[this] -= 2;

    private int TimesRechargedEnergyThisCombat =>
        CombatManager.Instance.History.Entries.OfType<RechargedEntry>()
            .Count(e => e.Actor == Owner.Creature && e.Energy >= 1);

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this && !IsClone)
            EnergyCost.AddThisCombat(-TimesRechargedEnergyThisCombat * DynamicVars.Energy.IntValue);
        return Task.CompletedTask;
    }

    public Task AfterRecharged(CardModel card, int recharge, int energy)
    {
        if (card.Owner == Owner && energy >= 1) EnergyCost.AddThisCombat(-DynamicVars.Energy.IntValue);
        return Task.CompletedTask;
    }
}