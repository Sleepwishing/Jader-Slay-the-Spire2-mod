using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.CardPools;
using Jader.Scripts;


namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public sealed class Tianhuang : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Tianhuang.png";

	protected override IEnumerable<DynamicVar> CanonicalVars => [new GoldVar(30)];
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

	public Tianhuang()
		: base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
		await PowerCmd.Apply<RoyaltiesPower>(base.Owner.Creature, base.DynamicVars.Gold.BaseValue, base.Owner.Creature, this);
	}

	protected override void OnUpgrade()
	{
		base.DynamicVars.Gold.UpgradeValueBy(5m);
	}
}
