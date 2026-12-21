using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace Ascension.Eras;

// A full-screen moment as the colony enters a new era; a click or key skips it.
[StaticConstructorOnStartup]
public class Window_EraMoment : Window
{
    private const float FadeIn = 1f;
    private const float Hold = 2f;
    private const float FadeOut = 1f;
    private const float IconSize = 192f;
    private const float Rise = 40f;
    private const float Shade = 0.88f;

    private static readonly Color Ink = new Color(0.082f, 0.094f, 0.114f);
    private static readonly Color Gold = new Color(1f, 0.851f, 0.471f);

    // Indexed by TechLevel, Animal to Archotech.
    private static readonly Texture2D[] Icons = LoadIcons();

    private readonly TechLevel era;
    private readonly bool openWindow;
    private readonly string title;
    private float started;

    public Window_EraMoment(TechLevel era, bool openWindow)
    {
        this.era = era;
        this.openWindow = openWindow;
        layer = WindowLayer.Super;
        doWindowBackground = false;
        drawShadow = false;
        absorbInputAroundWindow = true;
        forcePause = true;
        closeOnAccept = false;
        closeOnCancel = false;
        title = "Ascension_NewEraTitle".Translate(era.ToStringHuman().CapitalizeFirst()).Resolve();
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
        SoundDefOf.GameStartSting.PlayOneShotOnCamera();
    }

    public override void PostClose()
    {
        base.PostClose();
        if (openWindow)
            Find.WindowStack.Add(new Dialog_NewEra(era));
    }

    public override void DoWindowContents(Rect inRect)
    {
        float t = Time.realtimeSinceStartup - started;
        if (t >= FadeIn + Hold + FadeOut || Skipped())
        {
            Close(doCloseSound: false);
            return;
        }
        float shown = t < FadeIn ? t / FadeIn : t < FadeIn + Hold ? 1f : 1f - (t - FadeIn - Hold) / FadeOut;
        float lift = 1f - Mathf.Clamp01(t / FadeIn);

        GUI.color = new Color(Ink.r, Ink.g, Ink.b, Shade * shown);
        GUI.DrawTexture(inRect, BaseContent.WhiteTex);

        GUI.color = new Color(Gold.r, Gold.g, Gold.b, shown);
        Rect icon = new Rect(inRect.center.x - IconSize / 2f, inRect.center.y - IconSize * 0.75f + Rise * lift * lift, IconSize, IconSize);
        GUI.DrawTexture(icon, Icons[(int)era]);

        Text.Font = GameFont.Medium;
        Text.Anchor = TextAnchor.UpperCenter;
        Widgets.Label(new Rect(inRect.x, icon.yMax + 20f, inRect.width, 50f), title);
        Text.Anchor = TextAnchor.UpperLeft;
        Text.Font = GameFont.Small;
        GUI.color = Color.white;
    }

    private static bool Skipped()
    {
        Event e = Event.current;
        if (e.type != EventType.MouseDown && e.type != EventType.KeyDown)
            return false;
        e.Use();
        return true;
    }
}
