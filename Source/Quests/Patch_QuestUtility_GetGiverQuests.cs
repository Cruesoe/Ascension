using System.Collections.Generic;
using HarmonyLib;
using RimWorld;

namespace Ascension.Quests;

// Traders, beggars, books and scanners pick from this list without asking CanRun.
[HarmonyPatch(typeof(QuestUtility), nameof(QuestUtility.GetGiverQuests))]
public static class Patch_QuestUtility_GetGiverQuests
{
    public static void Postfix(ref IEnumerable<QuestScriptDef> __result)
    {
        var all = new List<QuestScriptDef>(__result);
        List<QuestScriptDef> open = all.FindAll(quest => !QuestHolds.IsHeld(quest));
        // Scanners fail on an empty list, so with every quest held none is left out.
        __result = open.Count > 0 ? open : all;
    }
}
