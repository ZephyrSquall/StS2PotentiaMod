using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Potentia.PotentiaCode.Cards;

public class EquivalentExchange() : PotentiaCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Unplayable), EnergyHoverTip
    ];

    private Func<CardModel, bool> CanBeSelected =>
        card => card != this && !card.EnergyCost.CostsX && !card.Keywords.Contains(CardKeyword.Unplayable);

    private bool HasEnoughCardsForSwap => PileType.Hand.GetPile(Owner).Cards.Count(CanBeSelected) >= 2;

    protected override bool ShouldGlowRedInternal => !HasEnoughCardsForSwap;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (HasEnoughCardsForSwap)
        {
            CardSelectorPrefs prefs = new(SelectionScreenPrompt, 2);
            List<CardModel> cards = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, CanBeSelected, this))
                .ToList();

            if (cards.Count == 2)
            {
                CardModel firstCard = cards[0];
                CardModel secondCard = cards[1];
                int firstCardCost = firstCard.EnergyCost.GetWithModifiers(CostModifiers.All);
                int secondCardCost = secondCard.EnergyCost.GetWithModifiers(CostModifiers.All);
                firstCard.EnergyCost.SetThisCombat(secondCardCost);
                secondCard.EnergyCost.SetThisCombat(firstCardCost);
            }
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}