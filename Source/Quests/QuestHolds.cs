using System.Collections.Generic;
using Ascension.Eras;
using Ascension.Settings;
using RimWorld;
using Verse;

namespace Ascension.Quests;

public static class QuestHolds
{
    public sealed class Active
    {
        public QuestScriptDef quest;
        public TechLevel era;
        public FloatRange firstDelayDays;
    }

    // Lifetime: session; rebuilt when the settings change or defs reload.
    private static readonly Dictionary<QuestScriptDef, Active> ByQuest = new Dictionary<QuestScriptDef, Active>();
    private static readonly List<QuestHold> Shipped = new List<QuestHold>();
    private static bool built;

    public static List<QuestHold> ShippedHolds
    {
        get
        {
            EnsureBuilt();
            return Shipped;
        }
    }

    public static bool IsShipped(string quest) => ShippedHolds.Exists(h => h.quest == quest);

    public static void Rebuild() => built = false;

    private static void EnsureBuilt()
    {
        if (built)
            return;
        built = true;
        ByQuest.Clear();
        Shipped.Clear();
        AscensionSettings settings = AscensionMod.Settings;
        bool holding = AscensionMod.ErasOn;
        foreach (QuestHoldDef def in DefDatabase<QuestHoldDef>.AllDefsListForReading)
        {
            foreach (QuestHold hold in def.holds)
            {
                QuestScriptDef quest = DefDatabase<QuestScriptDef>.GetNamedSilentFail(hold.quest);
                if (quest == null)
                    continue;
                Shipped.Add(hold);
                QuestHoldSetting changed = settings.HoldFor(hold.quest);
                if (!holding || (changed != null && !changed.enabled))
                    continue;
                ByQuest[quest] = new Active { quest = quest, era = changed?.era ?? hold.era, firstDelayDays = hold.firstDelayDays };
            }
        }
        foreach (QuestHoldSetting added in settings.questHolds)
        {
            if (!holding || !added.added || !added.enabled)
                continue;
            QuestScriptDef quest = DefDatabase<QuestScriptDef>.GetNamedSilentFail(added.quest);
            if (quest != null && !ByQuest.ContainsKey(quest))
                ByQuest[quest] = new Active { quest = quest, era = added.era };
        }
    }

    public static bool IsHeld(QuestScriptDef quest)
    {
        if (quest == null || Current.Game == null || Faction.OfPlayerSilentFail == null)
            return false;
        EnsureBuilt();
        return ByQuest.TryGetValue(quest, out Active hold) && ColonyEra.Current < hold.era;
    }

    public static Active HoldOf(QuestScriptDef quest)
    {
        EnsureBuilt();
        return ByQuest.TryGetValue(quest, out Active hold) ? hold : null;
    }

    public static void Release() => QuestChains.TrySchedule();
}
