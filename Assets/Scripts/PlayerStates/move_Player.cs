using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class move_Player : PlayerState
{
    
    public move_Player(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.dust.Play();
        AudioManager.instance.PlaySFX(2);
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(player.moveInput.x * player.moveSpeed, player.moveInput.y  * player.moveSpeed);
        if (player.moveInput.x == 0 &&   player.moveInput.y == 0)
            stateMachine.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();
        player.dust.Stop();
        AudioManager.instance.StopSFX(2);
    }
}
    