using Unity.VisualScripting;
using UnityEngine;

public class dash_Player : PlayerState
{
    float dashSpeed = 20f;
    float timeLasted;
    public dash_Player(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.lastDashTime = Time.time; // Đánh dấu thời điểm dash
        timeLasted = timeInGame;
        //Debug.Log("Dashing");
    }
    public override void Update()
    {
        base.Update();
        player.SetVelocity(player.moveInput.x * dashSpeed, player.moveInput.y * dashSpeed);
        if (timeInGame >= timeLasted + 0.3f)
        {
           stateMachine.ChangeState(player.idleState);
        }
    }
    public override void Exit()
    {
        base.Exit();
        player.SetVelocity(0, 0);
    }

}
