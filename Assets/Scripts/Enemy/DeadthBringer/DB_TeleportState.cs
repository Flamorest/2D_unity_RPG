using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DB_TeleportState : EnemyState
{
    private Enemy_DeadthBringer enemy;
    public DB_TeleportState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName,Enemy_DeadthBringer _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.stats.MakeInvincible(true);
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled)
        {
            if (enemy.CanSpellCast())
                stateMachine.ChangeState(enemy.spellCastState);
            else
                stateMachine.ChangeState(enemy.battleState);

        }
    }

    public override void Exit() 
    {
        base.Exit();

        enemy.stats.MakeInvincible(false);
    }

}
