using Ascension.Eras;
using Ascension.Eras.Tribals;
using Ascension.Quests;
using Ascension.Settings;
using HarmonyLib;
using RimWorld;

namespace Ascension.Tree;

// Once every def is resolved, before static constructors run; again when a language change reloads them all.
[HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PostResolve))]
public static class Patch_DefGenerator_GenerateImpliedDefs_PostResolve
{
    public static void Postfix(bool hotReload)
    {
        Pacing.Apply();
        EraTree.Build();
        // A hot reload runs mid-game, when the factions no longer have their startup levels.
        if (!hotReload)
            ColonyEra.Snapshot();
        EraLock.Clear();
        QuestHolds.Rebuild();
        SettingsPage.Clear();
        Strings.Clear();
        Patch_Precept_Ritual_ShouldShowGizmo.Clear();
    }
}
