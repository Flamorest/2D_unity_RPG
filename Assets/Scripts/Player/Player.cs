using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity
{
    public bool isBusy { get; private set; }

    [Header("Attack Details")]
    public Vector2[] attackMovement;
    public float counterAttackDuration = .2f;
    

    [Header("Move Info")]
    public float moveSpeed = 12f;
    public float jumpForce;
    public float swordReturnImpact;
    private float defaultMoveSpeed;
    private float defaultJumpForce;

    [Header("Dash Info")]
    public float dashSpeed;
    public float dashDuration;
    private float defaultDashSpeed;
    public float dashDir { get; private set; }

    public SkillManager skill { get; private set; }
    public GameObject sword { get; private set; }
    public PlayerFX fx { get; private set; }


    #region States
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerPrimaryAttackState primaryAttackState { get; private set; }
    public PlayerCounterAttackState counterAttackState { get; private set; }
    public PlayerAimSwordState aimSwordState { get; private set; }
    public PlayerCatchSwordState catchSwordState { get; private set; }
    public PlayerBlackholeState blackhole { get; private set; }
    public PlayerDeadState deadState { get; private set; }

    #endregion


    protected override void Awake()
    {
        base.Awake();

        StateMachine=new PlayerStateMachine();
        idleState = new PlayerIdleState(this, StateMachine, "Idle");
        moveState = new PlayerMoveState(this, StateMachine, "Move");
        jumpState = new PlayerJumpState(this, StateMachine, "Jump");
        airState = new PlayerAirState(this, StateMachine, "Jump");
        dashState = new PlayerDashState(this, StateMachine, "Dash");
        wallSlideState = new PlayerWallSlideState(this, StateMachine, "WallSlide");
        wallJumpState = new PlayerWallJumpState(this,StateMachine, "Jump");

        primaryAttackState = new PlayerPrimaryAttackState(this, StateMachine, "Attack");
        counterAttackState = new PlayerCounterAttackState(this, StateMachine, "CounterAttack");

        aimSwordState = new PlayerAimSwordState(this, StateMachine, "AimSword");
        catchSwordState = new PlayerCatchSwordState(this, StateMachine, "CatchSword");
        blackhole = new PlayerBlackholeState(this, StateMachine, "Jump");

        deadState = new PlayerDeadState(this, StateMachine, "Die");

    }

    protected override void Start()
    {
        base.Start();

        fx = GetComponent<PlayerFX>();

        skill = SkillManager.instance;
        
        StateMachine.Initialize(idleState);

        defaultJumpForce = jumpForce;
        defaultMoveSpeed = moveSpeed;
        defaultDashSpeed = dashSpeed;
    }

    protected override void Update()
    {
        //暂停所有执行
        if (Time.timeScale == 0)
            return;

        base.Update();

        StateMachine.currentState.Update();

        CheckForDashInput();

        if (Input.GetKeyDown(KeyCode.F) && skill.crystal.crystalUnlocked)    //按F使用水晶转移技能，并只有在解锁了skill tree的技能后才能使用
            skill.crystal.CanUseSkill();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            Inventory.instance.UseFlask();

    }

    #region playerstats相关

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = (1 - _slowPercentage) * moveSpeed;
        jumpForce = (1 - _slowPercentage) * jumpForce;
        dashSpeed = (1 - _slowPercentage) * dashSpeed;
        anim.speed = (1 - _slowPercentage) * anim.speed;

        Invoke("ReturnDefaultSpeed", _slowDuration);   //在减速持续时间后，变回原速
    }

    public override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
        moveSpeed = defaultMoveSpeed;
    }

    public void AssignNewSword(GameObject _newSword)
    { 
        sword = _newSword;
    }

    public void CatchTheSword()
    {
        StateMachine.changeState(catchSwordState);
        Destroy(sword);
    }

    public void ExitBlackholeAbility()
    {
        StateMachine.changeState(airState);
    }

    public IEnumerable BusyFor(float _seconds)  //协程，允许你给代码加延迟
    { 
        isBusy= true;
        yield return new WaitForSeconds(_seconds);
        isBusy= false;
    }

    public void AnimationTrigger()=>StateMachine.currentState.AnimationFinishTrigger();

    private void CheckForDashInput()    //这个方法使得冲刺方向优先受到键盘控制，而不是角色朝向
    {
        if (IsWallDetected())   //在墙边无法冲刺
            return;

        if (skill.dash.dashUnlocked == false)       //技能树的技能需要解锁才可以使用冲刺
            return;


        if (Input.GetKeyDown(KeyCode.LeftShift) && SkillManager.instance.dash.CanUseSkill())
        {
         
            dashDir = Input.GetAxisRaw("Horizontal");
            if (dashDir == 0)
                dashDir=facingDir;
            
            StateMachine.changeState(dashState);
        }
    }
    #endregion

    protected override void SetupZeroKnockPower()
    {
        knockbackPower = new Vector2(0, 0);
    }


    public override void Die()
    {
        base.Die();

        StateMachine.changeState(deadState);
    }





}
