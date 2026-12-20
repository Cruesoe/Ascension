using System.Collections.Generic;
using Verse;

namespace Ascension.Quests;

// Quests held back until the colony reaches an era; defNames, so the quest's mod need not be loaded.
public class QuestHoldDef : Def
{
    public List<QuestHold> holds = new List<QuestHold>();
}
