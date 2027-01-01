using System.Collections.Generic;
using Ascension.Eras;
using Ascension.Quests;
using Ascension.Tree;
using RimWorld;
using UnityEngine;
using Verse;

namespace Ascension.Settings;

public static class SettingsPage
{
    private const float RowHeight = 30f;
    private const float FieldWidth = 90f;

    private sealed class EraRow
    {
        public TechLevel era;
        public string label;
        public string buffer;
    }

    private sealed class GatewayRow
    {
        public string defName;
        public string label;
        public string tip;
        public string buffer;
    }

    private sealed class QuestRow
    {
        public string quest;
        public string label;
        public TechLevel shippedEra;
        public bool added;
    }

    // Lifetime: until defs reload; quests also when holds are added or removed.
    private static List<EraRow> eras;
    private static List<GatewayRow> gateways;
    private static List<QuestRow> quests;
    private static string[] rateLabels;
    private static string[] eraNames;
    private static readonly Listing_Standard Listing = new Listing_Standard();
    private static Vector2 scroll;
    private static float viewHeight = 1200f;

    public static void Clear()
    {
        eras = null;
        gateways = null;
        quests = null;
        rateLabels = null;
        eraNames = null;
    }

    private static void Build()
    {
        AscensionSettings settings = AscensionMod.Settings;
        if (eras == null)
        {
            eras = new List<EraRow>();
            for (TechLevel era = TechLevel.Animal; era <= TechLevel.Archotech; era++)
            {
                if (EraTree.MembersOf(era).Count == 0)
                    continue;
                eras.Add(new EraRow
                {
                    era = era,
                    label = "Ascension_EraRow".Translate(era.ToStringHuman().CapitalizeFirst(), EraTree.MembersOf(era).Count, EraTree.TotalCost(era).ToString("F0")).Resolve(),
                    buffer = settings.Multiplier(era).ToString("0.##"),
                });
            }
            gateways = new List<GatewayRow>();
            var sorted = new List<ResearchProjectDef>(EraTree.Gateways);
            sorted.SortBy(g => (int)g.techLevel);
            foreach (ResearchProjectDef gateway in sorted)
            {
                Pacing.DefaultGatewayCosts.TryGetValue(gateway.defName, out int standard);
                gateways.Add(new GatewayRow
                {
                    defName = gateway.defName,
                    label = gateway.LabelCap,
                    tip = "Ascension_GatewayCostTip".Translate(standard).Resolve(),
                    buffer = settings.gatewayCosts.TryGetValue(gateway.defName, out int chosen) && chosen > 0 ? chosen.ToString() : standard.ToString(),
                });
            }
        }
        if (eraNames == null)
        {
            eraNames = new string[EraTree.LevelCount];
            for (TechLevel era = TechLevel.Undefined; era <= TechLevel.Archotech; era++)
                eraNames[(int)era] = era.ToStringHuman().CapitalizeFirst();
        }
        if (rateLabels == null)
        {
            rateLabels = new string[AscensionSettings.MaxInflationRate + 1];
            rateLabels[0] = Strings.Get("InflationOff");
            for (int i = 1; i < rateLabels.Length; i++)
                rateLabels[i] = "Ascension_InflationRate".Translate(i).Resolve();
        }
        if (quests == null)
        {
            quests = new List<QuestRow>();
            foreach (QuestHold hold in QuestHolds.ShippedHolds)
                quests.Add(new QuestRow { quest = hold.quest, label = QuestNames.Label(hold.quest), shippedEra = hold.era });
            foreach (QuestHoldSetting setting in settings.questHolds)
            {
                if (setting.added && !QuestHolds.IsShipped(setting.quest) && DefDatabase<QuestScriptDef>.GetNamedSilentFail(setting.quest) != null)
                    quests.Add(new QuestRow { quest = setting.quest, label = QuestNames.Label(setting.quest), added = true });
            }
        }
    }

