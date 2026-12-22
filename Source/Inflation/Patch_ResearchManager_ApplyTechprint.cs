using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Inflation;

// A spare techprint adds half of what's left of the project; the game measures that from the base cost, which inflated progress can pass.
[HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.ApplyTechprint))]
public static class Patch_ResearchManager_ApplyTechprint
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        FieldInfo baseCost = AccessTools.Field(typeof(ResearchProjectDef), nameof(ResearchProjectDef.baseCost));
        MethodInfo cost = AccessTools.PropertyGetter(typeof(ResearchProjectDef), nameof(ResearchProjectDef.Cost));
        int found = 0;
        foreach (CodeInstruction instruction in instructions)
        {
            // The first read only asks whether the project has a base cost.
            if (instruction.LoadsField(baseCost) && ++found > 1)
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = cost;
            }
            yield return instruction;
        }
        if (found != 4)
            Log.Warning("[Ascension] ApplyTechprint reads the base cost " + found + " times, not 4; spare techprints may miscount with research inflation on.");
    }
}
