using Ascension.Basics;
using Ascension.Eras;
using Ascension.Quests;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension;

[HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.FinishProject))]
public static class Patch_ResearchManager_FinishProject
{
    public static void Postfix(ResearchProjectDef proj, Pawn researcher, bool doCompletionLetter)
    {
        EraLock.Invalidate();
        if (BasicUnlocksState.Ready && BasicUnlocks.IsBasic(proj))
            BasicUnlocks.RefreshPawns();
        if (EraTree.IsGateway(proj, out TechLevel target))
            Ascend.To(target, showWindow: true);
        QuestHolds.ResearchFinished(proj);
        if (doCompletionLetter)
            QuestOnResearch.Finished(proj, researcher);
    }
}
