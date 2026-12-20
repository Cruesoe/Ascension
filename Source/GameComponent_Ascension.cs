using System.Collections.Generic;
using Ascension.Basics;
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

    public GameComponent_Ascension(Game game)
    {
        Instance = this;
        ColonyEra.Reset();
        EraLock.Invalidate();
    }

    public override void ExposeData()
    {
        Scribe_Values.Look(ref level, "level");
        Scribe_Values.Look(ref openStart, "openStart");
        Scribe_Collections.Look(ref delayedChainQuests, "delayedChainQuests", LookMode.Value);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
            delayedChainQuests ??= new HashSet<string>();
    }

    public override void FinalizeInit()
    {
        FactionDef def = Faction.OfPlayer.def;
        if (level == TechLevel.Undefined)
            level = def.techLevel;
        else
            def.techLevel = level;
        BasicResearch.FinishBelowStart(level);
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
