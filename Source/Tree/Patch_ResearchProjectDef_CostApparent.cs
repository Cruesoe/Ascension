using HarmonyLib;
using UnityEngine;
using Verse;

namespace Ascension.Tree;

// Shows a whole number when the game's markup for research above the colony's era leaves a fraction.
// The real cost stays as it is, so finished research stays finished.
[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CostApparent), MethodType.Getter)]
public static class Patch_ResearchProjectDef_CostApparent
{
    public static void Postfix(ResearchProjectDef __instance, ref float __result)
    {
        if (__instance.baseCost > 0f)
            __result = Mathf.Ceil(__result - 0.01f);
    }
}
