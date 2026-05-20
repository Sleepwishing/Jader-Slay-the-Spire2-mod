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
using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Emerald : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Emerald.png";

	protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(3, ValueProp.Move),new RepeatVar(6)];



	protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

	public Emerald()
		: base(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).WithHitCount(base.DynamicVars.Repeat.IntValue).FromCard(this)
			.TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
	}


	protected override void OnUpgrade()
	{
		base.EnergyCost.UpgradeBy(-1);
	}
}
