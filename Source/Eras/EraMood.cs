using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Ascension.Eras;

[DefOf]
public static class EraMood
{
    public static ThoughtDef Asc_MasteredEra;

    static EraMood() => DefOfHelper.EnsureInitializedInCtor(typeof(EraMood));

    public static void Give()
    {
        var colonists = new List<Pawn>(PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists_NoCryptosleep);
        foreach (Pawn pawn in colonists)
        {
            if (pawn.IsQuestLodger() || pawn.DevelopmentalStage.Baby())
                continue;
            pawn.needs?.mood?.thoughts?.memories?.TryGainMemory(Asc_MasteredEra);
        }
    }
}
