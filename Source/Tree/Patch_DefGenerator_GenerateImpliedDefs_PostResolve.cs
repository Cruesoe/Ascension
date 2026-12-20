using Ascension.Eras;
using HarmonyLib;
using RimWorld;

namespace Ascension.Tree;

// Once every def is resolved, before static constructors run.
[HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PostResolve))]
public static class Patch_DefGenerator_GenerateImpliedDefs_PostResolve
{
    public static void Postfix()
    {
        ProjectRedirects.Apply();
        Pacing.Apply();
        EraTree.Build();
    }
}
