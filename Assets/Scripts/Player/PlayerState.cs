using UnityEngine;

public abstract class PlayerState : EntityState
{
    protected Player player;
    protected InputSystem_Actions input;

    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player;
        anim = player.anim;
        rb = player.rb;
        input = player.input;
    }
       
    public override void Update()
    {
        base.Update();
        // Kiểm tra cooldown trước khi dash
        if (input.Player.Dash.WasCompletedThisFrame() && Time.time >= player.lastDashTime + player.dashCooldown)
        {
            stateMachine.ChangeState(player.dashState);
        }

        if (input.Player.ThrowBomb.WasCompletedThisFrame() && PlayerStat.instance.CntBomb.GetValue() > 0 )
        {
            stateMachine.ChangeState(player.throwBombState);
        }
    }
}
