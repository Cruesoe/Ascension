using System.Collections;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Quests;

// Vanilla Expanded Framework's quest chains, found by name so nothing breaks without it.
public static class QuestChains
{
    private static readonly System.Type ComponentType = AccessTools.TypeByName("VEF.Storyteller.GameComponent_QuestChains");
    private static readonly FieldInfo InstanceField = ComponentType == null ? null : AccessTools.Field(ComponentType, "Instance");
    private static readonly MethodInfo TryScheduleAll = ComponentType == null ? null : AccessTools.Method(ComponentType, "TryScheduleQuests");
    private static readonly MethodInfo ScheduleInTicks = ComponentType == null ? null : AccessTools.Method(ComponentType, "ScheduleQuestInTicks");
    private static readonly FieldInfo GivenField = ComponentType == null ? null : AccessTools.Field(ComponentType, "quests");
    private static readonly FieldInfo FutureField = ComponentType == null ? null : AccessTools.Field(ComponentType, "futureQuests");
    private static readonly FieldInfo GivenQuestDef = AccessTools.Field(AccessTools.TypeByName("VEF.Storyteller.QuestInfo"), "questDef");
    private static readonly FieldInfo FutureQuestDef = AccessTools.Field(AccessTools.TypeByName("VEF.Storyteller.FutureQuestInfo"), "questDef");

    public static bool Present => TryScheduleAll != null;

    public static void TrySchedule()
    {
        if (!Present || Current.Game == null)
            return;
        object component = InstanceField?.GetValue(null);
        if (component != null)
            TryScheduleAll.Invoke(component, null);
    }

    // True when the chain has never given, scheduled or started this quest.
    public static bool NeverGiven(object component, QuestScriptDef quest)
    {
        if (Listed(GivenField?.GetValue(component) as IList, GivenQuestDef, quest) || Listed(FutureField?.GetValue(component) as IList, FutureQuestDef, quest))
            return false;
        foreach (Quest q in Find.QuestManager.QuestsListForReading)
        {
            if (q.root == quest)
                return false;
        }
        return true;
    }

    public static bool Schedule(object component, QuestScriptDef quest, int ticks)
    {
        if (ScheduleInTicks == null)
            return false;
        ScheduleInTicks.Invoke(component, new object[] { quest, ticks });
        return true;
    }

    private static bool Listed(IList list, FieldInfo questDef, QuestScriptDef quest)
    {
        if (list == null || questDef == null)
            return false;
        foreach (object item in list)
        {
            if (questDef.GetValue(item) == quest)
                return true;
        }
        return false;
    }
}
