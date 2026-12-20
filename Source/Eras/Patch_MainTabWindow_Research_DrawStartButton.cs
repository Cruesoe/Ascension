using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Eras;

// Adds the era lock to the reasons a project can't start, which the game requires to be non-empty.
[HarmonyPatch(typeof(MainTabWindow_Research), "DrawStartButton")]
public static class Patch_MainTabWindow_Research_DrawStartButton
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        FieldInfo reasons = AccessTools.Field(typeof(MainTabWindow_Research), "lockedReasons");
        FieldInfo selected = AccessTools.Field(typeof(MainTabWindow_Research), "selectedProject");
        MethodInfo nullOrEmpty = AccessTools.FirstMethod(typeof(GenList), m => m.Name == nameof(GenList.NullOrEmpty)).MakeGenericMethod(typeof(string));
        MethodInfo add = AccessTools.Method(typeof(Patch_MainTabWindow_Research_DrawStartButton), nameof(AddReasons));
        var list = new List<CodeInstruction>(instructions);
        for (int i = 0; i < list.Count - 1; i++)
        {
            if (list[i].LoadsField(reasons) && list[i + 1].Calls(nullOrEmpty))
            {
                var first = new CodeInstruction(OpCodes.Ldsfld, reasons);
                first.MoveLabelsFrom(list[i]);
                list.InsertRange(i, new[]
                {
                    first,
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldfld, selected),
                    new CodeInstruction(OpCodes.Call, add),
                });
                return list;
            }
        }
        Log.Warning("[Ascension] No locked reasons found in the research window; era locks show no reason there.");
        return list;
    }

    public static void AddReasons(List<string> reasons, ResearchProjectDef project)
    {
        if (project == null || !EraLock.Blocks(project))
            return;
        string tip = EraLock.Tip(project);
        if (tip != null)
            reasons.Add(tip);
    }
}
