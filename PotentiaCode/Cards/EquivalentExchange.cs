using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Potentia.PotentiaCode.Cards;

public class EquivalentExchange() : PotentiaCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [EnergyHoverTip];

    private Func<CardModel, bool> CanBeSelected =>
        card => card != this && !card.EnergyCost.CostsX && !card.Keywords.Contains(CardKeyword.Unplayable);

    private bool HasEnoughCardsForExchange => PileType.Hand.GetPile(Owner).Cards.Count(CanBeSelected) >= 2;

    protected override bool ShouldGlowRedInternal => !HasEnoughCardsForExchange;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (HasEnoughCardsForExchange)
        {
            LocString firstSelectionScreenPrompt = new("cards", Id.Entry + ".firstSelectionScreenPrompt");
            DynamicVars.AddTo(firstSelectionScreenPrompt);
            CardSelectorPrefs firstPrefs = new(firstSelectionScreenPrompt, 1);
            CardModel? firstCard = (await CardSelectCmd.FromHand(choiceContext, Owner, firstPrefs, CanBeSelected, this))
                .FirstOrDefault();
            if (firstCard == null) return;

            LocString secondSelectionScreenPrompt = new("cards", Id.Entry + ".secondSelectionScreenPrompt");
            DynamicVars.AddTo(secondSelectionScreenPrompt);
            CardSelectorPrefs secondPrefs = new(secondSelectionScreenPrompt, 1);
            CardModel? secondCard =
                (await CardSelectCmd.FromHand(choiceContext, Owner, secondPrefs,
                    c => c != firstCard && CanBeSelected(c), this)).FirstOrDefault();
            if (secondCard == null) return;

            firstCard.EnergyCost.AddThisCombat(-DynamicVars.Energy.IntValue);
            secondCard.EnergyCost.AddThisCombat(1);
        }
    }

    protected override void OnUpgrade() => DynamicVars.Energy.UpgradeValueBy(1);
}