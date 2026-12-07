using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Patches;

namespace Potentia.PotentiaCode.Cards;

public class Polarity : PotentiaCard
{
    public Polarity() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        RechargeTracker.RechargeAmount[this] = 2;
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Quicksilver>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        // We must store the Status cards in a list before enumerating, because we will be modifying the Hand during
        // enumeration.
        List<CardModel> statusesInHand =
            PileType.Hand.GetPile(Owner).Cards.Where(c => c.Type == CardType.Status).ToList();
        foreach (CardModel card in statusesInHand)
        {
            CardPileAddResult? result = await CardCmd.TransformTo<Quicksilver>(card);
            if (IsUpgraded && result != null && result.Value.success) CardCmd.Upgrade(result.Value.cardAdded);
        }
    }
}