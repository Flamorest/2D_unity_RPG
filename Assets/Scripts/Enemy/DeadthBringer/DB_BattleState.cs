using UnityEngine;

public class DB_BattleState : EnemyState
{
    private Transform player;
    private Enemy_DeadthBringer enemy;
    private int moveDir;

    public DB_BattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName,Enemy_DeadthBringer _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();


       

        player = PlayerManager.instance.player.transform;

        //玩家死亡后，敌人不会继续攻击了
        //if (player.GetComponent<PlayerStats>().isDead)
            //stateMachine.ChangeState(enemy.moveState);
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
                {
                    stateMachine.ChangeState(enemy.attackState);
                }
                else
                {
                    stateMachine.ChangeState(enemy.idleState);
                }
            }
        }
        //boss会一直攻击，不会进入IDELSATETE
        //else
        //{
        //    if (stateTimer < 0 || Vector2.Distance(player.transform.position, enemy.transform.position) > 7)
        //    {
        //        stateMachine.ChangeState(enemy.idleState);
        //    }
        //}

        if (player.position.x > enemy.transform.position.x)
            moveDir = 1;
        else if (player.position.x < enemy.transform.position.x)
            moveDir = -1;

        //敌人不会一直走，走到和角色重合
        if (enemy.IsPlayerDetected() && enemy.IsPlayerDetected().distance < enemy.attackDistance - .1f)
            return;

        Debug.Log("Iam moving");
        enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);


    }

    public override void Exit()
    {
        base.Exit();
    }

    public bool CanAttack()
    {
        if (Time.time >= enemy.lastTimeAttacked + enemy.attackCoolDown)
        {
            // 关键点：随机设置下一次的冷却时间
            enemy.attackCoolDown = Random.Range(enemy.minAttackCoolDown, enemy.maxAttackCoolDown);  //每一次攻击的冷却是随机的，形成快慢刀的效果

            enemy.lastTimeAttacked = Time.time;
            return true;
        }
        return false;
    }
}

