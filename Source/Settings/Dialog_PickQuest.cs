using System.Collections.Generic;
using Ascension.Quests;
using RimWorld;
using UnityEngine;
using Verse;

namespace Ascension.Settings;

public class Dialog_PickQuest : Window
{
    private const float RowHeight = 28f;

    private readonly List<(QuestScriptDef def, string label)> all = new List<(QuestScriptDef, string)>();
    private readonly List<(QuestScriptDef def, string label)> shown = new List<(QuestScriptDef, string)>();
    private readonly QuickSearchWidget search = new QuickSearchWidget();
    private string lastFilter;
    private Vector2 scroll;

    public override Vector2 InitialSize => new Vector2(600f, 700f);

    public Dialog_PickQuest()
    {
        doCloseButton = true;
        doCloseX = true;
        absorbInputAroundWindow = true;
        foreach (QuestScriptDef def in DefDatabase<QuestScriptDef>.AllDefsListForReading)
        {
            if (AscensionMod.Settings.HoldFor(def.defName) == null && !QuestHolds.IsShipped(def.defName))
                all.Add((def, QuestNames.Label(def.defName)));
        }
        all.SortBy(q => q.label);
    }

    public override void DoWindowContents(Rect inRect)
    {
        search.OnGUI(new Rect(inRect.x, inRect.y, inRect.width, 30f));
        if (lastFilter != search.filter.Text)
        {
            lastFilter = search.filter.Text;
            shown.Clear();
            foreach (var q in all)
            {
                if (search.filter.Matches(q.label) || search.filter.Matches(q.def.defName))
                    shown.Add(q);
            }
        }
        Rect outRect = new Rect(inRect.x, inRect.y + 36f, inRect.width, inRect.height - 36f - CloseButSize.y - 10f);
        Rect view = new Rect(0f, 0f, outRect.width - 16f, shown.Count * RowHeight);
        Widgets.BeginScrollView(outRect, ref scroll, view);
        int first = Mathf.Max(0, (int)(scroll.y / RowHeight));
        int last = Mathf.Min(shown.Count, first + (int)(outRect.height / RowHeight) + 2);
        for (int i = first; i < last; i++)
        {
            Rect row = new Rect(0f, i * RowHeight, view.width, RowHeight);
            TooltipHandler.TipRegion(row, shown[i].def.defName);
            if (Widgets.ButtonText(row, shown[i].label, drawBackground: false))
            {
                SettingsPage.Add(shown[i].def);
                Close();
            }
        }
        Widgets.EndScrollView();
    }
}
