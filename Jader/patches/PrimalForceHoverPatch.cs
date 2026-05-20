using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Jader.cards;

namespace Jader.patches;

[HarmonyPatch(typeof(PrimalForce), "get_ExtraHoverTips")]
public static class PrimalForceHoverPatch
{
	[HarmonyPostfix]
	private static void Postfix(PrimalForce __instance, ref IEnumerable<IHoverTip> __result)
	{
		List<IHoverTip> list = new List<IHoverTip>
		{
			HoverTipFactory.FromCard<RawStone>(((CardModel)__instance).IsUpgraded),
			HoverTipFactory.FromCard<GiantRock>(((CardModel)__instance).IsUpgraded),

		};
		__result = list;
	}
}
