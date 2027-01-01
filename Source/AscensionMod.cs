using Ascension.Settings;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace Ascension;

public class AscensionMod : Mod
{
    public static AscensionSettings Settings;

    // The setting as the game started; the research tree is built from it once.
    public static bool ErasOn = true;

    public AscensionMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<AscensionSettings>();
        ErasOn = Settings.eras;
        new Harmony("cruesoe.ascension").PatchAll(typeof(AscensionMod).Assembly);
    }

    public override string SettingsCategory() => "Ascension";

    public override void DoSettingsWindowContents(Rect inRect) => SettingsPage.Draw(inRect);
}
