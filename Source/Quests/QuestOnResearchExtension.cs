using RimWorld;
using Verse;

namespace Ascension.Quests;

// Gives a quest some hours after the project is finished.
public class QuestOnResearchExtension : DefModExtension
{
    public QuestScriptDef questDef;
    public float delayHours;
}
