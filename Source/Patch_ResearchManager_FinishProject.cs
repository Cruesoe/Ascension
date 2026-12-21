using Ascension.Eras;
using Ascension.Quests;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension;

[HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.FinishProject))]
public static class Patch_ResearchManager_FinishProject
{
    // Before the costs it reads while finishing: once listed, the project keeps its base cost.
    public static void Prefix(ResearchProjectDef proj) => Inflation.Inflation.Add(proj);

    public static void Postfix(ResearchProjectDef proj, Pawn researcher, bool doCompletionLetter)
    {
        EraLock.Invalidate();
        if (EraTree.IsGateway(proj, out TechLevel target))
            Ascend.To(target, showWindow: true, celebrate: doCompletionLetter);
        QuestHolds.ResearchFinished(proj);
        if (doCompletionLetter)
            QuestOnResearch.Finished(proj, researcher);
    }
}
