using Ascension.Settings;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace Ascension;

public class AscensionMod : Mod
{
    public static AscensionSettings Settings;

    public AscensionMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<AscensionSettings>();
        new Harmony("cruesoe.ascension").PatchAll(typeof(AscensionMod).Assembly);
    }

    public override string SettingsCategory() => "Ascension";

    public override void DoSettingsWindowContents(Rect inRect) => SettingsPage.Draw(inRect);
}
