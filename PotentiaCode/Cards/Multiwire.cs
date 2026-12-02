using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Potentia.PotentiaCode.Patches;

namespace Potentia.PotentiaCode.Cards;

public class Multiwire : PotentiaCard
{
    public Multiwire() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        RechargeTracker.IsRechargeIncreasedOnUpgrade[this] = true;
    }

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int xValue = ResolveEnergyXValue();
        IGrouping<int, CardModel>? items = PileType.Hand.GetPile(Owner)
            .Cards.Where(c => c.Type != CardType.Status && !c.Keywords.Contains(CardKeyword.Unplayable))
            .GroupBy(c => !c.EnergyCost.CostsX ? c.EnergyCost.GetResolved() : 999999999)
            .OrderBy(g => g.Key)
            .FirstOrDefault();
        if (items != null)
        {
            CardModel? card = Owner.RunState.Rng.CombatCardSelection.NextItem(items);
            if (card != null) card.BaseReplayCount += xValue;
        }
    }

    protected override void OnUpgrade() => RechargeTracker.RechargeAmount[this] += 1;

    protected override void AfterDowngraded() => RechargeTracker.RechargeAmount[this] -= 1;
}