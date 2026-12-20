using Verse;

namespace Ascension.Eras.Tribals;

// Read from patch Prepare methods in the Mod constructor, so this class has no static constructor of its own.
public static class TribalsState
{
    public static readonly bool Active = ModsConfig.IsActive("OskarPotocki.VFE.Tribals");
}
