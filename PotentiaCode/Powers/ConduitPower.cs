using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Powers;

public class ConduitPower() : PotentiaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(PotentiaKeywords.Auto), HoverTipFactory.FromKeyword(CardKeyword.Retain)
    ];

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        CardModel card = play.Card;
        if (card.Owner.Creature == Owner && card.Type == CardType.Attack)
        {
            Flash();
            CardCmd.ApplyKeyword(card, PotentiaKeywords.Auto);
        }

        return Task.CompletedTask;
    }
}