namespace SteelStrike.Core;

public interface IInput
{
    float MoveAxisX();
    float AimAxisY();         // -1 up, +1 down (for aiming)
    bool JumpPressed();
    bool JumpHeld();
    bool DashPressed();
    bool ShootPressed();
    bool ShootHeld();
    bool PausePressed();
}
