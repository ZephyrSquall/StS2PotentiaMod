using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Potentia.PotentiaCode.Cards;

public class OilUp() : PotentiaCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Soot>(), HoverTipFactory.FromCard<Slimed>(),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState == null) throw new InvalidOperationException("CombatState is null");
        await CardPileCmd.AddGeneratedCardToCombat(CombatState.CreateCard<Soot>(Owner), PileType.Hand, Owner);

        CardSelectorPrefs prefs = new(CardSelectorPrefs.TransformSelectionPrompt, DynamicVars.Cards.IntValue);
        foreach (CardModel original in await CardSelectCmd.FromHand(choiceContext, Owner, prefs, null, this))
        {
            CardPileAddResult? result = await CardCmd.TransformTo<Slimed>(original);
            if (result != null && result.Value.success) result.Value.cardAdded.SetToFreeThisCombat();
        }
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}