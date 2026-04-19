using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Core;
using SteelStrike.Graphics;
using SteelStrike.UI.Widgets;

namespace SteelStrike.Screens;

public sealed class PauseScreen : GameScreen
{
    private Texture2D _pixel = null!;
    private PixelFont _font = null!;
    private Menu _menu = null!;

    public override void LoadContent(ContentManager content)
    {
        _pixel = new Texture2D(ScreenManager.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _font = new PixelFont(_pixel);
        _menu = new Menu(_font)
            .Add(new MenuItem("RESUME", () => ScreenManager.Pop()))
            .Add(new MenuItem("MAIN MENU", () =>
            {
                ScreenManager.Pop();
                ScreenManager.Pop();
                ScreenManager.Push(new MainMenuScreen());
            }));
    }

    public override void UnloadContent() => _pixel.Dispose();

    public override void HandleInput(InputManager input, GameTime gameTime)
    {
        _menu.HandleInput(input);
        if (input.PausePressed()) ScreenManager.Pop();
    }

    public override void Update(GameTime gameTime) { }

    public override void Draw(SpriteBatch sb, GameTime gameTime)
    {
        var gd = ScreenManager.GraphicsDevice;
        int w = gd.Viewport.Width, h = gd.Viewport.Height;
        sb.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.NonPremultiplied);
        sb.Draw(_pixel, new Rectangle(0, 0, w, h), new Color(0, 0, 0, 170));
        _font.DrawCentered(sb, "PAUSED", new Vector2(w / 2f, h / 3f), new Color(248, 228, 140), scale: 7);
        _menu.Draw(sb, new Vector2(w / 2f, h / 2f + 40), scale: 4);
        sb.End();
    }
}
