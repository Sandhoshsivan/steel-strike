using Microsoft.Xna.Framework;

namespace SteelStrike.Core;

public static class Time
{
    public static float DeltaSeconds(GameTime gameTime) => (float)gameTime.ElapsedGameTime.TotalSeconds;
    public static float TotalSeconds(GameTime gameTime) => (float)gameTime.TotalGameTime.TotalSeconds;
}
