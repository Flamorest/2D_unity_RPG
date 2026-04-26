using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBlackholeState : Playerstate
{
    public float flyTime = .4f;
    private bool skillUsed;

    private float defaultGravity;

    public PlayerBlackholeState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();

        defaultGravity=player.rb.gravityScale;

        skillUsed = false;
        stateTimer = flyTime;

        rb.gravityScale = 0;
    }

    public override void Exit()
    {
        base.Exit();

        player.rb.gravityScale = defaultGravity;

        player.fx.MakeTransparent(false);  //在释放技能时角色会透明，现在将角色颜色变回来
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer > 0)
            rb.velocity = new Vector2(0, 15);
        if (stateTimer < 0)
        {
            rb.velocity = new Vector2(0, -.1f);
            if (!skillUsed)
            {
                player.skill.blackHole.CanUseSkill();
                skillUsed = true;
            }
        }

        if (player.skill.blackHole.SkillCompeleted())
            stateMachine.changeState(player.airState);

    }
}
