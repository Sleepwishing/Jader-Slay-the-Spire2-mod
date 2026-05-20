using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;

using Jader.Scripts;


namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public class Shoushan : CustomCardModel
{
    public override string PortraitPath => $"res://Jader/images/cards/Shoushan.png";
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Jade };
	protected override IEnumerable<IHoverTip> ExtraHoverTips => 
    [HoverTipFactory.FromCard<MinionSacrifice>(base.IsUpgraded), 
     HoverTipFactory.FromCard<MinionStrike>(base.IsUpgraded),
     HoverTipFactory.FromCard<MinionDiveBomb>(base.IsUpgraded),];

    public Shoushan()
		: base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
	{
	}
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
	{
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        
        ArgumentNullException.ThrowIfNull(base.CombatState, "base.CombatState");
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        List<CardModel> cards = 
        [base.CombatState.CreateCard<MinionStrike>(base.Owner), 
         base.CombatState.CreateCard<MinionSacrifice>(base.Owner), 
         base.CombatState.CreateCard<MinionDiveBomb>(base.Owner)];
         
        foreach (CardModel item in cards)
        {
            if (base.IsUpgraded)
            {
                CardCmd.Upgrade(item);
            }		
            await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Hand, addedByPlayer: true);
        }
	}
}