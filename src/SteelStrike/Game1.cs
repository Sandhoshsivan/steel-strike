using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SteelStrike.Audio;
using SteelStrike.Core;
using SteelStrike.Screens;

namespace SteelStrike;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private ScreenManager _screenManager = null!;
    private InputManager _input = null!;
    private AudioManager? _audio;

    public static AudioManager? Audio { get; private set; }

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "Steel Strike — Mission M-1";
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        _input = new InputManager();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screenManager = new ScreenManager(Content, _spriteBatch, GraphicsDevice);
        try
        {
            _audio = new AudioManager();
            Audio = _audio;
            // Keep SFX from the chiptune synth (shoot/hit/pickup) but replace music with a real OGG track
            OggMusic.PlayLoop("sunny-music/SunnyLand Music/adventure pack 2 ogg/up_and_right.ogg", volume: 0.45f);
        }
        catch (System.Exception) { Audio = null; }
        _screenManager.Push(new MainMenuScreen());
    }

    protected override void Update(GameTime gameTime)
    {
        _input.Update();
        _screenManager.Update(_input, gameTime);
        if (_screenManager.TopScreen is MainMenuScreen { ExitRequested: true }) Exit();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _screenManager.Draw(gameTime);
        base.Draw(gameTime);
    }

    protected override void UnloadContent()
    {
        _audio?.Dispose();
        base.UnloadContent();
    }
}
