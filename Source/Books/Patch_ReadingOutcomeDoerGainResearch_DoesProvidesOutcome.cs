using System.Collections.Generic;
using Ascension.Eras;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Books;

[HarmonyPatch(typeof(ReadingOutcomeDoerGainResearch), nameof(ReadingOutcomeDoerGainResearch.DoesProvidesOutcome))]
public static class Patch_ReadingOutcomeDoerGainResearch_DoesProvidesOutcome
{
    public static void Postfix(Dictionary<ResearchProjectDef, float> ___values, ref bool __result)
    {
        if (!__result)
            return;
        foreach (ResearchProjectDef project in ___values.Keys)
        {
            if (!project.IsFinished && !EraLock.Blocks(project))
                return;
        }
        __result = false;
    }
}
