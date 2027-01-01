using System.Collections.Generic;
using Ascension.Eras;
using Ascension.Settings;
using RimWorld;
using Verse;

namespace Ascension.Tree;

// Scales every project's cost by its era's multiplier, then prices each gateway. Applied once at startup.
public static class Pacing
{
    // Lifetime: session; for the settings page.
    public static readonly Dictionary<string, int> DefaultGatewayCosts = new Dictionary<string, int>();

    public static void Apply()
    {
        AscensionSettings settings = AscensionMod.Settings;
        var dearest = new float[EraTree.LevelCount];
        var gateways = new List<ResearchProjectDef>();
        foreach (ResearchProjectDef project in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
        {
            if (EraTree.GatewayTarget(project) != TechLevel.Undefined)
            {
                gateways.Add(project);
                continue;
            }
            if (project.baseCost <= 0f)
                continue;
            project.baseCost *= settings.Multiplier(EraTree.EraOf(project));
            if (!EraTree.Excluded(project) && !EraTree.NeedsSchematic(project) && project.baseCost > dearest[(int)EraTree.EraOf(project)])
                dearest[(int)EraTree.EraOf(project)] = project.baseCost;
        }
        DefaultGatewayCosts.Clear();
        foreach (ResearchProjectDef gateway in gateways)
        {
            int fallback = (int)(gateway.baseCost > 0f ? gateway.baseCost : 1000f);
            int standard = dearest[(int)gateway.techLevel] > 0f ? (int)(2f * dearest[(int)gateway.techLevel]) : fallback;
            DefaultGatewayCosts[gateway.defName] = standard;
            gateway.baseCost = settings.gatewayCosts.TryGetValue(gateway.defName, out int chosen) && chosen > 0 ? chosen : standard;
        }
    }
}
