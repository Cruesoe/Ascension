using Ascension.Quests;
using RimWorld;
using Verse;

namespace Ascension.Eras;

public static class Ascend
{
    public static void To(TechLevel target, bool showWindow, bool celebrate = false)
    {
        GameComponent_Ascension game = GameComponent_Ascension.Instance;
        if (game == null || ColonyEra.Current >= target)
            return;
        game.SetLevel(target);
        QuestHolds.Release();
        if (celebrate)
            EraMood.Give();
        if (showWindow)
            Find.WindowStack.Add(new Window_EraMoment(target, openWindow: true));
    }
}
