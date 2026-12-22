using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Ascension.Eras;

// The full-screen moment as the colony enters a new era. A click or key skips to the last screen, which only Continue closes.
public class Window_EraMoment : Window
{
    // Seconds from the start.
    private const float RollStart = 0.8f;
    private const float RollTime = 1.7f;
    private const float Land = RollStart + RollTime * 0.727f;
    private const float Words = Land + 0.3f;
    private const float Line = Words + 1.1f;
    private const float Projects = Line + 0.7f;
    private const float End = Projects + 1f;
    private const float CloseTime = 0.4f;

    // Sizes and positions are for a 1280x720 screen and scale with it.
    private const float BaseWidth = 1280f;
    private const float BaseHeight = 720f;
    private const float IconGap = 190f;
    private const float ColumnWidth = 280f;
    private const int Columns = 3;
    private const int MaxCells = 9;

    private static readonly Color Ink = new Color(0.082f, 0.094f, 0.114f);
    private static readonly Color Gold = new Color(1f, 0.851f, 0.471f);
    private static readonly Color Bronze = new Color(0.604f, 0.353f, 0.165f);
    private static readonly Color Light = new Color(0.933f, 0.945f, 0.961f);
    private static readonly Color Dim = new Color(0.644f, 0.678f, 0.729f);
    private static readonly Color ButtonFill = new Color(0.227f, 0.259f, 0.306f);

    // Loaded per window, as a language change destroys loaded textures. Icons are indexed by TechLevel, Animal to Archotech.
    private readonly Texture2D[] icons = LoadIcons();
    private readonly Texture2D glow = ContentFinder<Texture2D>.Get("Ascension/Moment/Glow");
    private readonly Texture2D ring = ContentFinder<Texture2D>.Get("Ascension/Moment/Ring");
    private readonly Texture2D rule = ContentFinder<Texture2D>.Get("Ascension/Moment/Line");
    private readonly Texture2D letters = ContentFinder<Texture2D>.Get("Ascension/Moment/Letters");

    private readonly TechLevel era;
    private readonly string mastered;
    private readonly string name;
    private readonly bool nameFromSheet;
    private readonly string line;
    private readonly string openNow;
    private readonly string continueLabel;
    private readonly List<string> labels = new List<string>();
    private readonly List<string> cells = new List<string>();

    private float started;
    private float closing = -1f;
    private bool stingPlayed;

    private float scale;
    private float alpha;
    private GUIStyle nameStyle;
    private GUIStyle lineStyle;
    private GUIStyle masteredStyle;
    private GUIStyle smallStyle;

    // A preview may come before the prerequisites of the era it shows, so it lists projects without them.
    public Window_EraMoment(TechLevel era, bool preview = false)
    {
        this.era = era;
        layer = WindowLayer.Super;
        doWindowBackground = false;
        drawShadow = false;
        absorbInputAroundWindow = true;
        forcePause = true;
        closeOnAccept = false;
        closeOnCancel = false;
        mastered = "Ascension_EraMastered".Translate(((TechLevel)((int)era - 1)).ToStringHuman().CapitalizeFirst()).Resolve();
        name = era.ToStringHuman().ToUpper();
        nameFromSheet = EraLetters.CanDraw(name);
        line = Strings.Get("EraLine_" + era);
        openNow = Strings.Get("OpenNow");
        continueLabel = Strings.Get("Continue");

        List<ResearchProjectDef> entries = EraTree.EntryProjects(era);
        if (!preview)
            entries.RemoveAll(project => !project.PrerequisitesCompleted);
        int listed = entries.Count > MaxCells ? MaxCells - 1 : entries.Count;
        for (int i = 0; i < listed; i++)
            labels.Add(entries[i].LabelCap.Resolve());
        if (entries.Count > listed)
            labels.Add("Ascension_AndMore".Translate(entries.Count - listed).Resolve());
    }

    protected override float Margin => 0f;

    public override Vector2 InitialSize => new Vector2(UI.screenWidth, UI.screenHeight);

    protected override void SetInitialSizeAndPosition() => windowRect = new Rect(0f, 0f, UI.screenWidth, UI.screenHeight);

