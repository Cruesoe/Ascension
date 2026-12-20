using System.Linq;
using Ascension.Basics;
using Ascension.Eras;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Start;

// The starting era's gateways come finished; earlier eras are finished too when the player said so.
public static class StartResearch
{
    private static readonly AccessTools.FieldRef<ScenPart_PlayerFaction, FactionDef> FactionOf =
        AccessTools.FieldRefAccess<ScenPart_PlayerFaction, FactionDef>("factionDef");

    public static TechLevel ScenarioLevel(Scenario scenario)
    {
        ScenPart_PlayerFaction part = scenario?.AllParts.OfType<ScenPart_PlayerFaction>().FirstOrDefault();
        return part == null ? TechLevel.Undefined : FactionOf(part)?.techLevel ?? TechLevel.Undefined;
    }

    public static void Apply(GameComponent_Ascension game)
    {
        if (!EraTree.Ready)
            return;
        var progress = ResearchProgress.Get();
        if (progress == null)
        {
            Log.Error("[Ascension] Couldn't read research progress; the starting era's research wasn't set up.");
            return;
        }
        TechLevel start = game.level;
        foreach (ResearchProjectDef gateway in EraTree.Gateways)
        {
            if (EraTree.GatewayTarget(gateway) <= start)
                progress[gateway] = gateway.Cost;
        }
        if (EraTree.AnyBetweenAnimalAnd(start))
        {
            if (game.finishEarlierEras == true)
            {
                for (TechLevel era = TechLevel.Neolithic; era < start; era++)
                {
                    foreach (ResearchProjectDef project in EraTree.MembersOf(era))
                        progress[project] = project.Cost;
                }
            }
            else
            {
                game.openStart = start;
            }
        }
        Find.ResearchManager.ReapplyAllMods();
        EraLock.Invalidate();
        if (BasicUnlocksState.Ready)
            BasicUnlocks.RefreshPawns();
    }
}
