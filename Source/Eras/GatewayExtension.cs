using RimWorld;
using Verse;

namespace Ascension.Eras;

// Finishing the project raises the colony to targetLevel; the project's techLevel is the era it leaves.
public class GatewayExtension : DefModExtension
{
    public TechLevel targetLevel;
}
