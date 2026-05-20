using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class EarthGift : CustomCardModel
{

	public override string PortraitPath => $"res://Jader/images/cards/Earthgift.png";

	protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [(IHoverTip)HoverTipFactory.FromCard<RawStone>()];

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Produce };

	public EarthGift()
		: base(0, CardType.Skill, CardRarity.Common, TargetType.Self, true)
	{
	}

	protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
        ArgumentNullException.ThrowIfNull(base.CombatState, "base.CombatState");
		await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
		for (int i = 0; i < base.DynamicVars.Cards.IntValue; i++)
		{
			await RawStone.CreateInHand(base.Owner, 1, base.CombatState);
			await Cmd.Wait(0.1f);
		}
	}

	protected override void OnUpgrade()
	{
		base.DynamicVars.Cards.UpgradeValueBy(1);
	}
}
