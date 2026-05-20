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
using MegaCrit.Sts2.Core.Models.Enchantments;

using Jader.Scripts;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Lazuli : CustomCardModel
{
	public override string PortraitPath => $"res://Jader/images/cards/Lazuli.png";
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };

    public Lazuli()
		: base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
	{
	}
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
		List<CardModel> cards = CardFactory.GetDistinctForCombat(base.Owner, from c in ModelDb.CardPool<DefectCardPool>().GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)
				where c.Rarity == CardRarity.Uncommon
				select c, 3, base.Owner.RunState.Rng.CombatCardGeneration).ToList();
		foreach (CardModel card in cards)
		{
			float roll = Owner.RunState.Rng.CombatCardGeneration.NextFloat(0f, 1f);
			if (roll < 0.25f)
			{
				CardCmd.Enchant<Adroit>(card, 2m);
			}
				
			else if (roll < 0.5f)
			{
				CardCmd.Enchant<Swift>(card, 1m);
			}
			else if (roll < 0.75f)
			{
				CardCmd.Enchant<Steady>(card, 1m);
			}
			else
			{
				CardCmd.Enchant<Sown>(card, 1m);
			}
		}
        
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