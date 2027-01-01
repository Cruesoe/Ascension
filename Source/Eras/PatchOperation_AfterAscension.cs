using System.Xml;
using Verse;

namespace Ascension.Eras;

// Runs after every other patch of Ascension's.
public class PatchOperation_AfterAscension : PatchOperation
{
    protected override bool ApplyWorker(XmlDocument xml)
    {
        if (!AscensionMod.ErasOn)
            ErasOff.Apply(xml);
        return true;
    }
}
