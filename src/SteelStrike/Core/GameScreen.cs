using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace SteelStrike.Core;

public abstract class GameScreen
{
    public ScreenManager ScreenManager { get; internal set; } = null!;
    public bool IsActive { get; internal set; } = true;

    public virtual void LoadContent(ContentManager content) { }
    public virtual void UnloadContent() { }

    public abstract void HandleInput(InputManager input, GameTime gameTime);
    public abstract void Update(GameTime gameTime);
    public abstract void Draw(SpriteBatch spriteBatch, GameTime gameTime);
}
