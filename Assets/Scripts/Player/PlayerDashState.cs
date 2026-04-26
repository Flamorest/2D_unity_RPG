using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : Playerstate
{
    private float afterImageTimer;

    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.skill.dash.CloneOnDash();    //这行代码将会解锁CloneOnDash的技能

        stateTimer = player.dashDuration;

        player.stats.MakeInvincible(true);  //让角色冲刺时无敌
    }

    public override void Exit()
    {
        base.Exit();

        player.skill.dash.CloneOnArrival();     //这行代码将会解锁CloneOnArrival技能

        player.SetVelocity(0, rb.velocity.y);
        
        player.stats.MakeInvincible(false);  //角色结束冲刺时取消无敌
    }

    public override void Update()
    {
        base.Update();

        if (player.IsWallDetected() && !player.IsGroundDetected())
        {
            stateMachine.changeState(player.wallSlideState);
        }

        player.SetVelocity(player.dashSpeed * player.dashDir, 0);

        if (stateTimer < 0)
        {
            stateMachine.changeState(player.idleState);
        }

        player.fx.CreateAfterImage();   //冲刺后，有残影的特效
    }
}
