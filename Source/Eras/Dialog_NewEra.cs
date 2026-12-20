using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace Ascension.Eras;

// Shown once when a gateway raises the colony's era.
public class Dialog_NewEra : Window
{
    private const int Listed = 12;

    private readonly string title;
    private readonly string body;

    public override Vector2 InitialSize => new Vector2(520f, 460f);

    public Dialog_NewEra(TechLevel era)
    {
        doCloseButton = true;
        forcePause = true;
        absorbInputAroundWindow = true;
        title = "Ascension_NewEraTitle".Translate(era.ToStringHuman().CapitalizeFirst()).Resolve();
        var builder = new StringBuilder("Ascension_NewEraText".Translate(era.ToStringHuman()).Resolve());
        List<ResearchProjectDef> entries = EntryProjects(era);
        for (int i = 0; i < entries.Count && i < Listed; i++)
            builder.Append("\n  ").Append(entries[i].LabelCap.Resolve());
        if (entries.Count > Listed)
            builder.Append("\n  ").Append("Ascension_AndMore".Translate(entries.Count - Listed).Resolve());
        body = builder.ToString();
    }

    // The era's projects that need nothing else from the era.
    private static List<ResearchProjectDef> EntryProjects(TechLevel era)
    {
        var result = new List<ResearchProjectDef>();
        foreach (ResearchProjectDef project in EraTree.MembersOf(era))
        {
            if (!InEra(project.prerequisites, era) && !InEra(project.hiddenPrerequisites, era))
                result.Add(project);
        }
        result.SortBy(p => p.ResearchViewY);
        return result;
    }

    private static bool InEra(List<ResearchProjectDef> list, TechLevel era)
    {
        if (list == null)
            return false;
        foreach (ResearchProjectDef p in list)
        {
            if (EraTree.Counts(p) && EraTree.EraOf(p) == era)
                return true;
        }
        return false;
    }

    public override void DoWindowContents(Rect inRect)
    {
        Text.Font = GameFont.Medium;
        Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, 40f), title);
        Text.Font = GameFont.Small;
        Widgets.Label(new Rect(inRect.x, inRect.y + 46f, inRect.width, inRect.height - 46f - CloseButSize.y), body);
    }
}
