using UnityEngine;

public class DB_DeadState : EnemyState
{
    private Enemy_DeadthBringer enemy;

    public DB_DeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName,Enemy_DeadthBringer _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.anim.SetBool(enemy.lastAnimBoolName, true);
        enemy.anim.speed = 0;
        enemy.cd.enabled = false;       //关闭碰撞体积

        stateTimer = .1f;
    }

    public override void Update()
    {
        base.Update();

        if (stateTimer > 0)
            rb.velocity = new Vector2(0, 10);
    }
}
