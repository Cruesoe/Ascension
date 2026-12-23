using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace Ascension.Saves;

// Research saved under the storage projects Ascension had for Reel's Expanded Storage counts for Reel's own.
[HarmonyPatch(typeof(BackCompatibility), nameof(BackCompatibility.BackCompatibleDefName))]
public static class Patch_BackCompatibility_BackCompatibleDefName
{
    private static readonly Dictionary<string, string> Renamed = new Dictionary<string, string>
    {
        ["Asc_NeolithicStorage"] = "ReelNeolithicStorage",
        ["Asc_MedievalStorage"] = "ReelMedievalStorage",
        ["Asc_IndustrialStorage"] = "ReelIndustrialStorage",
        ["Asc_SpacerStorage"] = "ReelSpacerStorage",
    };

    public static void Postfix(Type defType, ref string __result)
    {
        if (defType != typeof(ResearchProjectDef) || __result == null || !Renamed.TryGetValue(__result, out string renamed))
            return;
        if (DefDatabase<ResearchProjectDef>.GetNamedSilentFail(__result) == null && DefDatabase<ResearchProjectDef>.GetNamedSilentFail(renamed) != null)
            __result = renamed;
    }
}
