using RimWorld;
using Verse;

namespace Ascension.Quests;

public static class QuestOnResearch
{
    public static void Finished(ResearchProjectDef project, Pawn researcher)
    {
        QuestOnResearchExtension ext = project.GetModExtension<QuestOnResearchExtension>();
        if (ext?.questDef == null)
            return;
        Map map = researcher?.Map ?? Find.RandomPlayerHomeMap;
        if (map == null)
            return;
        IncidentParms parms = StorytellerUtility.DefaultParmsNow(IncidentCategoryDefOf.GiveQuest, map);
        parms.forced = true;
        parms.questScriptDef = ext.questDef;
        int at = Find.TickManager.TicksGame + (int)(ext.delayHours * GenDate.TicksPerHour);
        Find.Storyteller.incidentQueue.Add(new QueuedIncident(new FiringIncident(IncidentDefOf.GiveQuest_Random, null, parms), at));
    }
}
