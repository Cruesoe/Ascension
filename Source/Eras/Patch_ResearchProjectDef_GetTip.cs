using HarmonyLib;
using Verse;

namespace Ascension.Eras;

[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.GetTip))]
public static class Patch_ResearchProjectDef_GetTip
{
    public static void Postfix(ResearchProjectDef __instance, ref string __result)
    {
        string tip = EraLock.Tip(__instance);
        if (tip != null)
            __result = __result + "\n\n" + tip;
    }
}
