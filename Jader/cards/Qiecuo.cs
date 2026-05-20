using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Random;
using Jader.Scripts;
using Jader.cards;

namespace Jader.cards;

[Pool(typeof(TokenCardPool))]
public sealed class Qiecuo : CustomCardModel
{
    public override string PortraitPath => $"res://Jader/images/cards/Qiecuo.png";
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { JadeTag.Produce };

	public Qiecuo()
		: base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true)
	{
	}

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            var owner = base.Owner;
            var state = base.CombatState;

            if (state == null || owner == null) return;

            await CreatureCmd.TriggerAnim(owner.Creature, "Cast", owner.Character.CastAnimDelay);

            List<CardModel> hand = PileType.Hand.GetPile(owner).Cards
                .Where((CardModel card) => card.Tags.Contains(JadeTag.Rock) && card.IsTransformable && card.Type == CardType.Attack).ToList();

            if (hand.Count == 0) return;

            Rng rng = state.RunState.Rng.CombatCardGeneration;

            foreach (CardModel original in hand)
            {
                if (original == null) continue;

                float roll = rng.NextFloat(0f, 1f);
                CardModel newCard;

                // 你的概率逻辑
                if (roll < 0.148f)
                {
                    newCard = state.CreateCard<RawStone>(owner);
                }
                else if (roll < 0.148f + 0.148f)
                {
                    newCard = state.CreateCard<Emerald>(owner);
                }
                else if (roll < 0.148f * 3)
                {
                    newCard = state.CreateCard<Hetian>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f)
                {
                    newCard = state.CreateCard<Xiuyu>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 2)
                {
                    newCard = state.CreateCard<Dushan>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 3)
                {
                    newCard = state.CreateCard<Lvsong>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 4)
                {
                    newCard = state.CreateCard<Jixue>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 5)
                {
                    newCard = state.CreateCard<Opal>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 5 + 0.036f)
                {
                    newCard = state.CreateCard<Shoushan>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 5 + 0.036f * 2)
                {
                    newCard = state.CreateCard<Tianhuang>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 5 + 0.036f * 3)
                {
                    newCard = state.CreateCard<Lazuli>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 5 + 0.036f * 4)
                {
                    newCard = state.CreateCard<Changhua>(owner);
                }
                else if (roll < 0.148f * 3 + 0.067f * 5 + 0.036f * 5)
                {
                    newCard = state.CreateCard<Charoite>(owner);
                }
                else
                {
                    newCard = state.CreateCard<Qingtian>(owner);
                }
                

                // 如果升级了，新卡也升级
                if (base.IsUpgraded)
                {
                    CardCmd.Upgrade(newCard);
                }

                // 执行转化指令
                await CardCmd.Transform(original, newCard);
            }
        }
}
