using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Eras.Tribals;

[HarmonyPatch(typeof(Precept_Ritual), nameof(Precept_Ritual.ShouldShowGizmo))]
public static class Patch_Precept_Ritual_ShouldShowGizmo
{
    // Lifetime: until defs reload.
    private static HashSet<PreceptDef> advancement;

    public static bool Prepare() => TribalsState.Active;

    public static void Clear() => advancement = null;

    public static bool Prefix(Precept_Ritual __instance, ref bool __result)
    {
        if (!TribalsState.GatewaysReplaceRituals)
            return true;
        if (advancement == null)
        {
            advancement = new HashSet<PreceptDef>();
            foreach (PreceptDef def in DefDatabase<PreceptDef>.AllDefsListForReading)
            {
                if (def.defName.StartsWith("VFET_AdvanceTo"))
                    advancement.Add(def);
            }
        }
        if (!advancement.Contains(__instance.def))
            return true;
        __result = false;
        return false;
    }
}
