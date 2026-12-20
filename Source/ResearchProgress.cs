using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;

namespace Ascension;

// Research finished silently, with no letters or other mods' hooks.
public static class ResearchProgress
{
    private static readonly FieldInfo Field = typeof(ResearchManager).GetField("progress", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    public static Dictionary<ResearchProjectDef, float> Get() => Field?.GetValue(Find.ResearchManager) as Dictionary<ResearchProjectDef, float>;
}
