using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Core;

public sealed class ScreenManager
{
    private readonly List<GameScreen> _screens = new();
    private readonly List<GameScreen> _pendingAdds = new();
    private readonly List<GameScreen> _pendingRemoves = new();

    public ContentManager Content { get; }
    public SpriteBatch SpriteBatch { get; }
    public GraphicsDevice GraphicsDevice { get; }

    public ScreenManager(ContentManager content, SpriteBatch spriteBatch, GraphicsDevice graphicsDevice)
    {
        Content = content;
        SpriteBatch = spriteBatch;
        GraphicsDevice = graphicsDevice;
    }

    public IReadOnlyList<GameScreen> Screens => _screens;
    public GameScreen? TopScreen => _screens.Count == 0 ? null : _screens[^1];

    public void Push(GameScreen screen)
    {
        screen.ScreenManager = this;
        _pendingAdds.Add(screen);
    }

    public void Pop()
    {
        if (_screens.Count > 0) _pendingRemoves.Add(_screens[^1]);
    }

    public void Update(InputManager input, GameTime gameTime)
    {
        FlushPending();
        if (TopScreen is { } top)
        {
            top.HandleInput(input, gameTime);
            top.Update(gameTime);
        }
    }

    public void Draw(GameTime gameTime)
    {
        foreach (var screen in _screens) screen.Draw(SpriteBatch, gameTime);
    }

    private void FlushPending()
    {
        foreach (var s in _pendingRemoves)
        {
            s.UnloadContent();
            _screens.Remove(s);
        }
        _pendingRemoves.Clear();

        foreach (var s in _pendingAdds)
        {
            s.LoadContent(Content);
            _screens.Add(s);
        }
        _pendingAdds.Clear();
    }
}
