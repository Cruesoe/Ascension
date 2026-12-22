using System.Collections.Generic;
using System.Text.RegularExpressions;
using RimWorld;
using Verse;

namespace Ascension.Settings;

// Quest scripts have no label: the name is a translation key for the quests this mod holds, else the defName tidied up.
public static class QuestNames
{
    private static readonly Regex Prefix = new Regex(@"^(.*?Opportunity(Site)?_|[A-Z]{2,}[0-9]*_)");
    private static readonly Regex WordStart = new Regex(@"(?<=[a-z0-9])(?=[A-Z])|(?<=[a-z])(?=[0-9])|(?<=[A-Z])(?=[A-Z][a-z])");

    // The name and the mod it comes from.
    public static string Label(string defName)
    {
        string mod = DefDatabase<QuestScriptDef>.GetNamedSilentFail(defName)?.modContentPack?.Name;
        string name = Name(defName);
        return mod == null ? name : name + " (" + mod + ")";
    }

    private static string Name(string defName)
    {
        string key = "Ascension_Quest_" + defName;
        return key.CanTranslate() ? key.Translate().Resolve() : Tidy(defName);
    }

    private static string Tidy(string defName)
    {
        string text = Prefix.Replace(defName, "");
        if (text.EndsWith("_Giver"))
            text = text.Substring(0, text.Length - "_Giver".Length);
        var words = new List<string>();
        foreach (string word in WordStart.Replace(text.Replace('_', ' '), " ").Split(' '))
        {
            if (word.Length > 0)
                words.Add(word.Length > 1 && word == word.ToUpperInvariant() ? word : word.ToLowerInvariant());
        }
        return words.Count == 0 ? defName : string.Join(" ", words).CapitalizeFirst();
    }
}
