using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Ascension.Eras;

// A padlock on cards above the colony's era, and the era's progress on a gateway's card.
[HarmonyPatch(typeof(MainTabWindow_Research), "DrawBottomRow")]
[StaticConstructorOnStartup]
public static class Patch_MainTabWindow_Research_DrawBottomRow
{
    private static readonly Texture2D Padlock = ContentFinder<Texture2D>.Get("UI/Overlays/LockedMonochrome");

    public static void Postfix(MainTabWindow_Research __instance, Rect rect, ResearchProjectDef project)
    {
        if (__instance.GetType() != typeof(MainTabWindow_Research))
            return;
        if (EraLock.LockedByEra(project))
        {
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.height, rect.height).ContractedBy(3f), Padlock);
            return;
        }
        if (!project.IsFinished && EraTree.IsGateway(project, out _) && ColonyEra.Current == project.techLevel)
        {
            TextAnchor anchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(new Rect(rect.x, rect.y, rect.width - 4f, rect.height), EraLock.ProgressText(project));
            Text.Anchor = anchor;
        }
    }
}
