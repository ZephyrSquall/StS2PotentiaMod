using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Character;
using Potentia.PotentiaCode.Patches;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Cards;

public class Tandem() : PotentiaCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Transform), HoverTipFactory.FromKeyword(PotentiaKeywords.Auto)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int xValue = ResolveEnergyXValue();

        // Skip bringing up the selection screen if X is 0 (otherwise a screen will come up asking the player to pick 0
        // cards).
        if (xValue > 0)
        {
            // Although CardCmd.Transform will call CardFactory.GetFilteredTransformationOptions internally, we can't
            // rely on this to do all our filtering as some of it is skipped if the original card is itself not a
            // Common, Uncommon, or Rare. So we do all filtering right here to ensure we generate a list of all Common,
            // Uncommon, and Rare Potentia cards that are allowed to be generated in this combat, and nothing else.
            IEnumerable<CardModel> transformOptions = ModelDb.CardPool<PotentiaCardPool>()
                .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
                .Where(c =>
                    (c.Rarity == CardRarity.Common || c.Rarity == CardRarity.Uncommon || c.Rarity == CardRarity.Rare) &&
                    c.CanBeGeneratedInCombat && c.IsAllowedInRun(Owner.RunState));

            CardSelectorPrefs prefs = new(CardSelectorPrefs.TransformSelectionPrompt, xValue);
            IEnumerable<CardTransformation> cardTransformations =
                (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, this)).Select(c =>
                    new CardTransformation(c, transformOptions));

            // Although CardCmd.Transform can accept multiple CardTransformations at once, we still call it one at a
            // time for every CardTransformation so they visually occur in sequence in the Hand instead of all at once.
            // This slower one-at-a-time method matches what GUARDS!!! and EntropyPower do visually if they Transform
            // multiple cards at once.
            foreach (CardTransformation cardTransformation in cardTransformations)
            {
                CardPileAddResult result = (await CardCmd.Transform(cardTransformation.Yield(),
                    Owner.RunState.Rng.CombatCardGeneration)).FirstOrDefault();

                if (result.success)
                {
                    AutoTracker.HasSingleTurnAuto[result.cardAdded] = true;
                    if (IsUpgraded) CardCmd.Upgrade(result.cardAdded);
                }
            }
        }
    }
}