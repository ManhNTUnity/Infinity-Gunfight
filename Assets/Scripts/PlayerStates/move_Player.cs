using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class move_Player : PlayerState
{
    public move_Player(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        player.SetVelocity(player.moveInput.x * player.moveSpeed, player.moveInput.y  * player.moveSpeed    );
        if (player.moveInput.x == 0 &&   player.moveInput.y == 0)
            stateMachine.ChangeState(player.idleState);
    }
}
    