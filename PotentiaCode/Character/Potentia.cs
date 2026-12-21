using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Potentia.PotentiaCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Potentia.PotentiaCode.Cards;
using Potentia.PotentiaCode.Relics;

namespace Potentia.PotentiaCode.Character;

public class Potentia : PlaceholderCharacterModel
{
    public const string CharacterId = "Potentia";

    public static readonly Color Color = new("ffff00");
    
    public override string PlaceholderID => "defect";

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 70;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<Strike>(),
        ModelDb.Card<Strike>(),
        ModelDb.Card<Strike>(),
        ModelDb.Card<Strike>(),
        ModelDb.Card<Strike>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Pollute>(),
        ModelDb.Card<OffloadPotential>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<ChargedCore>()
    ];
    
    public override Color EnergyLabelOutlineColor => new Color("004f04");

    public override Color DialogueColor => new Color("590700");

    public override VfxColor SpeechBubbleColor => VfxColor.Gold;

    public override Color MapDrawingColor => new Color("ffff00");

    public override Color RemoteTargetingLineColor => new Color("ffff00");

    public override Color RemoteTargetingLineOutline => new Color("ffff00");

    public override float DreadBgBrightness => 0.45f;

    public override float DreadBgContrast => 1.5f;

    public override Color DreadNameColor => new Color("ffff00c0");
    
    public override CardPoolModel CardPool => ModelDb.CardPool<PotentiaCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<PotentiaRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<PotentiaPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}