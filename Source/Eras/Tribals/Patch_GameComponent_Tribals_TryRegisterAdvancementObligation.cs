using System.Reflection;
using HarmonyLib;

namespace Ascension.Eras.Tribals;

// Gateways replace Vanilla Factions Expanded - Tribals' era advancement rituals; its cornerstone points still come with each era.
[HarmonyPatch]
public static class Patch_GameComponent_Tribals_TryRegisterAdvancementObligation
{
    public static bool Prepare() => TribalsState.Active;

    public static MethodBase TargetMethod() => AccessTools.Method("VFETribals.GameComponent_Tribals:TryRegisterAdvancementObligation");

    public static bool Prefix() => !TribalsState.GatewaysReplaceRituals;
}
