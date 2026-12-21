using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;

namespace Ascension.Eras;

public static class DebugActions_Eras
{
    // Plays the moment and the new-era window without changing the colony's era.
    [DebugAction("Ascension", "Play era moment", actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.Playing)]
    private static List<DebugActionNode> PlayEraMoment()
    {
        var list = new List<DebugActionNode>();
        for (TechLevel era = TechLevel.Neolithic; era <= TechLevel.Archotech; era++)
        {
            TechLevel local = era;
            list.Add(new DebugActionNode(local.ToStringHuman().CapitalizeFirst(), DebugActionType.Action, () => Find.WindowStack.Add(new Window_EraMoment(local, openWindow: true))));
        }
        return list;
    }
}
