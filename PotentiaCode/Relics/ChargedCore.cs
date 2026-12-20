using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using Potentia.PotentiaCode.Cards;
using Potentia.PotentiaCode.Hooks;
using Potentia.PotentiaCode.Utilities;

namespace Potentia.PotentiaCode.Relics;

public class ChargedCore : PotentiaRelic, IModifyRecharge
{
    protected override string IconBaseName => ModelDb.Relic<CrackedCore>().Id.Entry.ToLowerInvariant();
    protected override float H => 0.5f;
    protected override float S => 0.1f;
    protected override float V => 2.0f;
    protected override bool FlipH => true;

    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Recharge", 1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        PotentiaHoverTips.Recharge(), HoverTipFactory.FromCard<Dissipate>()
    ];

    public override RelicModel? GetUpgradeReplacement()
    {
        return ModelDb.Relic<ImbuedCore>();
    }

    private bool HasSpentEnergyOnXCardThisTurn =>
        CombatManager.Instance.History.CardPlaysStarted.Any(e =>
            e.HappenedThisTurn(Owner.Creature.CombatState) && e.CardPlay.Player == Owner &&
            e.CardPlay.Resources.EnergySpent > 0 && e.CardPlay.Card.EnergyCost.CostsX);

    public int ModifyRecharge(CardModel card, int energySpent, int recharge, Creature? target)
    {
        if (card.Owner == Owner && card.EnergyCost.CostsX && energySpent > 0 && !HasSpentEnergyOnXCardThisTurn)
            return recharge + DynamicVars["Recharge"].IntValue;
        return recharge;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.IsLastInSeries && HasSpentEnergyOnXCardThisTurn) Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(Owner.Creature)) Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }
}