using System.Collections.Generic;
using Ascension.Eras;
using UnityEngine;
using Verse;

namespace Ascension.Inflation;

// Each finished era project raises the cost of every unfinished one by the rate, compounding.
// Finished projects keep their base cost, as finishing sets progress to it.
public static class Inflation
{
    // Lifetime: game; reset by each new or loaded game's component.
    private static readonly HashSet<ResearchProjectDef> Finished = new HashSet<ResearchProjectDef>();
    private static bool dirty = true;
    private static int cachedRate = -1;
    private static float multiplier = 1f;

    public static void Reset()
    {
        Finished.Clear();
        dirty = true;
    }

    public static void Add(ResearchProjectDef project)
    {
        if (project.baseCost > 0f && Finished.Add(project))
            dirty = true;
    }

    public static void Load(List<ResearchProjectDef> projects)
    {
        Reset();
        foreach (ResearchProjectDef project in projects)
        {
            if (project != null)
                Add(project);
        }
    }

    // Leaves out research another mod has opened again since, so loading doesn't finish it.
    public static List<ResearchProjectDef> Save()
    {
        var list = new List<ResearchProjectDef>();
        foreach (ResearchProjectDef project in Finished)
        {
            if (project.IsFinished)
                list.Add(project);
        }
        return list;
    }

    public static IEnumerable<ResearchProjectDef> FinishedProjects => Finished;

    // For saves made before the list was kept, and research other code finished by setting progress.
    public static void AddReached()
    {
        foreach (ResearchProjectDef project in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
        {
            if (project.baseCost > 0f && Find.ResearchManager.GetProgress(project) >= project.baseCost)
                Add(project);
        }
    }

    public static void AddAll()
    {
        foreach (ResearchProjectDef project in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
            Add(project);
    }

    public static float Apply(ResearchProjectDef project, float cost)
    {
        int rate = AscensionMod.Settings.inflationRate;
        if (rate <= 0 || !EraTree.Counts(project) || Finished.Contains(project))
            return cost;
        if (dirty || rate != cachedRate)
            Refresh(rate);
        return Mathf.Ceil(cost * multiplier);
    }

    private static void Refresh(int rate)
    {
        int count = 0;
        foreach (ResearchProjectDef project in Finished)
        {
            if (EraTree.Counts(project))
                count++;
        }
        multiplier = Mathf.Pow(1f + rate / 100f, count);
        cachedRate = rate;
        dirty = false;
    }
}
