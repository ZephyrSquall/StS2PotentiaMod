using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Potentia.PotentiaCode.Cards;

public class JumpStart() : PotentiaCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    protected override bool ShouldGlowRedInternal
    {
        get
        {
            if (Owner.PlayerCombatState == null) throw new InvalidOperationException("Owner.PlayerCombatState is null");
            return Owner.PlayerCombatState.Energy >= Owner.PlayerCombatState.MaxEnergy;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (Owner.PlayerCombatState == null) throw new InvalidOperationException("Owner.PlayerCombatState is null");
        int energyDifference = Owner.PlayerCombatState.MaxEnergy - Owner.PlayerCombatState.Energy;
        switch (Math.Sign(energyDifference))
        {
            case -1:
                await PlayerCmd.LoseEnergy(-energyDifference, Owner);
                break;
            case 1:
                await PlayerCmd.GainEnergy(energyDifference, Owner);
                break;
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}