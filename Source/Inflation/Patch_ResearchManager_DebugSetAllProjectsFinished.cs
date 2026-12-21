using HarmonyLib;
using RimWorld;

namespace Ascension.Inflation;

[HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.DebugSetAllProjectsFinished))]
public static class Patch_ResearchManager_DebugSetAllProjectsFinished
{
    public static void Prefix() => Inflation.AddAll();
}
