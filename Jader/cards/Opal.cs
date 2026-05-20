using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Models;

using Jader.Scripts;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Opal : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Opal.png";

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };
	public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    public Opal()
		: base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
	{
	}
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		List<CardModel> cards = CardFactory.GetDistinctForCombat(base.Owner, ModelDb.CardPool<ColorlessCardPool>().GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)
				, 3, base.Owner.RunState.Rng.CombatCardGeneration).ToList();
        
		if (base.IsUpgraded)
		{
			CardCmd.Upgrade(cards, CardPreviewStyle.HorizontalLayout);
		}
		CardModel cardModel = await CardSelectCmd.FromChooseACardScreen(choiceContext, cards, base.Owner, canSkip: true);
		if (cardModel != null)
		{
			await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Hand, addedByPlayer: true);
		}
	}
}