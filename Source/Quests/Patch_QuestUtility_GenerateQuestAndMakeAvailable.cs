using HarmonyLib;
using RimWorld;
using RimWorld.QuestGen;

namespace Ascension.Quests;

// Catches held quests given without CanRun, such as queued or scripted ones.
[HarmonyPatch(typeof(QuestUtility), nameof(QuestUtility.GenerateQuestAndMakeAvailable), typeof(QuestScriptDef), typeof(Slate))]
public static class Patch_QuestUtility_GenerateQuestAndMakeAvailable
{
    public static bool Prefix(QuestScriptDef root, ref Quest __result)
    {
        if (!QuestHolds.IsHeld(root))
            return true;
        __result = null;
        return false;
    }
}
