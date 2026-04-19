using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Core;
using SteelStrike.Graphics;
using SteelStrike.UI.Widgets;

namespace SteelStrike.Screens;

public sealed class MainMenuScreen : GameScreen
{
    private Texture2D _pixel = null!;
    private PixelFont _font = null!;
    private Menu _menu = null!;
    private DesertSky _sky = null!;
    private Camera2D _staticCam = null!;
    private CrtOverlay _crt = null!;
    private Transition _transition = null!;
    private bool _exitRequested;
    private float _time;

    public bool ExitRequested => _exitRequested;

    public override void LoadContent(ContentManager content)
    {
        var gd = ScreenManager.GraphicsDevice;
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _font = new PixelFont(_pixel);
        _sky = new DesertSky(_pixel, gd.Viewport.Width, gd.Viewport.Height);
        _staticCam = new Camera2D
        {
            ViewportSize = new Vector2(gd.Viewport.Width, gd.Viewport.Height),
            Position = new Vector2(500, 0),
        };
        _crt = new CrtOverlay(_pixel);
        _transition = new Transition(_pixel);

        _menu = new Menu(_font)
            .Add(new MenuItem("START MISSION", StartGame))
            .Add(new MenuItem("QUIT", () => _exitRequested = true));
    }

    public override void UnloadContent() => _pixel.Dispose();

    public override void HandleInput(InputManager input, GameTime gameTime) => _menu.HandleInput(input);

    public override void Update(GameTime gameTime)
    {
        float dt = Time.DeltaSeconds(gameTime);
        _time += dt;
        _sky.Update(dt);
        _transition.Update(dt);
        _staticCam.Position.X += 20f * dt;
    }

    public override void Draw(SpriteBatch sb, GameTime gameTime)
    {
        var gd = ScreenManager.GraphicsDevice;
        gd.Clear(new Color(20, 22, 28));
        int w = gd.Viewport.Width, h = gd.Viewport.Height;

        sb.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.NonPremultiplied);
        _sky.Draw(sb, _staticCam, w, h);

        // Big title "STEEL STRIKE" with military-stencil feel
        int logoY = (int)(h * 0.24f);
        int logoScale = 8;
        const string title = "STEEL STRIKE";
        int titleW = _font.MeasureWidth(title, logoScale);
        int titleX = w / 2 - titleW / 2;

        // Rear halo
        float pulse = 0.5f + 0.5f * MathF.Sin(_time * 2f);
        for (int i = 7; i >= 0; i--)
        {
            int a = (int)(50 + pulse * 30 - i * 5);
            if (a < 0) continue;
            sb.Draw(_pixel, new Rectangle(titleX - 30 - i * 6, logoY - 20 - i * 3, titleW + 60 + i * 12, _font.Height(logoScale) + 40 + i * 6),
                new Color(255, 120, 60, a));
        }
        // Black shadow
        _font.DrawCentered(sb, title, new Vector2(w / 2f + 4, logoY + _font.Height(logoScale) / 2 + 4), new Color(30, 20, 10, 230), logoScale);
        // Olive outline (4-dir)
        foreach (var (ox, oy) in new[] { (-3, 0), (3, 0), (0, -3), (0, 3) })
            _font.DrawCentered(sb, title, new Vector2(w / 2f + ox, logoY + _font.Height(logoScale) / 2 + oy), new Color(80, 72, 40), logoScale);
        // Sand fill
        _font.DrawCentered(sb, title, new Vector2(w / 2f, logoY + _font.Height(logoScale) / 2f), new Color(248, 228, 140), logoScale);

        // Subtitle
        _font.DrawCentered(sb, "MISSION M-1  DESERT DEPLOY", new Vector2(w / 2f, logoY + _font.Height(logoScale) + 40), new Color(220, 180, 100), scale: 3);
        _font.DrawCentered(sb, "INSERT COIN TO PLAY", new Vector2(w / 2f, logoY + _font.Height(logoScale) + 80), new Color(140, 180, 200, (int)(150 + pulse * 100)), scale: 2);

        // Menu
        DrawPanel(sb, w, h);
        _menu.Draw(sb, new Vector2(w / 2f, h * 0.7f), scale: 4);

        // Controls strip
        int helpY = h - 90;
        _font.DrawCentered(sb, "A D MOVE    W AIM UP    S CROUCH", new Vector2(w / 2f, helpY), new Color(200, 200, 200), scale: 2);
        _font.DrawCentered(sb, "SPACE JUMP    J FIRE    K GRENADE    ESC PAUSE", new Vector2(w / 2f, helpY + 26), new Color(200, 200, 200), scale: 2);
        _font.DrawCentered(sb, "ARROWS NAVIGATE    ENTER SELECT", new Vector2(w / 2f, helpY + 54), new Color(140, 140, 140), scale: 2);

        _crt.Draw(sb, w, h);
        _transition.Draw(sb, w, h);
        sb.End();
    }

    private void DrawPanel(SpriteBatch sb, int w, int h)
    {
        int panelW = 460;
        int panelH = 180;
        int px = w / 2 - panelW / 2;
        int py = (int)(h * 0.62f);

        sb.Draw(_pixel, new Rectangle(px, py, panelW, panelH), new Color(12, 20, 12, 200));
        sb.Draw(_pixel, new Rectangle(px, py, panelW, 2), new Color(220, 180, 80));
        sb.Draw(_pixel, new Rectangle(px, py + panelH - 2, panelW, 2), new Color(120, 96, 48));
        sb.Draw(_pixel, new Rectangle(px, py, 2, panelH), new Color(220, 180, 80));
        sb.Draw(_pixel, new Rectangle(px + panelW - 2, py, 2, panelH), new Color(120, 96, 48));
        // Corner brass studs
        foreach (var (cx, cy) in new[] { (px + 4, py + 4), (px + panelW - 10, py + 4), (px + 4, py + panelH - 10), (px + panelW - 10, py + panelH - 10) })
        {
            sb.Draw(_pixel, new Rectangle(cx, cy, 6, 6), new Color(180, 140, 60));
            sb.Draw(_pixel, new Rectangle(cx + 1, cy + 1, 2, 2), new Color(250, 220, 120));
        }
    }

    private void StartGame()
    {
        ScreenManager.Pop();
        ScreenManager.Push(new MissionScreen("M1_DesertDeploy"));
    }
}
