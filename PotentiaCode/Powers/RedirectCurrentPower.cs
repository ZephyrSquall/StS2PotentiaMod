using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Cards;

namespace Potentia.PotentiaCode.Powers;

public class RedirectCurrentPower() : PotentiaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<EnergyVolley>(true)];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature == Owner)
        {
            CardSelectorPrefs prefs = new(CardSelectorPrefs.TransformSelectionPrompt, Amount);
            foreach (CardModel original in await CardSelectCmd.FromHand(choiceContext, player, prefs, null, this))
            {
                CardModel replacement = CombatState.CreateCard<EnergyVolley>(player);
                CardCmd.Upgrade(replacement);
                await CardCmd.Transform(original, replacement);
            }
        }
    }
}