using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Potentia.PotentiaCode.Cards;

public class JumpStart() : PotentiaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0), new CalculationExtraVar(1),
        new CalculatedVar("CalculatedEnergy").WithMultiplier((card, _) =>
        {
            // if (card.Pile == null) return 0;
            int energySpentThisTurn = CombatManager.Instance.History.Entries.OfType<EnergySpentEntry>()
                .Where(e => e.HappenedThisTurn(card.CombatState) && e.Actor.Player == card.Owner)
                .Sum(c => c.Amount);
            CardPlay? currentCardPlay = CombatManager.Instance.History.Entries.OfType<CardPlayStartedEntry>()
                .LastOrDefault(e =>
                    e.HappenedThisTurn(card.CombatState) && e.Actor.Player == card.Owner && e.CardPlay.Card == card)
                ?.CardPlay;
            if (currentCardPlay != null && !CombatManager.Instance.History.Entries.OfType<CardPlayFinishedEntry>()
                    .Any(e => e.HappenedThisTurn(card.CombatState) && e.Actor.Player == card.Owner &&
                              e.CardPlay == currentCardPlay))
                energySpentThisTurn -= currentCardPlay.Resources.EnergySpent;

            if (card.Owner.PlayerCombatState == null)
                throw new InvalidOperationException("card.Owner.PlayerCombatState is null");
            energySpentThisTurn = Math.Min(energySpentThisTurn, card.Owner.PlayerCombatState.MaxEnergy);
            return energySpentThisTurn;
        })
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await PlayerCmd.GainEnergy(((CalculatedVar)DynamicVars["CalculatedEnergy"]).Calculate(play.Target),
            play.Card.Owner);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}