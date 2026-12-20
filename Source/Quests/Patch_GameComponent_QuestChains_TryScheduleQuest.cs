using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Quests;

// A held quest chain waits for its era, then gives its first quest after the hold's delay.
[HarmonyPatch]
public static class Patch_GameComponent_QuestChains_TryScheduleQuest
{
    public static bool Prepare() => AccessTools.TypeByName("VEF.Storyteller.GameComponent_QuestChains") != null;

    public static MethodBase TargetMethod() => AccessTools.Method("VEF.Storyteller.GameComponent_QuestChains:TryScheduleQuest");

    public static bool Prefix(object __instance, QuestScriptDef quest, ref bool __result)
    {
        if (QuestHolds.IsHeld(quest))
        {
            __result = false;
            return false;
        }
        QuestHolds.Active hold = QuestHolds.HoldOf(quest);
        GameComponent_Ascension game = GameComponent_Ascension.Instance;
        if (hold == null || hold.firstDelayDays.max <= 0f || game == null || game.delayedChainQuests.Contains(quest.defName) || !QuestChains.NeverGiven(__instance, quest))
            return true;
        if (!QuestChains.Schedule(__instance, quest, (int)(hold.firstDelayDays.RandomInRange * GenDate.TicksPerDay)))
            return true;
        game.delayedChainQuests.Add(quest.defName);
        __result = true;
        return false;
    }
}
