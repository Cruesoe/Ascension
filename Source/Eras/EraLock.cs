using System.Collections.Generic;
using System.Text;
using RimWorld;
using Verse;

namespace Ascension.Eras;

// Projects above the colony's era wait for their gateway, and a gateway waits for its whole era.
public static class EraLock
{
    private const int ListedInTip = 10;

    private static int version;
    private static int countedVersion = -1;
    private static readonly int[] Unfinished = new int[EraTree.LevelCount];

    // Lifetime: until research or the colony's era changes (version).
    private static readonly Dictionary<ResearchProjectDef, (int version, string text)> Tips = new Dictionary<ResearchProjectDef, (int, string)>();
    private static readonly Dictionary<ResearchProjectDef, (int version, string text)> Progress = new Dictionary<ResearchProjectDef, (int, string)>();

    public static void Invalidate() => version++;

    public static bool Blocks(ResearchProjectDef project)
    {
        if (!EraTree.Ready || Current.Game == null || Faction.OfPlayerSilentFail == null)
            return false;
        if (EraTree.IsGateway(project, out _))
            return !GatewayOpen(project);
        return EraTree.Counts(project) && EraTree.EraOf(project) > ColonyEra.Current;
    }

    public static bool LockedByEra(ResearchProjectDef project) =>
        EraTree.Ready && Current.Game != null && Faction.OfPlayerSilentFail != null && EraTree.Counts(project) && EraTree.EraOf(project) > ColonyEra.Current;

    public static bool GatewayOpen(ResearchProjectDef gateway)
    {
        TechLevel level = ColonyEra.Current;
        if (level < gateway.techLevel)
            return false;
        return level > gateway.techLevel || UnfinishedFor(gateway) == 0;
    }

    private static TechLevel From(ResearchProjectDef gateway)
    {
        GameComponent_Ascension game = GameComponent_Ascension.Instance;
        return game != null && game.openStart != TechLevel.Undefined && game.openStart == gateway.techLevel ? TechLevel.Animal : gateway.techLevel;
    }

    public static int UnfinishedFor(ResearchProjectDef gateway)
    {
        Count();
        int sum = 0;
        for (int i = (int)From(gateway); i <= (int)gateway.techLevel; i++)
            sum += Unfinished[i];
        return sum;
    }

    public static int TotalFor(ResearchProjectDef gateway)
    {
        int sum = 0;
        for (int i = (int)From(gateway); i <= (int)gateway.techLevel; i++)
            sum += EraTree.RequiredFor((TechLevel)i).Count;
        return sum;
    }

    private static void Count()
    {
        if (countedVersion == version)
            return;
        countedVersion = version;
        for (int i = 0; i < EraTree.LevelCount; i++)
        {
            int n = 0;
            foreach (ResearchProjectDef project in EraTree.RequiredFor((TechLevel)i))
            {
                if (!project.IsFinished)
                    n++;
            }
            Unfinished[i] = n;
        }
    }

    // "done/total" on a gateway's card.
    public static string ProgressText(ResearchProjectDef gateway)
    {
        if (Progress.TryGetValue(gateway, out var cached) && cached.version == version)
            return cached.text;
        int total = TotalFor(gateway);
        string text = (total - UnfinishedFor(gateway)) + "/" + total;
        Progress[gateway] = (version, text);
        return text;
    }

    public static string Tip(ResearchProjectDef project)
    {
        if (Tips.TryGetValue(project, out var cached) && cached.version == version)
            return cached.text;
        string text = null;
        if (EraTree.IsGateway(project, out _))
        {
            ResearchProjectDef before = EraTree.GatewayInto(project.techLevel);
            if (ColonyEra.Current < project.techLevel && before != null)
                text = "Ascension_NeedsGateway".Translate(before.LabelCap, project.techLevel.ToStringHuman()).Resolve();
            else if (!project.IsFinished && ColonyEra.Current == project.techLevel)
                text = GatewayTip(project);
        }
        else if (LockedByEra(project))
        {
            ResearchProjectDef gateway = EraTree.GatewayInto(EraTree.EraOf(project));
            text = gateway != null
                ? "Ascension_NeedsGateway".Translate(gateway.LabelCap, EraTree.EraOf(project).ToStringHuman()).Resolve()
                : "Ascension_NoGateway".Translate(EraTree.EraOf(project).ToStringHuman()).Resolve();
        }
        Tips[project] = (version, text);
        return text;
    }

    private static string GatewayTip(ResearchProjectDef gateway)
    {
        int left = UnfinishedFor(gateway);
        if (left == 0)
            return null;
        var builder = new StringBuilder("Ascension_GatewayNeeds".Translate(gateway.techLevel.ToStringHuman(), left).Resolve());
        int listed = 0;
        for (int i = (int)From(gateway); i <= (int)gateway.techLevel; i++)
        {
            foreach (ResearchProjectDef project in EraTree.RequiredFor((TechLevel)i))
            {
                if (project.IsFinished)
                    continue;
                if (listed == ListedInTip)
                {
                    builder.Append("\n  ").Append("Ascension_AndMore".Translate(left - listed).Resolve());
                    return builder.ToString();
                }
                builder.Append("\n  ").Append(project.LabelCap.Resolve());
                listed++;
            }
        }
        return builder.ToString();
    }
}
