using System;
using UnityEngine;
using Verse;

namespace Ascension.Eras;

// Draws an era's name from the letter sheet, whose spacing can change every frame.
[StaticConstructorOnStartup]
public static class EraLetters
{
    private const int Columns = 7;
    private const int Rows = 4;

    // A sheet cell's side as a share of the font size.
    private const float Cell = 192f / 144f;

    private static readonly Texture2D Sheet = ContentFinder<Texture2D>.Get("Ascension/Moment/Letters");

    // A to Z, as a share of the font size.
    private static readonly float[] Widths =
    {
        0.647f, 0.646f, 0.619f, 0.656f, 0.598f, 0.559f, 0.646f, 0.679f, 0.275f, 0.505f, 0.642f, 0.573f, 0.779f,
        0.700f, 0.646f, 0.623f, 0.657f, 0.652f, 0.616f, 0.481f, 0.655f, 0.587f, 0.847f, 0.567f, 0.503f, 0.544f
    };

    public static bool CanDraw(string text)
    {
        if (LanguageDatabase.activeLanguage != LanguageDatabase.defaultLanguage)
            return false;
        foreach (char c in text)
        {
            if (c < 'A' || c > 'Z')
                return false;
        }
        return true;
    }

    public static void Draw(string text, Vector2 center, float size, float spacing)
    {
        float width = spacing * Math.Max(0, text.Length - 1);
        foreach (char c in text)
            width += Widths[c - 'A'] * size;
        float x = center.x - width / 2f;
        float side = Cell * size;
        foreach (char c in text)
        {
            int index = c - 'A';
            float advance = Widths[index] * size;
            var cell = new Rect(index % Columns / (float)Columns, 1f - (index / Columns + 1) / (float)Rows, 1f / Columns, 1f / Rows);
            GUI.DrawTextureWithTexCoords(new Rect(x + advance / 2f - side / 2f, center.y - side / 2f, side, side), Sheet, cell);
            x += advance + spacing;
        }
    }
}
