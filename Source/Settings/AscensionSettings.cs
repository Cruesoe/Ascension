using System.Collections.Generic;
using RimWorld;
using Verse;

namespace Ascension.Settings;

public class AscensionSettings : ModSettings
{
    public Dictionary<TechLevel, float> multipliers = new Dictionary<TechLevel, float>();

    // Gateway defName to cost; a gateway missing here costs its default.
    public Dictionary<string, int> gatewayCosts = new Dictionary<string, int>();

    public List<QuestHoldSetting> questHolds = new List<QuestHoldSetting>();

    public float Multiplier(TechLevel level) => multipliers.TryGetValue(level, out float m) ? m : 1f;

    public QuestHoldSetting HoldFor(string quest)
    {
        for (int i = 0; i < questHolds.Count; i++)
        {
            if (questHolds[i].quest == quest)
                return questHolds[i];
        }
        return null;
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref multipliers, "multipliers", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref gatewayCosts, "gatewayCosts", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref questHolds, "questHolds", LookMode.Deep);
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            multipliers ??= new Dictionary<TechLevel, float>();
            gatewayCosts ??= new Dictionary<string, int>();
            questHolds ??= new List<QuestHoldSetting>();
            questHolds.RemoveAll(h => h?.quest == null);
        }
    }
}
