using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Potentia.PotentiaCode.Cards;

public class BlastWave() : PotentiaCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new("Power", 2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromCard<ChokingCloud>()
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        int xValue = ResolveEnergyXValue();
        for (int i = 0; i < xValue; i++)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, play.Target, DynamicVars["Power"].BaseValue, Owner.Creature,
                this);
            await PowerCmd.Apply<VulnerablePower>(choiceContext, play.Target, DynamicVars["Power"].BaseValue,
                Owner.Creature, this);
        }

        if (CombatState == null) throw new InvalidOperationException("CombatState is null");
        if (play.IsLastInSeries) TransformIntoAfterPlay = CombatState.CreateCard<ChokingCloud>(Owner);
    }

    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation locationForCardPlay = base.GetResultLocationForCardPlay();
        if (locationForCardPlay.pileType == PileType.Discard) locationForCardPlay.pileType = PileType.Hand;
        return locationForCardPlay;
    }

    protected override void OnUpgrade() => DynamicVars["Power"].UpgradeValueBy(1);
}