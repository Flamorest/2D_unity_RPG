using UnityEngine;

public class PlayerCounterAttackState : Playerstate
{
    private bool canCreateClone;     //在创造一次克隆体之后，就改为false,保证即使你同时弹反了两个目标也只会创造一个克隆体

    public PlayerCounterAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        canCreateClone = true;
        stateTimer = player.counterAttackDuration;
        player.anim.SetBool("SuccessfulCounterAttack", false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        player.SetZeroVelocity();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {

            //反击时，可以把敌人的弓箭打回去
            if (hit.GetComponent<Arrow_Controller>() != null)
            {
                hit.GetComponent<Arrow_Controller>().FlipArrow();
                SuccessfulCounterAttack();
            }


            if (hit.GetComponent<Enemy>() != null)
            {


                if (hit.GetComponent<Enemy>().CanBeStunned())
                {
                    SuccessfulCounterAttack();

                    player.skill.parry.UseSkill();      //parry的时候会回复血量


                    if (canCreateClone)
                    {
                        canCreateClone = false;
                        player.skill.parry.MakeMirageOnParry(hit.transform);
                    }
                }
            }
        }

        if (stateTimer < 0 || triggerCalled)
            stateMachine.changeState(player.idleState);
    }

    private void SuccessfulCounterAttack()
    {
        stateTimer = 10;    //任意大于1s
        player.anim.SetBool("SuccessfulCounterAttack", true);
    }
}
