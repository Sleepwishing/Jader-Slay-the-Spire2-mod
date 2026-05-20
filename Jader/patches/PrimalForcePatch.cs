using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using Jader.cards;

namespace Jader.patches
{
    [HarmonyPatch(typeof(PrimalForce), "OnPlay")]
    public static class PrimalForcePatch
    {
        // 1. 显式标记 Prefix
        [HarmonyPrefix]
        private static bool Prefix(PrimalForce __instance, PlayerChoiceContext choiceContext, CardPlay cardPlay, ref Task __result)
        {
            // 2. 拦截原逻辑并运行自定义异步方法
            __result = ExecuteModifiedOnPlayAsync(__instance, choiceContext, cardPlay);
            return false;
        }

        private static async Task ExecuteModifiedOnPlayAsync(PrimalForce instance, PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            // 使用局部变量简化代码
            var owner = instance.Owner;
            var state = instance.CombatState;

            if (state == null || owner == null) return;

            // 播放释放动画
            await CreatureCmd.TriggerAnim(owner.Creature, "Cast", owner.Character.CastAnimDelay);

            // 获取当前手牌中可转化的攻击牌，ToList() 必不可少
            List<CardModel> hand = PileType.Hand.GetPile(owner).Cards
                .Where(c => c != null && c.IsTransformable && c.Type == CardType.Attack).ToList();

            if (hand.Count == 0) return;

            // 获取随机数生成器
            Rng rng = state.RunState.Rng.CombatCardGeneration;

            foreach (CardModel original in hand)
            {
                // 检查 original 是否还在手牌中，防止其他异步效果提前将其移除
                if (original == null) continue;

                float roll = rng.NextFloat(0f, 1f);
                CardModel newCard;

                // 你的概率逻辑
                if (roll < 0.33f)
                {
                    newCard = state.CreateCard<RawStone>(owner);
                }
                else
                {
                    newCard = state.CreateCard<GiantRock>(owner);
                }

                // 如果升级了，新卡也升级
                if (instance.IsUpgraded)
                {
                    CardCmd.Upgrade(newCard);
                }

                // 执行转化指令
                await CardCmd.Transform(original, newCard);
            }
        }
    }
}