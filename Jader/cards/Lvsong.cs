using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Jader.powers;

using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Lvsong : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Lvsong.png";
	protected override IEnumerable<DynamicVar> CanonicalVars => [ new BlockVar(10, ValueProp.Move)];

    public Lvsong()
		: base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true)
	{
	}

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
		await PowerCmd.Apply<LvsongPower>(base.Owner.Creature, 1m, base.Owner.Creature, this);
		
	}
	protected override void OnUpgrade()
	{
		base.DynamicVars.Block.UpgradeValueBy(4m);
	}

}