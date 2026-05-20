using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;

using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Jixue : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Jixue.png";
	public override bool CanBeGeneratedInCombat => false;

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

	protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
	 new HealVar(7m),
	 new EnergyVar(3)
	 ];

	public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [CardKeyword.Exhaust];

	public Jixue()
		: base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
		await CreatureCmd.Heal(base.Owner.Creature, base.DynamicVars.Heal.BaseValue);
		await PlayerCmd.GainEnergy(base.DynamicVars.Energy.BaseValue, base.Owner);

	}

	protected override void OnUpgrade()
	{
		base.DynamicVars.Heal.UpgradeValueBy(3m);
	}
}
