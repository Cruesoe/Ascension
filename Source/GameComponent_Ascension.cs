using System.Collections.Generic;
using Ascension.Eras;
using Ascension.Quests;
using Ascension.Start;
using RimWorld;
using Verse;

namespace Ascension;

public class GameComponent_Ascension : GameComponent
{
    // Lifetime: game; every new or loaded game constructs its own.
    public static GameComponent_Ascension Instance;

    public TechLevel level;

    // The starting era when earlier eras were left open; its gateway then needs them too.
    public TechLevel openStart;

    public HashSet<string> delayedChainQuests = new HashSet<string>();

    // The start question's answer; null when it wasn't asked.
    public bool? finishEarlierEras;

    // Saves made before the finished list was kept fill it from progress on load.
    public bool inflationTracked;

    private List<ResearchProjectDef> finishedResearch;

    public GameComponent_Ascension(Game game)
    {
        Instance = this;
        Inflation.Inflation.Reset();
        ColonyEra.Reset();
        EraLock.Invalidate();
    }

    public override void ExposeData()
    {
        // Another mod may have raised the era.
        if (Scribe.mode == LoadSaveMode.Saving && ColonyEra.Current > level)
            level = ColonyEra.Current;
        Scribe_Values.Look(ref level, "level");
        Scribe_Values.Look(ref openStart, "openStart");
        Scribe_Collections.Look(ref delayedChainQuests, "delayedChainQuests", LookMode.Value);
        if (Scribe.mode == LoadSaveMode.Saving)
            finishedResearch = Inflation.Inflation.Save();
        Scribe_Collections.Look(ref finishedResearch, "finishedResearch", LookMode.Def);
        Scribe_Values.Look(ref inflationTracked, "inflationTracked");
        if (Scribe.mode == LoadSaveMode.Saving)
            finishedResearch = null;
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            delayedChainQuests ??= new HashSet<string>();
            if (finishedResearch != null)
                Inflation.Inflation.Load(finishedResearch);
            finishedResearch = null;
        }
    }

    public override void FinalizeInit()
    {
        FactionDef def = Faction.OfPlayer.def;
        if (level == TechLevel.Undefined)
            level = def.techLevel;
        else
            def.techLevel = level;
        if (!inflationTracked)
        {
            Inflation.Inflation.AddReached();
            inflationTracked = true;
        }
        StartResearch.KeepFinished(Find.ResearchManager);
        EraLock.Invalidate();
    }

    public override void StartedNewGame()
    {
        StartResearch.Apply(this);
        QuestHolds.Release();
    }

    public override void LoadedGame() => QuestHolds.Release();

    public void SetLevel(TechLevel value)
    {
        level = value;
        Faction.OfPlayer.def.techLevel = value;
        EraLock.Invalidate();
    }
}
