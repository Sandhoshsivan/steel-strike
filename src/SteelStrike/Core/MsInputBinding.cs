using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using SteelStrike.Entities;

namespace SteelStrike.Core;

/// <summary>
/// Metal Slug-style control binding: 8-way move, Z=jump, X=shoot (hold to auto-fire), C=grenade.
/// Up arrow aims rifle up, Down crouches. Keyboard primary, gamepad optional.
/// </summary>
public sealed class MsInputBinding : IMsInput
{
    private readonly InputManager _hub;
    private readonly Keys _left, _right, _up, _down, _jump, _shoot, _grenade, _pause;

    public MsInputBinding(InputManager hub,
        Keys left, Keys right, Keys up, Keys down,
        Keys jump, Keys shoot, Keys grenade, Keys pause)
    {
        _hub = hub;
        _left = left; _right = right; _up = up; _down = down;
        _jump = jump; _shoot = shoot; _grenade = grenade; _pause = pause;
    }

    private KeyboardState Kb => _hub.CurrentKeyboard;
    private KeyboardState PrevKb => _hub.PreviousKeyboard;
    private GamePadState Gp => _hub.CurrentGamepad1;
    private GamePadState PrevGp => _hub.PreviousGamepad1;

    public float MoveAxisX()
    {
        float axis = Gp.ThumbSticks.Left.X;
        if (Kb.IsKeyDown(_left)) axis -= 1f;
        if (Kb.IsKeyDown(_right)) axis += 1f;
        return System.Math.Clamp(axis, -1f, 1f);
    }

    public float AimAxisY()
    {
        float axis = -Gp.ThumbSticks.Left.Y;
        if (Kb.IsKeyDown(_up)) axis -= 1f;
        if (Kb.IsKeyDown(_down)) axis += 1f;
        return System.Math.Clamp(axis, -1f, 1f);
    }

    public bool MoveHeld() => Kb.IsKeyDown(_left) || Kb.IsKeyDown(_right) || System.Math.Abs(Gp.ThumbSticks.Left.X) > 0.2f;

    public bool JumpPressed() => Kb.IsKeyDown(_jump) && !PrevKb.IsKeyDown(_jump)
        || (Gp.IsButtonDown(Buttons.A) && PrevGp.IsButtonUp(Buttons.A));
    public bool JumpHeld() => Kb.IsKeyDown(_jump) || Gp.IsButtonDown(Buttons.A);

    public bool CrouchHeld() => Kb.IsKeyDown(_down) || Gp.ThumbSticks.Left.Y < -0.6f;

    public bool ShootPressed() => Kb.IsKeyDown(_shoot) && !PrevKb.IsKeyDown(_shoot)
        || (Gp.IsButtonDown(Buttons.X) && PrevGp.IsButtonUp(Buttons.X));
    public bool ShootHeld() => Kb.IsKeyDown(_shoot) || Gp.IsButtonDown(Buttons.X);

    public bool GrenadePressed() => Kb.IsKeyDown(_grenade) && !PrevKb.IsKeyDown(_grenade)
        || (Gp.IsButtonDown(Buttons.B) && PrevGp.IsButtonUp(Buttons.B));

    public bool PausePressed() => (Kb.IsKeyDown(_pause) && !PrevKb.IsKeyDown(_pause))
        || (Gp.IsButtonDown(Buttons.Start) && PrevGp.IsButtonUp(Buttons.Start));

    public static MsInputBinding Default(InputManager hub) => new(hub,
        left: Keys.A, right: Keys.D, up: Keys.W, down: Keys.S,
        jump: Keys.Space, shoot: Keys.J, grenade: Keys.K, pause: Keys.Escape);
}
