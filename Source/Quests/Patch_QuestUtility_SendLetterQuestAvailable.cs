using HarmonyLib;
using RimWorld;

namespace Ascension.Quests;

// A held quest is never made, so its callers have no quest to announce.
[HarmonyPatch(typeof(QuestUtility), nameof(QuestUtility.SendLetterQuestAvailable))]
public static class Patch_QuestUtility_SendLetterQuestAvailable
{
    public static bool Prefix(Quest quest) => quest != null;
}