    public static void Draw(Rect inRect)
    {
        Build();
        AscensionSettings settings = AscensionMod.Settings;
        Rect view = new Rect(0f, 0f, inRect.width - 16f, viewHeight);
        Widgets.BeginScrollView(inRect, ref scroll, view);
        Listing_Standard listing = Listing;
        listing.Begin(view);

        listing.CheckboxLabeled(Strings.Get("Eras"), ref settings.eras);
        listing.Label(Strings.Get("ErasHint"));
        bool eraSettings = settings.eras;
        listing.GapLine();
        listing.Label(Strings.Get("CostsHeading"));
        listing.Label(Strings.Get("CostsHint"));
        foreach (EraRow row in eras)
        {
            Rect line = listing.GetRect(RowHeight);
            Widgets.Label(line.LeftPart(0.7f), row.label);
            Rect field = new Rect(line.xMax - FieldWidth, line.y, FieldWidth, line.height);
            string typed = Widgets.TextField(field, row.buffer);
            if (typed != row.buffer)
            {
                row.buffer = typed;
                if (float.TryParse(typed, out float value) && value > 0f)
                    settings.multipliers[row.era] = value;
            }
        }
        listing.GapLine();
        float gatewaysTop = listing.CurHeight;
        GUI.enabled = eraSettings;
        GUI.color = eraSettings ? Color.white : Color.gray;
        listing.Label(Strings.Get("GatewaysHeading"));
        foreach (GatewayRow row in gateways)
        {
            Rect line = listing.GetRect(RowHeight);
            Widgets.Label(line.LeftPart(0.7f), row.label);
            Rect field = new Rect(line.xMax - FieldWidth, line.y, FieldWidth, line.height);
            TooltipHandler.TipRegion(field, row.tip);
            string typed = Widgets.TextField(field, row.buffer);
            if (typed != row.buffer)
            {
                row.buffer = typed;
                if (int.TryParse(typed, out int value) && value > 0)
                    settings.gatewayCosts[row.defName] = value;
            }
        }
        GUI.enabled = true;
        NoteOff(listing, view.width, gatewaysTop, eraSettings);
        GUI.color = ColorLibrary.Yellow;
        listing.Label(Strings.Get("RestartNeeded"));
        GUI.color = Color.white;

        listing.GapLine();
        listing.Label(Strings.Get("InflationHeading"));
        listing.Label(Strings.Get("InflationHint"));
        Rect rateLine = listing.GetRect(RowHeight);
        Widgets.Label(rateLine.LeftPart(0.3f), rateLabels[Mathf.Clamp(settings.inflationRate, 0, AscensionSettings.MaxInflationRate)]);
        settings.inflationRate = Mathf.RoundToInt(Widgets.HorizontalSlider(rateLine.RightPart(0.65f), settings.inflationRate, 0f, AscensionSettings.MaxInflationRate, middleAlignment: true, roundTo: 1f));

        listing.GapLine();
        float questsTop = listing.CurHeight;
        GUI.enabled = eraSettings;
        GUI.color = eraSettings ? Color.white : Color.gray;
        listing.Label(Strings.Get("QuestsHeading"));
        listing.Label(Strings.Get("QuestsHint"));
        QuestRow removed = null;
        foreach (QuestRow row in quests)
        {
            QuestHoldSetting setting = settings.HoldFor(row.quest);
            bool enabled = setting?.enabled ?? true;
            TechLevel era = setting?.era ?? row.shippedEra;
            Rect line = listing.GetRect(RowHeight);
            Rect check = new Rect(line.x, line.y + 3f, 24f, 24f);
            bool was = enabled;
            Widgets.Checkbox(check.position, ref enabled, disabled: !eraSettings);
            Rect eraButton = new Rect(line.xMax - 150f - (row.added ? 34f : 0f), line.y, 150f, line.height);
            Rect label = new Rect(line.x + 30f, line.y, eraButton.x - line.x - 34f, line.height);
            Widgets.Label(label, row.label);
            TooltipHandler.TipRegion(label, row.quest);
            if (Widgets.ButtonText(eraButton, eraNames[(int)era], active: eraSettings))
                Find.WindowStack.Add(new FloatMenu(EraOptions(row)));
            if (row.added && eraSettings && Widgets.ButtonImage(new Rect(line.xMax - 28f, line.y + 3f, 24f, 24f), TexButton.Delete))
                removed = row;
            if (was != enabled)
            {
                Ensure(row).enabled = enabled;
                QuestHolds.Rebuild();
            }
        }
        if (removed != null)
        {
            settings.questHolds.RemoveAll(h => h.quest == removed.quest);
            QuestHolds.Rebuild();
            quests = null;
        }
        Rect add = listing.GetRect(RowHeight);
        add.width = Mathf.Min(add.width, 200f);
        if (Widgets.ButtonText(add, Strings.Get("AddQuest"), active: eraSettings))
            Find.WindowStack.Add(new Dialog_PickQuest());
        GUI.enabled = true;
        GUI.color = Color.white;
        NoteOff(listing, view.width, questsTop, eraSettings);

        listing.End();
        viewHeight = listing.CurHeight + 20f;
        Widgets.EndScrollView();
    }

    private static void NoteOff(Listing_Standard listing, float width, float top, bool on)
    {
        if (!on)
            TooltipHandler.TipRegion(new Rect(0f, top, width, listing.CurHeight - top), Strings.Get("NeedsEras"));
    }

    private static QuestHoldSetting Ensure(QuestRow row)
    {
        AscensionSettings settings = AscensionMod.Settings;
        QuestHoldSetting setting = settings.HoldFor(row.quest);
        if (setting == null)
        {
            setting = new QuestHoldSetting { quest = row.quest, era = row.shippedEra, added = row.added };
            settings.questHolds.Add(setting);
        }
        return setting;
    }

    private static List<FloatMenuOption> EraOptions(QuestRow row)
    {
        var options = new List<FloatMenuOption>();
        for (TechLevel era = TechLevel.Neolithic; era <= TechLevel.Archotech; era++)
        {
            TechLevel chosen = era;
            options.Add(new FloatMenuOption(eraNames[(int)era], () =>
            {
                Ensure(row).era = chosen;
                QuestHolds.Rebuild();
            }));
        }
        return options;
    }

    public static void Add(QuestScriptDef quest)
    {
        AscensionSettings settings = AscensionMod.Settings;
        if (settings.HoldFor(quest.defName) != null)
            return;
        settings.questHolds.Add(new QuestHoldSetting { quest = quest.defName, era = TechLevel.Medieval, added = true });
        QuestHolds.Rebuild();
        quests = null;
    }
}
