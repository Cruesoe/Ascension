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
    private static (TechLevel, TechLevel, bool, bool, bool, bool, bool) seenState;
    private static readonly int[] Unfinished = new int[EraTree.LevelCount];
    private static readonly List<ResearchProjectDef>[] Required = new List<ResearchProjectDef>[EraTree.LevelCount];

    // Lifetime: until research, the colony's era, the world's limit or the difficulty changes (version).
    private static readonly Dictionary<ResearchProjectDef, (int version, string text)> Tips = new Dictionary<ResearchProjectDef, (int, string)>();
    private static readonly Dictionary<ResearchProjectDef, (int version, string text)> Progress = new Dictionary<ResearchProjectDef, (int, string)>();

    public static void Invalidate() => version++;

    public static void Clear()
    {
        Tips.Clear();
        Progress.Clear();
        Invalidate();
    }

    // Other mods and the difficulty settings change these without notice.
    private static void CheckState()
    {
        Difficulty d = Find.Storyteller?.difficulty;
        var state = d == null
            ? (ColonyEra.Current, WorldLimit.Highest, true, true, true, true, true)
            : (ColonyEra.Current, WorldLimit.Highest, d.allowBigThreats, d.allowTraps, d.allowTurrets, d.allowMortars, d.allowExtremeWeatherIncidents);
        if (state == seenState)
            return;
        seenState = state;
        Invalidate();
    }

    // The difficulty or World Tech Level leaves these out of the research window, so nobody can choose them or what needs them.
    public static bool HiddenFromPlayer(ResearchProjectDef project)
    {
        Difficulty difficulty = Find.Storyteller?.difficulty;
        return Hidden(project, difficulty, new HashSet<ResearchProjectDef>());
    }

    private static bool Hidden(ResearchProjectDef project, Difficulty difficulty, HashSet<ResearchProjectDef> seen)
    {
        if (project.IsFinished || !seen.Add(project))
            return false;
        return (difficulty != null && !difficulty.AllowedBy(project.hideWhen)) || WorldLimit.Hides(project) || AnyHidden(project.prerequisites, difficulty, seen) || AnyHidden(project.hiddenPrerequisites, difficulty, seen);
    }

    private static bool AnyHidden(List<ResearchProjectDef> list, Difficulty difficulty, HashSet<ResearchProjectDef> seen)
    {
        if (list == null)
            return false;
        foreach (ResearchProjectDef project in list)
        {
            if (Hidden(project, difficulty, seen))
                return true;
        }
        return false;
    }

    public static bool Blocks(ResearchProjectDef project)
    {
        if (!EraTree.Ready || Current.Game == null || Faction.OfPlayerSilentFail == null)
            return false;
        if (EraTree.IsGateway(project, out _))
            return !GatewayOpen(project) || WorldLimit.HidesGateway(project);
        return LockedByEra(project);
    }

    public static bool LockedByEra(ResearchProjectDef project) =>
        AscensionMod.ErasOn && EraTree.Ready && Current.Game != null && Faction.OfPlayerSilentFail != null && EraTree.Counts(project) && EraTree.EraOf(project) > ColonyEra.Current;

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
        Count();
        int sum = 0;
        for (int i = (int)From(gateway); i <= (int)gateway.techLevel; i++)
            sum += Required[i].Count;
        return sum;
    }

    private static void Count()
    {
        CheckState();
        if (countedVersion == version)
            return;
        countedVersion = version;
        for (int i = 0; i < EraTree.LevelCount; i++)
        {
            int n = 0;
            Required[i] = EraTree.RequiredFor((TechLevel)i).FindAll(p => !HiddenFromPlayer(p));
            foreach (ResearchProjectDef project in Required[i])
            {
                if (!project.IsFinished)
                    n++;
            }
            Unfinished[i] = n;
        }
    }

    public static string ProgressText(ResearchProjectDef gateway)
    {
        CheckState();
        if (Progress.TryGetValue(gateway, out var cached) && cached.version == version)
            return cached.text;
        int total = TotalFor(gateway);
        string text = (total - UnfinishedFor(gateway)) + "/" + total;
        Progress[gateway] = (version, text);
        return text;
    }

    public static string Tip(ResearchProjectDef project)
    {
        CheckState();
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
            foreach (ResearchProjectDef project in Required[i])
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
