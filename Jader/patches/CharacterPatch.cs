using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models;
using Jader.cards;

namespace Jader.patches;

public class Patch_StartingDeck
{
    // 游戏启动时自动执行补丁
    public static void Init()
    {
        var harmony = new Harmony("Jader.StartingDeck");
        harmony.PatchAll();
    }
}

// 补丁目标：Ironclad 类的 StartingDeck 属性
[HarmonyPatch(typeof(Ironclad))]
[HarmonyPatch(nameof(Ironclad.StartingDeck), MethodType.Getter)]
public static class Ironclad_StartingDeck_Patch
{
    // 替换原始方法
    [HarmonyPrefix]
    static bool Prefix(ref IEnumerable<CardModel> __result)
    {
        // ======================
        // 在这里自定义初始卡组
        // ======================
        __result = new List<CardModel>()
        {
            // ==============================================
            // 你可以在这里加你的自定义卡！例子：
            // ModelDb.Card<RawStone>(),
            // ModelDb.Card<Emerald>(),
            // ==============================================
            ModelDb.Card<EarthGift>(),
            ModelDb.Card<Qiecuo>(),
            ModelDb.Card<Lapidary>(),
            ModelDb.Card<Bash>(),
        };

        // 跳过原始方法
        return false;
    }
}

[HarmonyPatch(typeof(Silent))]
[HarmonyPatch(nameof(Silent.StartingDeck), MethodType.Getter)]
public static class Silent_StartingDeck_Patch
{
    // 替换原始方法
    [HarmonyPrefix]
    static bool Prefix(ref IEnumerable<CardModel> __result)
    {
        // ======================
        // 在这里自定义初始卡组
        // ======================
        __result = new List<CardModel>()
        {
            // ==============================================
            // 你可以在这里加你的自定义卡！例子：
            // ModelDb.Card<RawStone>(),
            // ModelDb.Card<Emerald>(),
            // ==============================================
            ModelDb.Card<EarthGift>(),
            ModelDb.Card<Qiecuo>(),
            ModelDb.Card<Lapidary>(),
            ModelDb.Card<Neutralize>(),
            ModelDb.Card<Survivor>(),
        };

        // 跳过原始方法
        return false;
    }
}

[HarmonyPatch(typeof(Defect))]
[HarmonyPatch(nameof(Defect.StartingDeck), MethodType.Getter)]
public static class Defect_StartingDeck_Patch
{
    // 替换原始方法
    [HarmonyPrefix]
    static bool Prefix(ref IEnumerable<CardModel> __result)
    {
        // ======================
        // 在这里自定义初始卡组
        // ======================
        __result = new List<CardModel>()
        {
            // ==============================================
            // 你可以在这里加你的自定义卡！例子：
            // ModelDb.Card<RawStone>(),
            // ModelDb.Card<Emerald>(),
            // ==============================================
            ModelDb.Card<EarthGift>(),
            ModelDb.Card<Qiecuo>(),
            ModelDb.Card<Lapidary>(),
            ModelDb.Card<Zap>(),
            ModelDb.Card<Dualcast>(),
        };

        // 跳过原始方法
        return false;
    }
}

[HarmonyPatch(typeof(Regent))]
[HarmonyPatch(nameof(Regent.StartingDeck), MethodType.Getter)]
public static class Regent_StartingDeck_Patch
{
    // 替换原始方法
    [HarmonyPrefix]
    static bool Prefix(ref IEnumerable<CardModel> __result)
    {
        // ======================
        // 在这里自定义初始卡组
        // ======================
        __result = new List<CardModel>()
        {
            // ==============================================
            // 你可以在这里加你的自定义卡！例子：
            // ModelDb.Card<RawStone>(),
            // ModelDb.Card<Emerald>(),
            // ==============================================
            ModelDb.Card<EarthGift>(),
            ModelDb.Card<Qiecuo>(),
            ModelDb.Card<Lapidary>(),
           	ModelDb.Card<FallingStar>(),
		    ModelDb.Card<Venerate>()
        };

        // 跳过原始方法
        return false;
    }
}

[HarmonyPatch(typeof(Necrobinder))]
[HarmonyPatch(nameof(Necrobinder.StartingDeck), MethodType.Getter)]
public static class Necrobinder_StartingDeck_Patch
{
    // 替换原始方法
    [HarmonyPrefix]
    static bool Prefix(ref IEnumerable<CardModel> __result)
    {
        // ======================
        // 在这里自定义初始卡组
        // ======================
        __result = new List<CardModel>()
        {
            // ==============================================
            // 你可以在这里加你的自定义卡！例子：
            // ModelDb.Card<RawStone>(),
            // ModelDb.Card<Emerald>(),
            // ==============================================
            ModelDb.Card<EarthGift>(),
            ModelDb.Card<Qiecuo>(),
            ModelDb.Card<Lapidary>(),
            ModelDb.Card<Bodyguard>(),
		    ModelDb.Card<Unleash>()
        };

        // 跳过原始方法
        return false;
    }
}