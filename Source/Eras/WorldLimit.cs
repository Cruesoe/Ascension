using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Eras;

// The highest era World Tech Level lets the colony research, read from that mod by name.
public static class WorldLimit
{
    private const string PackageId = "m00nl1ght.WorldTechLevel";

    // Lifetime: session. Found on first use in a game, as that mod loads its own assembly after this one.
    private static bool resolved;
    private static Func<TechLevel, bool> eraVisible;
    private static Func<ResearchProjectDef, bool> projectVisible;

    public static TechLevel Highest
    {
        get
        {
            Resolve();
            TechLevel level = TechLevel.Archotech;
            if (eraVisible == null)
                return level;
            while (level > TechLevel.Animal && !eraVisible(level))
                level--;
            return level;
        }
    }

    public static bool Hides(ResearchProjectDef project)
    {
        Resolve();
        return projectVisible != null && !projectVisible(project);
    }

    public static bool HidesGateway(ResearchProjectDef project) =>
        EraTree.IsGateway(project, out TechLevel target) && !project.IsFinished && target > Highest;

    private static void Resolve()
    {
        if (resolved)
            return;
        resolved = true;
        if (!ModsConfig.IsActive(PackageId))
            return;
        Type type = AccessTools.TypeByName("WorldTechLevel.ResearchUtility");
        var era = type == null ? null : AccessTools.Method(type, "ShouldSectionBeVisible", new[] { typeof(TechLevel) });
        var project = type == null ? null : AccessTools.Method(type, "ShouldProjectBeVisible", new[] { typeof(ResearchProjectDef) });
        if (era == null || project == null)
        {
            Log.Warning("[Ascension] World Tech Level's research limit wasn't found; masteries past it stay in the research window.");
            return;
        }
        eraVisible = AccessTools.MethodDelegate<Func<TechLevel, bool>>(era);
        projectVisible = AccessTools.MethodDelegate<Func<ResearchProjectDef, bool>>(project);
    }
}
