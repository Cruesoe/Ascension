using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Eras;

// Leaves out masteries into eras the world can't reach, once each time the game rebuilds its list.
[HarmonyPatch(typeof(MainTabWindow_Research), nameof(MainTabWindow_Research.VisibleResearchProjects), MethodType.Getter)]
public static class Patch_MainTabWindow_Research_VisibleResearchProjects
{
    public static void Prefix(List<ResearchProjectDef> ___cachedVisibleResearchProjects, out bool __state) =>
        __state = ___cachedVisibleResearchProjects == null;

    public static void Postfix(List<ResearchProjectDef> __result, bool __state)
    {
        if (__state)
            __result?.RemoveAll(p => WorldLimit.HidesGateway(p) && !Find.ResearchManager.IsCurrentProject(p));
    }
}
