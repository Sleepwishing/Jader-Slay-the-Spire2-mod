using System;
using System.Collections.Generic;
using HarmonyLib;
using Jader.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;

namespace Jader.patches;
[HarmonyPatch(typeof(Glory), nameof(Glory.AllAncients), MethodType.Getter)]
public static class GloryAllAncientsPatch
{
    static void Postfix(ref IEnumerable<AncientEventModel> __result)
    {
        __result = [ ModelDb.AncientEvent<JadyZ>() ];
    }
}