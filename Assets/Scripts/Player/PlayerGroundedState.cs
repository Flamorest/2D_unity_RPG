using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : Playerstate
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.R) && player.skill.blackHole.blackholeUnlocked)
        {
            if (player.skill.blackHole.cooldownTimer > 0)
            {
                player.fx.CreatPopUpText("Cooldown");   //技能在冷却时，会有文字特效
                return;
            }
            stateMachine.changeState(player.blackhole);
        }
        if (Input.GetKeyDown(KeyCode.Mouse1) && HasNoSword() && player.skill.sword.swordUnlock)     //y要使用技能，要保证有，并且skill tree中已经解锁
            stateMachine.changeState(player.aimSwordState);

        if (Input.GetKeyDown(KeyCode.Q) && player.skill.parry.parryUnlocked)    //要使用parry技能，要保证parry技能在skilltree中是解锁的
            stateMachine.changeState(player.counterAttackState);

        if (Input.GetKeyDown(KeyCode.Mouse0))   //如果使用GetKey方法，可是让角色按住鼠标攻击
            stateMachine.changeState(player.primaryAttackState);

        if (!player.IsGroundDetected())
            stateMachine.changeState(player.airState);

        if (Input.GetKeyDown(KeyCode.Space) && player.IsGroundDetected()) //第二个条件使角色不能无限跳跃,同时，角色不能跳到敌人的头上
            stateMachine.changeState(player.jumpState);
        
    }

    private bool HasNoSword()
    {
        if (!player.sword)
            return true;
        player.sword.GetComponent<Sword_Skill_Controller2>().ReturnSword();
        return false;
    }
}