    private static Texture2D[] LoadIcons()
    {
        var icons = new Texture2D[(int)TechLevel.Archotech + 1];
        for (TechLevel level = TechLevel.Animal; level <= TechLevel.Archotech; level++)
            icons[(int)level] = ContentFinder<Texture2D>.Get("Ascension/Eras/" + level);
        return icons;
    }

    public override void PostOpen()
    {
        base.PostOpen();
        started = Time.realtimeSinceStartup;
    }

    public override void DoWindowContents(Rect inRect)
    {
        float now = Time.realtimeSinceStartup;
        if (closing >= 0f && now - closing >= CloseTime)
        {
            Close(doCloseSound: false);
            return;
        }
        float t = now - started;
        if (closing < 0f && t < Projects && SkipPressed())
        {
            started = now - End;
            t = End;
        }
        if (!stingPlayed && t >= Land)
        {
            stingPlayed = true;
            SoundDefOf.GameStartSting.PlayOneShotOnCamera();
        }

        SetScale(Mathf.Min(inRect.width / BaseWidth, inRect.height / BaseHeight));
        alpha = closing >= 0f ? 1f - Span(now, closing, CloseTime) : 1f;
        var center = new Vector2(inRect.center.x, inRect.center.y - scale * (90f + 90f * EaseOut(Span(t, Line + 0.3f, 0.8f))));

        if (Event.current.type == EventType.Repaint)
        {
            float shown = EaseOut(Span(t, 0f, 0.8f));
            SetColor(Ink, 0.92f * shown);
            GUI.DrawTexture(inRect, BaseContent.WhiteTex);
            DrawEras(center, t, shown);
            DrawWords(center, t);
        }
        if (t >= Projects)
            DrawProjects(center, inRect, EaseOut(Span(t, Projects, 0.8f)));
        GUI.color = Color.white;

        // Keys would otherwise reach the game behind, where Escape opens the menu.
        if (Event.current.type == EventType.KeyDown)
            Event.current.Use();
    }

    private void DrawEras(Vector2 center, float t, float shown)
    {
        float since = t - Land;
        bool landed = since >= 0f;
        float flare = landed ? Mathf.Exp(-since * 3.2f) : 0f;
        if (landed)
        {
            float spread = EaseOut(Mathf.Clamp01(since / 1.1f));
            SetColor(Gold, 0.8f * (1f - spread));
            GUI.DrawTexture(Square(center, 2f * (80f + 300f * spread)), ring);
            SetColor(Gold, 0.12f + 0.4f * flare);
            GUI.DrawTexture(Square(center, 520f), glow);
        }

        float position = (int)era - 1 + Roll(Span(t, RollStart, RollTime));
        for (int i = (int)TechLevel.Animal; i <= (int)TechLevel.Archotech; i++)
        {
            float offset = i - position;
            float distance = Mathf.Abs(offset);
            float near = Mathf.Clamp01(1f - distance);
            float size = 84f + 96f * near * near * (3f - 2f * near);
            float opacity;
            Color color;
            if (i == (int)era && landed)
            {
                size += 22f * flare;
                color = Color.Lerp(Gold, Color.white, flare);
                opacity = 1f;
            }
            else if (i < (int)era)
            {
                float ramp = (i - 1) / (float)((int)TechLevel.Archotech - 1);
                color = Color.Lerp(Color.Lerp(Bronze, Gold, ramp), Gold, near);
                opacity = 0.75f - 0.13f * Mathf.Max(0f, distance - 1f) + 0.25f * near;
            }
            else
            {
                color = Color.white;
                opacity = i == (int)era ? 0.16f + 0.84f * near : 0.16f;
            }
            opacity *= Mathf.Clamp01(1f - (distance - 2.4f) / 1.2f) * shown;
            if (opacity <= 0f)
                continue;
            SetColor(color, opacity);
            GUI.DrawTexture(Square(new Vector2(center.x + offset * IconGap * scale, center.y), size), icons[i]);
        }
    }

