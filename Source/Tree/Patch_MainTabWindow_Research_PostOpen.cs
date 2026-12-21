using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Tree;

// Leaves tabs with no project the player can see out of the research window's tab row.
[HarmonyPatch(typeof(MainTabWindow_Research), nameof(MainTabWindow_Research.PostOpen))]
public static class Patch_MainTabWindow_Research_PostOpen
{
    private static readonly FieldInfo Tabs = AccessTools.Field(typeof(MainTabWindow_Research), "tabs");
    private static readonly FieldInfo TabDef = AccessTools.Field(AccessTools.Inner(typeof(MainTabWindow_Research), "ResearchTabRecord"), "def");

    public static void Postfix(MainTabWindow_Research __instance)
    {
        if (__instance.GetType() != typeof(MainTabWindow_Research) || Tabs?.GetValue(__instance) is not IList tabs || TabDef == null)
            return;
        var shown = new HashSet<ResearchTabDef> { __instance.CurTab };
        foreach (ResearchProjectDef project in __instance.VisibleResearchProjects)
            shown.Add(project.tab);
        for (int i = tabs.Count - 1; i >= 0; i--)
        {
            if (!shown.Contains((ResearchTabDef)TabDef.GetValue(tabs[i])))
                tabs.RemoveAt(i);
        }
    }
}
