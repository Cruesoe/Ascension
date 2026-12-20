using Ascension.Eras;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Ascension.Start;

// Right after a scenario is chosen, asks whether to finish the research of the eras before it.
[HarmonyPatch(typeof(Page_SelectScenario), "CanDoNext")]
public static class Patch_Page_SelectScenario_CanDoNext
{
    public static void Postfix(bool __result)
    {
        GameComponent_Ascension game = GameComponent_Ascension.Instance;
        if (!__result || Current.Game == null || game == null || LongEventHandler.AnyEventNowOrWaiting || !EraTree.Ready)
            return;
        TechLevel start = StartResearch.ScenarioLevel(Current.Game.Scenario);
        if (!EraTree.AnyBetweenAnimalAnd(start))
            return;
        game.finishEarlierEras = false;
        Find.WindowStack.Add(new Dialog_MessageBox(
            "Ascension_StartQuestion".Translate(start.ToStringHuman()),
            "Yes".Translate(), () => game.finishEarlierEras = true,
            "No".Translate(), () => game.finishEarlierEras = false,
            "Ascension_StartQuestionTitle".Translate()));
    }
}
