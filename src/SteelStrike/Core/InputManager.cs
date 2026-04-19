using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace SteelStrike.Core;

public sealed class InputManager : IInput
{
    public KeyboardState PreviousKeyboard { get; private set; }
    public KeyboardState CurrentKeyboard { get; private set; }
    public GamePadState PreviousGamepad1 { get; private set; }
    public GamePadState CurrentGamepad1 { get; private set; }
    public GamePadState PreviousGamepad2 { get; private set; }
    public GamePadState CurrentGamepad2 { get; private set; }

    public IInput P1 { get; }
    public IInput P2 { get; }

    public InputManager()
    {
        // Player 1: WASD + Space jump, Left Shift dash, F shoot, no up/down (W still W=jump? use X for jump-like; W is aim-up)
        // Simpler: P1 movement = A/D. Jump = Space. Dash = LeftShift. Shoot = F. Aim = W/S. Pause = Esc.
        P1 = new PlayerBinding(this, new BindingConfig(
            left: Keys.A, right: Keys.D, aimUp: Keys.W, aimDown: Keys.S,
            jump: Keys.Space, dash: Keys.LeftShift, shoot: Keys.F, pause: Keys.Escape,
            gamepadIndex: PlayerIndex.One));

        // Player 2: arrow keys move. Jump = RightShift. Dash = RCtrl. Shoot = Enter. Aim = Up/Down.
        P2 = new PlayerBinding(this, new BindingConfig(
            left: Keys.Left, right: Keys.Right, aimUp: Keys.Up, aimDown: Keys.Down,
            jump: Keys.RightShift, dash: Keys.RightControl, shoot: Keys.Enter, pause: Keys.P,
            gamepadIndex: PlayerIndex.Two));
    }

    public void Update()
    {
        PreviousKeyboard = CurrentKeyboard;
        CurrentKeyboard = Keyboard.GetState();
        PreviousGamepad1 = CurrentGamepad1;
        CurrentGamepad1 = GamePad.GetState(PlayerIndex.One);
        PreviousGamepad2 = CurrentGamepad2;
        CurrentGamepad2 = GamePad.GetState(PlayerIndex.Two);
    }

    public bool IsDown(Keys key) => CurrentKeyboard.IsKeyDown(key);
    public bool WasPressed(Keys key) => CurrentKeyboard.IsKeyDown(key) && !PreviousKeyboard.IsKeyDown(key);
    public bool WasReleased(Keys key) => !CurrentKeyboard.IsKeyDown(key) && PreviousKeyboard.IsKeyDown(key);

    public bool IsDown(Buttons button) => CurrentGamepad1.IsButtonDown(button);
    public bool WasPressed(Buttons button) => CurrentGamepad1.IsButtonDown(button) && PreviousGamepad1.IsButtonUp(button);

    // --- "any-input" IInput impl for menu screens and single-player use cases ---
    public float MoveAxisX()
    {
        float axis = CurrentGamepad1.ThumbSticks.Left.X;
        if (IsDown(Keys.Left) || IsDown(Keys.A)) axis -= 1f;
        if (IsDown(Keys.Right) || IsDown(Keys.D)) axis += 1f;
        return System.Math.Clamp(axis, -1f, 1f);
    }

    public float AimAxisY()
    {
        float axis = -CurrentGamepad1.ThumbSticks.Left.Y;
        if (IsDown(Keys.Up) || IsDown(Keys.W)) axis -= 1f;
        if (IsDown(Keys.Down) || IsDown(Keys.S)) axis += 1f;
        return System.Math.Clamp(axis, -1f, 1f);
    }

    public bool JumpPressed() => WasPressed(Keys.Space) || WasPressed(Keys.W) || WasPressed(Keys.Up) || WasPressed(Buttons.A);
    public bool JumpHeld() => IsDown(Keys.Space) || IsDown(Keys.W) || IsDown(Keys.Up) || IsDown(Buttons.A);
    public bool DashPressed() => WasPressed(Keys.LeftShift) || WasPressed(Keys.RightShift) || WasPressed(Buttons.X);
    public bool ShootPressed() => WasPressed(Keys.F) || WasPressed(Keys.Enter) || WasPressed(Buttons.B) || WasPressed(Buttons.RightTrigger);
    public bool ShootHeld() => IsDown(Keys.F) || IsDown(Keys.Enter) || IsDown(Buttons.B) || IsDown(Buttons.RightTrigger);
    public bool PausePressed() => WasPressed(Keys.Escape) || WasPressed(Keys.P) || WasPressed(Buttons.Start);
}

public readonly record struct BindingConfig(
    Keys left, Keys right, Keys aimUp, Keys aimDown,
    Keys jump, Keys dash, Keys shoot, Keys pause,
    PlayerIndex gamepadIndex);

public sealed class PlayerBinding : IInput
{
    private readonly InputManager _hub;
    private readonly BindingConfig _cfg;

    public PlayerBinding(InputManager hub, BindingConfig cfg)
    {
        _hub = hub;
        _cfg = cfg;
    }

    private GamePadState CurrentGP() => _cfg.gamepadIndex == PlayerIndex.One ? _hub.CurrentGamepad1 : _hub.CurrentGamepad2;
    private GamePadState PrevGP() => _cfg.gamepadIndex == PlayerIndex.One ? _hub.PreviousGamepad1 : _hub.PreviousGamepad2;

    private bool KDown(Keys k) => _hub.CurrentKeyboard.IsKeyDown(k);
    private bool KPressed(Keys k) => _hub.CurrentKeyboard.IsKeyDown(k) && !_hub.PreviousKeyboard.IsKeyDown(k);
    private bool GDown(Buttons b) => CurrentGP().IsButtonDown(b);
    private bool GPressed(Buttons b) => CurrentGP().IsButtonDown(b) && PrevGP().IsButtonUp(b);

    public float MoveAxisX()
    {
        float axis = CurrentGP().ThumbSticks.Left.X;
        if (KDown(_cfg.left)) axis -= 1f;
        if (KDown(_cfg.right)) axis += 1f;
        return System.Math.Clamp(axis, -1f, 1f);
    }

    public float AimAxisY()
    {
        float axis = -CurrentGP().ThumbSticks.Left.Y;
        if (KDown(_cfg.aimUp)) axis -= 1f;
        if (KDown(_cfg.aimDown)) axis += 1f;
        return System.Math.Clamp(axis, -1f, 1f);
    }

    public bool JumpPressed() => KPressed(_cfg.jump) || GPressed(Buttons.A);
    public bool JumpHeld() => KDown(_cfg.jump) || GDown(Buttons.A);
    public bool DashPressed() => KPressed(_cfg.dash) || GPressed(Buttons.X);
    public bool ShootPressed() => KPressed(_cfg.shoot) || GPressed(Buttons.B) || GPressed(Buttons.RightTrigger);
    public bool ShootHeld() => KDown(_cfg.shoot) || GDown(Buttons.B) || GDown(Buttons.RightTrigger);
    public bool PausePressed() => KPressed(_cfg.pause) || GPressed(Buttons.Start);
}
