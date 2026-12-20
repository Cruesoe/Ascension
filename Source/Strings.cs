using System.Collections.Generic;
using Verse;

namespace Ascension;

// Keyed text without arguments, translated once per session.
public static class Strings
{
    private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>();

    public static string Get(string key)
    {
        if (!Cache.TryGetValue(key, out string text))
        {
            text = ("Ascension_" + key).Translate();
            Cache[key] = text;
        }
        return text;
    }
}
