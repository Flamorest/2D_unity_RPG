using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPrimaryAttackState : Playerstate
{
    public int comboCounter { get; private set; }    //可以让不同武器在特定攻击次数改变特效

    private float lastTimeAttacked;
    private float comboWindow = 2;


    public PlayerPrimaryAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        AudioManager.instance.PlaySFX(2, null);       //也可以把出发声音的时刻放在攻击的animtiontrigger中

        xInput = 0; //这个代码修正了攻击几次之后，xinput变成-1的bug

        if (comboCounter > 2 || Time.time >= comboWindow + lastTimeAttacked)
            comboCounter = 0;

        player.anim.SetInteger("ComboCounter", comboCounter);

        //player.anim.speed = 3;    这行代码可以改变动画速度，这里改变了攻击的速度，但是要在Exit()函数中改回1

        #region Choose attack direct
        float attackDir = player.facingDir;
        if(xInput != 0)
            attackDir =xInput;
        #endregion  //可以改变攻击方向

        player.SetVelocity(player.attackMovement[comboCounter].x * attackDir, player.attackMovement[comboCounter].y);

        stateTimer = .1f;
    }

    public override void Exit()
    {
        base.Exit();

        player.StartCoroutine("BusyFor", .15f);  //协程，加0.1s的延迟

        comboCounter++;
        lastTimeAttacked=Time.time;     //记录最后一次攻击的时间
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer < 0)     //这个判断使角色不可以移动攻击
            player.SetZeroVelocity();

        if (triggerCalled)
        {
            stateMachine.changeState(player.idleState);
        }
    }
}