    private void DrawWords(Vector2 center, float t)
    {
        float first = EaseOut(Span(t, Words - 0.15f, 0.5f));
        if (first <= 0f)
            return;
        SetColor(Light, 0.85f * first);
        Label(center, 162f, mastered, masteredStyle);

        float shown = EaseOut(Span(t, Words, 0.9f));
        SetColor(Gold, shown);
        if (nameFromSheet)
            EraLetters.Draw(letters, name, new Vector2(center.x, center.y + 220f * scale), 80f * scale, (8f + 46f * (1f - shown)) * scale);
        else
            Label(center, 220f, name, nameStyle);
        float half = 230f * shown * scale;
        GUI.DrawTexture(new Rect(center.x - half, center.y + 272f * scale, half * 2f, 2f * scale), rule);

        SetColor(Light, EaseOut(Span(t, Line, 0.6f)));
        Label(center, 301f, line, lineStyle);
    }

    private void DrawProjects(Vector2 center, Rect inRect, float shown)
    {
        if (cells.Count > 0)
        {
            SetColor(Dim, shown);
            Label(center, 354f, openNow, smallStyle);
            SetColor(Light, shown);
            for (int i = 0; i < cells.Count; i++)
            {
                int row = i / Columns;
                int inRow = Math.Min(Columns, cells.Count - row * Columns);
                float x = center.x + (i % Columns - (inRow - 1) / 2f) * (ColumnWidth + 10f) * scale;
                Label(new Vector2(x, center.y), 384f + row * 26f, cells[i], smallStyle);
            }
        }

        var button = new Rect(inRect.center.x - 100f * scale, inRect.center.y + 288f * scale, 200f * scale, 44f * scale);
        bool over = Mouse.IsOver(button);
        SetColor(ButtonFill, shown);
        GUI.DrawTexture(button, BaseContent.WhiteTex);
        SetColor(Gold, over ? shown : 0.7f * shown);
        Widgets.DrawBox(button);
        SetColor(over ? Gold : Light, shown);
        GUI.Label(button, continueLabel, smallStyle);
        GUI.color = Color.white;
        if (closing < 0f && Widgets.ButtonInvisible(button))
        {
            closing = Time.realtimeSinceStartup;
            SoundDefOf.Click.PlayOneShotOnCamera();
        }
    }

    private void SetScale(float value)
    {
        if (scale == value)
            return;
        scale = value;
        nameStyle = Style(GameFont.Medium, 72f);
        lineStyle = Style(GameFont.Medium, 26f);
        masteredStyle = Style(GameFont.Medium, 22f);
        smallStyle = Style(GameFont.Small, 18f);
        cells.Clear();
        foreach (string label in labels)
            cells.Add(Fit(label, smallStyle, ColumnWidth * scale));
    }

    private GUIStyle Style(GameFont font, float size) => new GUIStyle(Text.fontStyles[(int)font])
    {
        fontSize = Mathf.Max(15, Mathf.RoundToInt(size * scale)),
        alignment = TextAnchor.MiddleCenter,
        wordWrap = false
    };

    private static string Fit(string label, GUIStyle style, float width)
    {
        string fitted = label;
        for (int length = label.Length - 1; length > 0 && style.CalcSize(new GUIContent(fitted)).x > width; length--)
            fitted = label.Substring(0, length).TrimEnd() + "...";
        return fitted;
    }

    // Centered on a point below the icons' center, in base units.
    private void Label(Vector2 center, float below, string text, GUIStyle style)
    {
        float width = BaseWidth * scale;
        float height = 100f * scale;
        GUI.Label(new Rect(center.x - width / 2f, center.y + below * scale - height / 2f, width, height), text, style);
    }

    private Rect Square(Vector2 center, float size) => new Rect(center.x - size * scale / 2f, center.y - size * scale / 2f, size * scale, size * scale);

    private void SetColor(Color color, float opacity) => GUI.color = new Color(color.r, color.g, color.b, opacity * alpha);

    private static float Span(float t, float start, float length) => Mathf.Clamp01((t - start) / length);

    private static float EaseOut(float x) => 1f - (1f - x) * (1f - x) * (1f - x);

    // Slow start, then a slight overshoot before settling; it first reaches 1 at 0.727, when the era lands.
    private static float Roll(float p)
    {
        if (p < 0.5f)
            return 4f * p * p * p;
        const float Overshoot = 1.2f;
        float u = 2f * p - 2f;
        return (u * u * ((Overshoot + 1f) * u + Overshoot) + 2f) / 2f;
    }

    private static bool SkipPressed()
    {
        Event e = Event.current;
        if (e.type != EventType.MouseDown && e.type != EventType.KeyDown)
            return false;
        e.Use();
        return true;
    }
}
