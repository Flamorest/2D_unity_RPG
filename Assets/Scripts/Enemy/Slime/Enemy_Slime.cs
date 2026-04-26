using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum SlimeType { big, medium,small}
public class Enemy_Slime : Enemy
{
    [Header("Slime Spesific")]
    [SerializeField] private SlimeType slimeType;
    [SerializeField] private int slimesToCreate;
    [SerializeField] private GameObject slimePrefab;
    [SerializeField] private Vector2 minCreationVelocity;
    [SerializeField] private Vector2 maxCreationVelocity;

    public Slime_IdleState idleState { get; private set; }
    public Slime_MoveState moveState { get; private set; }
    public Slime_BattleState battleState { get; private set; }
    public Slime_AttackAtate attackState { get; private set; }
    public Slime_StunnedState stunnedState { get; private set; }
    public Slime_DeadState deadState { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        SetupDefaultFacingDirection(-1);    //设置敌人的sprite的默认朝向

        idleState = new Slime_IdleState(this, stateMachine, "Idle", this);
        moveState = new Slime_MoveState(this, stateMachine, "Move", this);
        battleState = new Slime_BattleState(this, stateMachine, "Move", this);
        attackState = new Slime_AttackAtate(this, stateMachine, "Attack", this);
        stunnedState = new Slime_StunnedState(this, stateMachine, "Stunned", this);
        deadState = new Slime_DeadState(this, stateMachine, "Idle", this);    //不用bool来限定，而是使用最后播放的动画
    }




    protected override void Start()
    {
        base.Start();

        stateMachine.Initialize(idleState);

    }

    protected override void Update()
    {
        base.Update();
    }

    public override bool CanBeStunned()      //这个函数实现了转换到stunnedstate
    {
        if (base.CanBeStunned())
        {
            stateMachine.ChangeState(stunnedState);
            return true;
        }
        return false;
    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);

        if (slimeType == SlimeType.small)
            return;

        CreateSlimes(slimesToCreate, slimePrefab);

    }

    //根据设定的史莱姆数量创建史莱姆
    private void CreateSlimes(int _amountOfSlimes, GameObject _slimePrefab)
    {
        for (int i = 0; i < _amountOfSlimes; i++)
        {
            GameObject newSlimes = Instantiate(_slimePrefab, transform.position, Quaternion.identity);

            newSlimes.GetComponent<Enemy_Slime>().SetupSlime(facingDir);
        }
    }

    //设置史莱姆的状态
    public void SetupSlime(int _facingDir)
    {
        if (_facingDir != facingDir)
            Flip();

        float xVelocity = Random.Range(minCreationVelocity.x, maxCreationVelocity.x);
        float yVelocity = Random.Range(minCreationVelocity.y, maxCreationVelocity.y);

        isKnocked = true;   //过程会被任意状态打断

        GetComponent<Rigidbody2D>().velocity = new Vector2(xVelocity * -facingDir, yVelocity);

        Invoke("CancelKnockBack", 1.5f);
    }

    private void CancelKnockBack() => isKnocked = false;

}
