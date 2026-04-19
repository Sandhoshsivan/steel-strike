using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SteelStrike.Audio;
using SteelStrike.Core;
using SteelStrike.Graphics;

namespace SteelStrike.UI.Widgets;

public sealed class MenuItem
{
    public string Label { get; }
    public Action OnSelect { get; }
    public bool Enabled { get; set; } = true;
    public MenuItem(string label, Action onSelect) { Label = label; OnSelect = onSelect; }
}

/// <summary>
/// Vertical keyboard-driven menu. Up/Down (or W/S) navigate, Enter/Space activates.
/// </summary>
public sealed class Menu
{
    private readonly List<MenuItem> _items = new();
    private int _selected;
    private readonly PixelFont _font;

    public Menu(PixelFont font) => _font = font;

    public Menu Add(MenuItem item) { _items.Add(item); return this; }

    public void HandleInput(InputManager input)
    {
        if (_items.Count == 0) return;

        bool moved = false;
        if (input.WasPressed(Keys.Down) || input.WasPressed(Keys.S) || input.WasPressed(Buttons.DPadDown))
            { _selected = (_selected + 1) % _items.Count; moved = true; }
        else if (input.WasPressed(Keys.Up) || input.WasPressed(Keys.W) || input.WasPressed(Buttons.DPadUp))
            { _selected = (_selected - 1 + _items.Count) % _items.Count; moved = true; }

        if (moved) Game1.Audio?.Play(Sfx.MenuMove);

        if (input.WasPressed(Keys.Enter) || input.WasPressed(Keys.Space) || input.WasPressed(Buttons.A))
        {
            var item = _items[_selected];
            if (item.Enabled)
            {
                Game1.Audio?.Play(Sfx.MenuSelect);
                item.OnSelect();
            }
        }
    }

    private float _pulse;

    public void Tick(float dt) => _pulse += dt;

    public void Draw(SpriteBatch sb, Vector2 center, int scale = 3, int lineSpacing = 12)
    {
        _pulse += 0.016f; // allow draw-time animation if Tick isn't called
        int h = _font.Height(scale);
        int totalH = _items.Count * h + (_items.Count - 1) * lineSpacing;
        float y = center.Y - totalH / 2f;

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            bool isSelected = i == _selected;
            var color = !item.Enabled ? new Color(80, 80, 90)
                : isSelected ? new Color(255, 220, 80)
                : new Color(220, 220, 230);

            int textW = _font.MeasureWidth(item.Label, scale);
            float rowY = y + h / 2f;

            if (isSelected && item.Enabled)
            {
                // Soft halo behind the selection, pulsing
                float pulseA = 70f + 30f * MathF.Sin(_pulse * 4f);
                int glowW = textW + 80;
                int glowH = h + 16;
                var _pixel = GetPixel(sb);
                sb.Draw(_pixel, new Rectangle((int)(center.X - glowW / 2f), (int)(rowY - glowH / 2f), glowW, glowH),
                    new Color(255, 200, 90, (int)(pulseA * 0.4f)));
                // Animated arrows
                float arrowOffset = MathF.Sin(_pulse * 6f) * 4f;
                _font.Draw(sb, "> ", new Vector2(center.X - textW / 2f - 28 - arrowOffset, rowY - h / 2f), color, scale);
                _font.Draw(sb, " <", new Vector2(center.X + textW / 2f + 8 + arrowOffset, rowY - h / 2f), color, scale);
            }
            _font.DrawCentered(sb, item.Label, new Vector2(center.X, rowY), color, scale);
            y += h + lineSpacing;
        }
    }

    private static Texture2D GetPixel(SpriteBatch sb)
    {
        // No direct accessor — callers responsible for having drawn a pixel via the font first.
        // We exploit the fact that PixelFont shares the same 1x1 texture by sneaking it out of the internal field via reflection would be ugly.
        // Instead we create-and-cache a 1x1 pixel on the GraphicsDevice.
        return _cachedPixel ??= CreatePixel(sb.GraphicsDevice);
    }

    private static Texture2D? _cachedPixel;
    private static Texture2D CreatePixel(GraphicsDevice gd)
    {
        var t = new Texture2D(gd, 1, 1);
        t.SetData(new[] { Color.White });
        return t;
    }
}
