using RimWorld;
using Verse;

namespace Ascension.Settings;

// The player's change to a shipped hold, or a hold the player added.
public class QuestHoldSetting : IExposable
{
    public string quest;
    public bool enabled = true;
    public TechLevel era = TechLevel.Neolithic;
    public bool added;

    public void ExposeData()
    {
        Scribe_Values.Look(ref quest, "quest");
        Scribe_Values.Look(ref enabled, "enabled", true);
        Scribe_Values.Look(ref era, "era", TechLevel.Neolithic);
        Scribe_Values.Look(ref added, "added");
    }
}
