using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.CardPools;
using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Hetian : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Hetian.png";

	protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<PlatingPower>(8m)];

	protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [
		HoverTipFactory.FromPower<PlatingPower>(),
		HoverTipFactory.Static(StaticHoverTip.Block)
    ];

	public Hetian()
		: base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await PowerCmd.Apply<PlatingPower>(base.Owner.Creature, base.DynamicVars["PlatingPower"].BaseValue, base.Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		base.DynamicVars["PlatingPower"].UpgradeValueBy(4m);
	}
}
