using RimWorld;
using Verse;

namespace Ascension.Eras.Tribals;

// Read from patch Prepare methods in the Mod constructor, so this class has no static constructor of its own.
public static class TribalsState
{
    public static readonly bool Active = ModsConfig.IsActive("OskarPotocki.VFE.Tribals");

    // Without a gateway out of the Animal era, the rituals are the only way on.
    public static bool GatewaysReplaceRituals => EraTree.GatewayInto(TechLevel.Neolithic) != null;
}
