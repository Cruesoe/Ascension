using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Ascension.Eras;

// Which projects make up each era, and the gateways between them. Lifetime: until defs reload.
public static class EraTree
{
    public const int LevelCount = (int)TechLevel.Archotech + 1;

    private static readonly HashSet<string> OutsideTabs = new HashSet<string> { "Anomaly", "VGE_Gravtech" };

    private static readonly List<ResearchProjectDef>[] Members = new List<ResearchProjectDef>[LevelCount];
    private static readonly List<ResearchProjectDef>[] Required = new List<ResearchProjectDef>[LevelCount];
    private static readonly HashSet<ResearchProjectDef> Counted = new HashSet<ResearchProjectDef>();
    private static readonly Dictionary<ResearchProjectDef, TechLevel> GatewayTargets = new Dictionary<ResearchProjectDef, TechLevel>();
    private static readonly ResearchProjectDef[] GatewaysInto = new ResearchProjectDef[LevelCount];
    private static readonly float[] Totals = new float[LevelCount];

    public static bool Ready { get; private set; }

    public static IEnumerable<ResearchProjectDef> Gateways => GatewayTargets.Keys;

    public static TechLevel EraOf(ResearchProjectDef project) => project.techLevel == TechLevel.Undefined ? TechLevel.Industrial : project.techLevel;

    public static TechLevel GatewayTarget(ResearchProjectDef project) => project.GetModExtension<GatewayExtension>()?.targetLevel ?? TechLevel.Undefined;

    // Anomaly and gravtech research sit outside the eras.
    public static bool Excluded(ResearchProjectDef project) =>
        project.baseCost <= 0f || project.knowledgeCost > 0f || (project.tab != null && OutsideTabs.Contains(project.tab.defName)) || GatewayTarget(project) != TechLevel.Undefined;

    public static void Build()
    {
        Counted.Clear();
        GatewayTargets.Clear();
        for (int i = 0; i < LevelCount; i++)
        {
            Members[i] = new List<ResearchProjectDef>();
            Required[i] = new List<ResearchProjectDef>();
            GatewaysInto[i] = null;
            Totals[i] = 0f;
        }
        foreach (ResearchProjectDef project in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
        {
            TechLevel target = GatewayTarget(project);
            if (target != TechLevel.Undefined)
            {
                GatewayTargets[project] = target;
                GatewaysInto[(int)target] = project;
                continue;
            }
            if (Excluded(project))
                continue;
            int era = (int)EraOf(project);
            Members[era].Add(project);
            if (!NeedsFind(project, new HashSet<ResearchProjectDef>()))
                Required[era].Add(project);
            Totals[era] += project.baseCost;
            Counted.Add(project);
        }
        Ready = true;
    }

    public static bool Counts(ResearchProjectDef project) => Counted.Contains(project);

    public static bool IsGateway(ResearchProjectDef project, out TechLevel target) => GatewayTargets.TryGetValue(project, out target);

    public static ResearchProjectDef GatewayInto(TechLevel level) => level < TechLevel.Undefined || (int)level >= LevelCount ? null : GatewaysInto[(int)level];

    public static List<ResearchProjectDef> MembersOf(TechLevel level) => Members[(int)level];

    // Research that waits on a techprint, an inspected grav engine or a mechanitor, itself or through a prerequisite.
    private static bool NeedsFind(ResearchProjectDef project, HashSet<ResearchProjectDef> seen)
    {
        if (!seen.Add(project))
            return false;
        return project.TechprintCount > 0 || project.requireGravEngineInspected || NeedsMechanitor(project) || AnyNeedsFind(project.prerequisites, seen) || AnyNeedsFind(project.hiddenPrerequisites, seen);
    }

    // Mech boss chips can only be studied by a mechanitor. The game ignores a project's own flag without Biotech.
    private static bool NeedsMechanitor(ResearchProjectDef project) =>
        (project.requiresMechanitor && ModsConfig.BiotechActive)
        || (project.requiredAnalyzed != null && project.requiredAnalyzed.Exists(t => t.GetCompProperties<CompProperties_CompAnalyzableUnlockResearch>()?.requiresMechanitor == true));

    private static bool AnyNeedsFind(List<ResearchProjectDef> list, HashSet<ResearchProjectDef> seen)
    {
        if (list == null)
            return false;
        foreach (ResearchProjectDef project in list)
        {
            if (NeedsFind(project, seen))
                return true;
        }
        return false;
    }

    // The era's unfinished projects that need nothing else from the era, nor a techprint still to be found.
    public static List<ResearchProjectDef> EntryProjects(TechLevel level)
    {
        var result = new List<ResearchProjectDef>();
        foreach (ResearchProjectDef project in MembersOf(level))
        {
            if (!project.IsFinished && project.TechprintRequirementMet && !EraLock.HiddenByDifficulty(project) && !AnyInEra(project.prerequisites, level) && !AnyInEra(project.hiddenPrerequisites, level))
                result.Add(project);
        }
        result.SortBy(p => p.ResearchViewY);
        return result;
    }

    private static bool AnyInEra(List<ResearchProjectDef> list, TechLevel level)
    {
        if (list == null)
            return false;
        foreach (ResearchProjectDef project in list)
        {
            if (Counts(project) && EraOf(project) == level)
                return true;
        }
        return false;
    }

    // The era's projects its gateway waits for, before any the difficulty hides are left out.
    public static List<ResearchProjectDef> RequiredFor(TechLevel level) => Required[(int)level];

    public static float TotalCost(TechLevel level) => Totals[(int)level];

    // Eras between Animal (finished at every later start) and the given one that hold any project.
    public static bool AnyBetweenAnimalAnd(TechLevel level)
    {
        for (int i = (int)TechLevel.Animal + 1; i < (int)level && i < LevelCount; i++)
        {
            if (Members[i].Count > 0)
                return true;
        }
        return false;
    }
}
