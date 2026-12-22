using Ascension.Eras;
using Ascension.Start;
using HarmonyLib;
using RimWorld;

namespace Ascension;

// An archonexus move resets research, but the colony keeps its era.
[HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ResetAllProgress))]
public static class Patch_ResearchManager_ResetAllProgress
{
    public static void Postfix(ResearchManager __instance)
    {
        Inflation.Inflation.Reset();
        StartResearch.FinishPassedGateways(__instance, ColonyEra.Current);
        EraLock.Invalidate();
    }
}
