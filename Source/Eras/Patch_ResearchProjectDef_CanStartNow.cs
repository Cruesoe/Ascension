using HarmonyLib;
using Verse;

namespace Ascension.Eras;

[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CanStartNow), MethodType.Getter)]
public static class Patch_ResearchProjectDef_CanStartNow
{
    public static void Postfix(ResearchProjectDef __instance, ref bool __result)
    {
        if (__result && EraLock.Blocks(__instance))
            __result = false;
    }
}
