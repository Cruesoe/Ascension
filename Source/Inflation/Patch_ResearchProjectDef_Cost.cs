using HarmonyLib;
using Verse;

namespace Ascension.Inflation;

[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.Cost), MethodType.Getter)]
public static class Patch_ResearchProjectDef_Cost
{
    public static void Postfix(ResearchProjectDef __instance, ref float __result) => __result = Inflation.Apply(__instance, __result);
}
