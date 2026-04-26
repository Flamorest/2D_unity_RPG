using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_BattleState : EnemyState
{
    protected Enemy_Slime enemy;
    private Transform player;
    private int moveDir;

    public Slime_BattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Slime _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        player = PlayerManager.instance.player.transform;

        //玩家死亡后，敌人不会继续攻击了
        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemy.moveState);
    }


    public override void Update()
    {
        base.Update();

        if (enemy.IsPlayerDetected())
        {
            stateTimer = enemy.battleTime;

            if (enemy.IsPlayerDetected().distance < enemy.attackDistance)
            {
                if (CanAttack())
                    stateMachine.ChangeState(enemy.attackState);
            }
        }
        else
        {
            if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemy.transform.position) < 7)
            {
                stateMachine.ChangeState(enemy.idleState);
            }
        }

        if (player.position.x > enemy.transform.position.x)
            moveDir = 1;
        else if (player.position.x < enemy.transform.position.x)
            moveDir = -1;

        if (enemy.IsPlayerDetected() && enemy.IsPlayerDetected().distance < enemy.attackDistance - .5f) 
            return;  //让敌人在玩家已经非常接近攻击范围时停止继续朝玩家移动。它会确保敌人在攻击准备状态下保持适当的距离，不会主动移动到距离玩家太近的地方，避免过早进入攻击范围。

        enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);


    }

    public override void Exit()
    {
        base.Exit();
    }

    //判断攻击冷却
    public bool CanAttack()
    {
        if (Time.time >= enemy.lastTimeAttacked + enemy.attackCoolDown)
        {
            enemy.attackCoolDown = Random.Range(enemy.minAttackCoolDown, enemy.maxAttackCoolDown);  //每一次攻击的冷却是随机的，形成快慢刀的效果

            enemy.lastTimeAttacked = Time.time;
            return true;
        }
        return false;
    }
}
