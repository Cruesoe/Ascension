using System.Collections.Generic;
using System.Linq;
using Ascension.Eras;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Start;

public static class StartResearch
{
    private static readonly AccessTools.FieldRef<ScenPart_PlayerFaction, FactionDef> FactionOf =
        AccessTools.FieldRefAccess<ScenPart_PlayerFaction, FactionDef>("factionDef");

    private static readonly AccessTools.FieldRef<ResearchManager, Dictionary<ResearchProjectDef, float>> Progress =
        AccessTools.FieldRefAccess<ResearchManager, Dictionary<ResearchProjectDef, float>>("progress");

    public static TechLevel ScenarioLevel(Scenario scenario)
    {
        ScenPart_PlayerFaction part = scenario?.AllParts.OfType<ScenPart_PlayerFaction>().FirstOrDefault();
        return part == null ? TechLevel.Undefined : FactionOf(part)?.techLevel ?? TechLevel.Undefined;
    }

    public static void Apply(GameComponent_Ascension game)
    {
        if (!AscensionMod.ErasOn || !EraTree.Ready)
            return;
        // set directly, as FinishProject would run other mods' completion hooks for every project
        Dictionary<ResearchProjectDef, float> progress = Progress(Find.ResearchManager);
        TechLevel start = game.level;
        FinishPassedGateways(Find.ResearchManager, start);
        if (EraTree.AnyBetweenAnimalAnd(start))
        {
            if (game.finishEarlierEras == true)
            {
                for (TechLevel era = TechLevel.Neolithic; era < start; era++)
                {
                    foreach (ResearchProjectDef project in EraTree.MembersOf(era))
                        Finish(progress, project);
                }
            }
            else
            {
                game.openStart = start;
            }
        }
        Find.ResearchManager.ReapplyAllMods();
        EraLock.Invalidate();
    }

    public static void FinishPassedGateways(ResearchManager manager, TechLevel level)
    {
        Dictionary<ResearchProjectDef, float> progress = Progress(manager);
        foreach (ResearchProjectDef gateway in EraTree.Gateways)
        {
            if (EraTree.GatewayTarget(gateway) <= level)
                Finish(progress, gateway);
        }
    }

    // A save keeps the points research had when it finished, so research that costs more since would open again.
    public static void KeepFinished(ResearchManager manager)
    {
        Dictionary<ResearchProjectDef, float> progress = Progress(manager);
        bool raised = false;
        foreach (ResearchProjectDef project in Inflation.Inflation.FinishedProjects)
        {
            if (progress.TryGetValue(project, out float points) && points >= project.baseCost)
                continue;
            progress[project] = project.baseCost;
            raised = true;
        }
        if (raised)
            manager.ReapplyAllMods();
    }

    private static void Finish(Dictionary<ResearchProjectDef, float> progress, ResearchProjectDef project)
    {
        Inflation.Inflation.Add(project);
        progress[project] = project.baseCost;
    }
}
