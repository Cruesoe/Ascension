using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using Verse;

namespace Ascension.Tree;

// The research window shows every tab in the def database; tabs left with no project are taken out of it after loading.
[StaticConstructorOnStartup]
public static class HideEmptyTabs
{
    static HideEmptyTabs()
    {
        const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Static;
        var list = typeof(DefDatabase<ResearchTabDef>).GetField("defsList", Flags)?.GetValue(null) as List<ResearchTabDef>;
        var byName = typeof(DefDatabase<ResearchTabDef>).GetField("defsByName", Flags)?.GetValue(null) as Dictionary<string, ResearchTabDef>;
        if (list == null || byName == null)
        {
            Log.Warning("[Ascension] Research tab list not found; empty research tabs stay visible.");
            return;
        }
        var used = new HashSet<ResearchTabDef>(DefDatabase<ResearchProjectDef>.AllDefsListForReading.Select(p => p.tab));
        foreach (var tab in list.Where(t => !used.Contains(t)).ToList())
        {
            list.Remove(tab);
            byName.Remove(tab.defName);
        }
    }
}
