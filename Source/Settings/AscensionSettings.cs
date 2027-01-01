using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace Ascension.Settings;

public class AscensionSettings : ModSettings
{
    // Off: no era locks, masteries or held quests. Applied at startup.
    public bool eras = true;

    public Dictionary<TechLevel, float> multipliers = new Dictionary<TechLevel, float>();

    // Gateway defName to cost; a gateway missing here costs its default.
    public Dictionary<string, int> gatewayCosts = new Dictionary<string, int>();

    public List<QuestHoldSetting> questHolds = new List<QuestHoldSetting>();

    public const int MaxInflationRate = 5;

    // Percent; 0 is off.
    public int inflationRate;

    public float Multiplier(TechLevel level) => multipliers.TryGetValue(level, out float m) ? m : DefaultMultiplier(level);

    public static float DefaultMultiplier(TechLevel level) => level <= TechLevel.Neolithic ? 1f : 1f + 0.5f * (level - TechLevel.Neolithic);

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
        Scribe_Values.Look(ref eras, "eras", true);
        Scribe_Collections.Look(ref multipliers, "multipliers", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref gatewayCosts, "gatewayCosts", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref questHolds, "questHolds", LookMode.Deep);
        Scribe_Values.Look(ref inflationRate, "inflationRate");
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            multipliers ??= new Dictionary<TechLevel, float>();
            gatewayCosts ??= new Dictionary<string, int>();
            questHolds ??= new List<QuestHoldSetting>();
            questHolds.RemoveAll(h => h?.quest == null);
            inflationRate = Mathf.Clamp(inflationRate, 0, MaxInflationRate);
        }
    }
}
