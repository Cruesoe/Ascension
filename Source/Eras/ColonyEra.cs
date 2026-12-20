using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Ascension.Eras;

// A faction def's tech level isn't saved, so each game puts the player factions back to their startup levels first.
public static class ColonyEra
{
    // Lifetime: session.
    private static readonly Dictionary<FactionDef, TechLevel> Startup = new Dictionary<FactionDef, TechLevel>();

    public static void Snapshot()
    {
        if (Startup.Count > 0)
            return;
        foreach (FactionDef def in DefDatabase<FactionDef>.AllDefsListForReading)
        {
            if (def.isPlayer)
                Startup[def] = def.techLevel;
        }
    }

    public static void Reset()
    {
        foreach (KeyValuePair<FactionDef, TechLevel> pair in Startup)
            pair.Key.techLevel = pair.Value;
    }

    public static TechLevel Current => Faction.OfPlayerSilentFail?.def.techLevel ?? TechLevel.Undefined;
}
