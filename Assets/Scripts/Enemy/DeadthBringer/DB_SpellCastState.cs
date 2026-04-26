using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DB_SpellCastState : EnemyState
{
    private Enemy_DeadthBringer enemy;

    private int amountOdSpells;
    private float spellTimer;

    public DB_SpellCastState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_DeadthBringer _enemy ) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = 5;

        amountOdSpells = enemy.amountOfSpells;
        spellTimer = .5f;
    }

    //调用 CanCast()，如果返回 true，就调用主脚本的 enemy.CastSpell() 生成法术物体
    public override void Update()
    {
        base.Update();

        spellTimer -= Time.deltaTime;

     
        if (CanCast())
            enemy.CastSpell();

        if (amountOdSpells <= 0)
            stateMachine.ChangeState(enemy.teleportState);
       
    }

    
    public override void Exit()
    {
        base.Exit();

        //记录这次施法结束的时间。这非常重要，它是给主脚本计算“下一次什么时候能进入施法状态”用的。
        enemy.lastTimeCast = Time.time;
    }

    private bool CanCast()
    {
        if (amountOdSpells > 0 && spellTimer < 0)
        {
            amountOdSpells--;
            spellTimer = enemy.spellCoolDown;

            return true;
        }
        return false;
    }

}
