using Ascension.Eras;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Books;

// Reading adds no progress to a project the book can't see, so locked research waits for its era.
[HarmonyPatch(typeof(ReadingOutcomeDoerGainResearch), "IsProjectVisible")]
public static class Patch_ReadingOutcomeDoerGainResearch_IsProjectVisible
{
    public static void Postfix(ResearchProjectDef project, ref bool __result)
    {
        if (__result && !project.IsFinished && EraLock.Blocks(project))
            __result = false;
    }
}
