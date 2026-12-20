using HarmonyLib;
using RimWorld;
using RimWorld.QuestGen;

namespace Ascension.Quests;

[HarmonyPatch(typeof(QuestScriptDef), nameof(QuestScriptDef.CanRun), typeof(Slate), typeof(IIncidentTarget))]
public static class Patch_QuestScriptDef_CanRun
{
    public static void Postfix(QuestScriptDef __instance, ref bool __result)
    {
        if (__result && QuestHolds.IsHeld(__instance))
            __result = false;
    }
}
