using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Graphics;

/// <summary>
/// A tiny 3x5 pixel bitmap font built from rectangles — no font asset required.
/// Supports A–Z, 0–9, and common punctuation. Enough for the whole game UI.
/// </summary>
public sealed class PixelFont
{
    private const int GlyphW = 3;
    private const int GlyphH = 5;
    private readonly Texture2D _pixel;
    private readonly IReadOnlyDictionary<char, string> _glyphs;

    public PixelFont(Texture2D pixel)
    {
        _pixel = pixel;
        _glyphs = BuildGlyphs();
    }

    public int MeasureWidth(string text, int scale = 2, int spacing = 1)
    {
        int glyphs = 0;
        foreach (var c in text) if (c != ' ') glyphs++;
        int spaces = 0;
        foreach (var c in text) if (c == ' ') spaces++;
        int unitW = (GlyphW + spacing);
        return (glyphs * unitW + spaces * (GlyphW + spacing)) * scale;
    }

    public int Height(int scale = 2) => GlyphH * scale;

    public void Draw(SpriteBatch sb, string text, Vector2 position, Color color, int scale = 2, int spacing = 1)
    {
        float cursorX = position.X;
        foreach (var ch in text)
        {
            char key = char.ToUpperInvariant(ch);
            if (!_glyphs.TryGetValue(key, out var glyph))
            {
                cursorX += (GlyphW + spacing) * scale;
                continue;
            }

            for (int row = 0; row < GlyphH; row++)
            {
                for (int col = 0; col < GlyphW; col++)
                {
                    if (glyph[row * GlyphW + col] == '1')
                    {
                        sb.Draw(_pixel, new Rectangle(
                            (int)cursorX + col * scale,
                            (int)position.Y + row * scale,
                            scale, scale), color);
                    }
                }
            }
            cursorX += (GlyphW + spacing) * scale;
        }
    }

    public void DrawCentered(SpriteBatch sb, string text, Vector2 center, Color color, int scale = 2)
    {
        int w = MeasureWidth(text, scale);
        int h = Height(scale);
        Draw(sb, text, new Vector2(center.X - w / 2f, center.Y - h / 2f), color, scale);
    }

    private static Dictionary<char, string> BuildGlyphs()
    {
        // Rows top-to-bottom, 3 chars per row (concatenated = 15 chars per glyph).
        return new Dictionary<char, string>
        {
            ['A'] = "010" + "101" + "111" + "101" + "101",
            ['B'] = "110" + "101" + "110" + "101" + "110",
            ['C'] = "011" + "100" + "100" + "100" + "011",
            ['D'] = "110" + "101" + "101" + "101" + "110",
            ['E'] = "111" + "100" + "110" + "100" + "111",
            ['F'] = "111" + "100" + "110" + "100" + "100",
            ['G'] = "011" + "100" + "101" + "101" + "011",
            ['H'] = "101" + "101" + "111" + "101" + "101",
            ['I'] = "111" + "010" + "010" + "010" + "111",
            ['J'] = "001" + "001" + "001" + "101" + "010",
            ['K'] = "101" + "110" + "100" + "110" + "101",
            ['L'] = "100" + "100" + "100" + "100" + "111",
            ['M'] = "101" + "111" + "111" + "101" + "101",
            ['N'] = "101" + "111" + "111" + "111" + "101",
            ['O'] = "010" + "101" + "101" + "101" + "010",
            ['P'] = "110" + "101" + "110" + "100" + "100",
            ['Q'] = "010" + "101" + "101" + "011" + "011",
            ['R'] = "110" + "101" + "110" + "101" + "101",
            ['S'] = "011" + "100" + "010" + "001" + "110",
            ['T'] = "111" + "010" + "010" + "010" + "010",
            ['U'] = "101" + "101" + "101" + "101" + "010",
            ['V'] = "101" + "101" + "101" + "101" + "010",
            ['W'] = "101" + "101" + "111" + "111" + "101",
            ['X'] = "101" + "101" + "010" + "101" + "101",
            ['Y'] = "101" + "101" + "010" + "010" + "010",
            ['Z'] = "111" + "001" + "010" + "100" + "111",
            ['0'] = "111" + "101" + "101" + "101" + "111",
            ['1'] = "010" + "110" + "010" + "010" + "111",
            ['2'] = "110" + "001" + "010" + "100" + "111",
            ['3'] = "110" + "001" + "010" + "001" + "110",
            ['4'] = "101" + "101" + "111" + "001" + "001",
            ['5'] = "111" + "100" + "110" + "001" + "110",
            ['6'] = "011" + "100" + "110" + "101" + "010",
            ['7'] = "111" + "001" + "010" + "010" + "010",
            ['8'] = "010" + "101" + "010" + "101" + "010",
            ['9'] = "010" + "101" + "011" + "001" + "110",
            [':'] = "000" + "010" + "000" + "010" + "000",
            ['.'] = "000" + "000" + "000" + "000" + "010",
            ['-'] = "000" + "000" + "111" + "000" + "000",
            ['!'] = "010" + "010" + "010" + "000" + "010",
            ['?'] = "110" + "001" + "010" + "000" + "010",
            ['/'] = "001" + "001" + "010" + "100" + "100",
            [' '] = "000" + "000" + "000" + "000" + "000",
        };
    }
}
