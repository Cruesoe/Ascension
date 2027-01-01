using System.Xml;
using Verse;

namespace Ascension;

// Swaps a phrase inside the text of the nodes found and everything in them. Text without the phrase stays as it is.
public class PatchOperation_ReplaceText : PatchOperationPathed
{
    public string from;
    public string to;

    protected override bool ApplyWorker(XmlDocument xml)
    {
        foreach (XmlNode node in xml.SelectNodes(xpath))
        {
            foreach (XmlNode text in node.SelectNodes("descendant::text()"))
                text.Value = text.Value.Replace(from, to);
        }
        return true;
    }
}
