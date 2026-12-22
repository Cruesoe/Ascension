using RimWorld;
using Verse;

namespace Ascension.Quests;

public class QuestHold
{
    public string quest;
    public TechLevel era;

    // Days before a held quest chain's first quest, counted from its release.
    public FloatRange firstDelayDays = FloatRange.Zero;
}
