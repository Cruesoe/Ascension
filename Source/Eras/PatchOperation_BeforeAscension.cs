using System.Xml;
using Verse;

namespace Ascension.Eras;

// Runs before every other patch of Ascension's.
public class PatchOperation_BeforeAscension : PatchOperation
{
    protected override bool ApplyWorker(XmlDocument xml)
    {
        if (!AscensionMod.ErasOn)
            ErasOff.Remember(xml);
        return true;
    }
}
