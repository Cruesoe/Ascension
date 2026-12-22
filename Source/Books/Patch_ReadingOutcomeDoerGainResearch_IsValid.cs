using Ascension.Eras;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Books;

// New schematics leave out masteries and research from later eras.
[HarmonyPatch(typeof(ReadingOutcomeDoerGainResearch), "IsValid")]
public static class Patch_ReadingOutcomeDoerGainResearch_IsValid
{
    public static void Postfix(ResearchProjectDef project, ref bool __result)
    {
        if (__result && (EraTree.IsGateway(project, out _) || EraLock.LockedByEra(project)))
            __result = false;
    }
}
