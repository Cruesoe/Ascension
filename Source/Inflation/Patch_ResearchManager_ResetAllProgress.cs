using HarmonyLib;
using RimWorld;

namespace Ascension.Inflation;

[HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ResetAllProgress))]
public static class Patch_ResearchManager_ResetAllProgress
{
    public static void Postfix() => Inflation.Reset();
}
