using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Ascension.Eras;

// Rewrites the loaded XML for games without eras: no masteries, and each project that needed one needs what it did before Ascension.
public static class ErasOff
{
    private const string GatewayClass = "Ascension.Eras.GatewayExtension";

    private static readonly string[] Lists = { "prerequisites", "hiddenPrerequisites" };

    // Each project's own lists before Ascension's changes, by list and defName. Lifetime: one load of the XML.
    private static readonly Dictionary<string, Dictionary<string, List<XmlNode>>> Before = new Dictionary<string, Dictionary<string, List<XmlNode>>>();

    public static void Remember(XmlDocument xml)
    {
        Before.Clear();
        Dictionary<string, XmlNode> parents = Parents(xml);
        foreach (string list in Lists)
        {
            Before[list] = new Dictionary<string, List<XmlNode>>();
            foreach (XmlNode project in Projects(xml))
                Before[list][DefName(project)] = Effective(project, list, parents).Select(n => n.CloneNode(true)).ToList();
        }
    }

    public static void Apply(XmlDocument xml)
    {
        Dictionary<string, XmlNode> parents = Parents(xml);
        List<XmlNode> projects = Projects(xml).ToList();
        var names = new HashSet<string>(projects.Select(DefName));
        var gateways = new HashSet<string>(projects.Where(IsGateway).Select(DefName));
        var changed = new List<(XmlNode project, List<XmlNode> visible, List<XmlNode> hidden)>();
        foreach (XmlNode project in projects)
        {
            if (gateways.Contains(DefName(project)))
                continue;
            List<XmlNode> visible = Effective(project, Lists[0], parents);
            List<XmlNode> hidden = Effective(project, Lists[1], parents);
            if (!visible.Concat(hidden).Any(n => gateways.Contains(n.InnerText.Trim())))
                continue;
            var taken = new HashSet<string>(gateways) { DefName(project) };
            changed.Add((project,
                Merge(visible, Earlier(Lists[0], project), names, taken),
                Merge(hidden, Earlier(Lists[1], project), names, taken)));
        }
        foreach ((XmlNode project, List<XmlNode> visible, List<XmlNode> hidden) in changed)
        {
            Write(project, Lists[0], visible);
            Write(project, Lists[1], hidden);
        }
        foreach (XmlNode gateway in projects.Where(IsGateway))
            gateway.ParentNode.RemoveChild(gateway);
        Before.Clear();
    }

    private static List<XmlNode> Earlier(string list, XmlNode project) =>
        Before.TryGetValue(list, out var byName) && byName.TryGetValue(DefName(project), out List<XmlNode> nodes) ? nodes : new List<XmlNode>();

    private static List<XmlNode> Merge(List<XmlNode> now, List<XmlNode> before, HashSet<string> names, HashSet<string> taken)
    {
        var result = new List<XmlNode>();
        foreach (XmlNode node in now.Concat(before))
        {
            string name = node.InnerText.Trim();
            if (names.Contains(name) && taken.Add(name))
                result.Add(node);
        }
        return result;
    }

    private static void Write(XmlNode project, string list, List<XmlNode> nodes)
    {
        XmlDocument xml = project.OwnerDocument;
        List<XmlNode> copies = nodes.Select(n => xml.ImportNode(n, true)).ToList();
        foreach (XmlNode old in project.ChildNodes.Cast<XmlNode>().Where(n => n.Name == list).ToList())
            project.RemoveChild(old);
        XmlElement element = xml.CreateElement(list);
        element.SetAttribute("Inherit", "False");
        foreach (XmlNode copy in copies)
            element.AppendChild(copy);
        project.AppendChild(element);
    }

    private static List<XmlNode> Effective(XmlNode node, string list, Dictionary<string, XmlNode> parents)
    {
        var result = new List<XmlNode>();
        var seen = new HashSet<XmlNode>();
        while (node != null && seen.Add(node))
        {
            XmlElement own = node[list];
            if (own != null)
            {
                result.InsertRange(0, own.ChildNodes.Cast<XmlNode>().Where(n => n.Name == "li"));
                if (own.GetAttribute("Inherit").ToLowerInvariant() == "false")
                    break;
            }
            string parent = (node as XmlElement)?.GetAttribute("ParentName");
            node = !string.IsNullOrEmpty(parent) && parents.TryGetValue(parent, out XmlNode found) ? found : null;
        }
        return result;
    }

    private static Dictionary<string, XmlNode> Parents(XmlDocument xml)
    {
        var parents = new Dictionary<string, XmlNode>();
        foreach (XmlNode def in ResearchNodes(xml))
        {
            string name = ((XmlElement)def).GetAttribute("Name");
            if (name != "")
                parents[name] = def;
        }
        return parents;
    }

    private static IEnumerable<XmlNode> Projects(XmlDocument xml) => ResearchNodes(xml).Where(n => n["defName"] != null);

    // A mod's own project class is written with its namespace, as VFETribals.TribalResearchProjectDef.
    private static IEnumerable<XmlNode> ResearchNodes(XmlDocument xml) =>
        xml.DocumentElement.ChildNodes.OfType<XmlElement>().Where(n => n.Name.EndsWith("ResearchProjectDef"));

    private static string DefName(XmlNode project) => project["defName"].InnerText.Trim();

    private static bool IsGateway(XmlNode project) =>
        project["modExtensions"]?.ChildNodes.OfType<XmlElement>().Any(n => n.GetAttribute("Class") == GatewayClass) == true;
}
