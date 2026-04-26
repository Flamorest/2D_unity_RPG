using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    [Header("Knockback info")]
    [SerializeField] protected Vector2 knockbackPower=new Vector2(7,12);
    [SerializeField] protected Vector2 knockbackOffset=new Vector2 (.5f,2);
    [SerializeField] protected float knockbackDuration=1;
    protected bool isKnocked;


    [Header("Collision Info")]
    public Transform attackCheck;
    public float attackCheckRadius=1.2f;
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckDistance=1;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckDistance=.8f;
    [SerializeField] protected LayerMask whatIsGround;

    #region Components
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public SpriteRenderer sr { get; private set; }
    public CapsuleCollider2D cd { get; private set; }
    public CharacterStats stats { get; private set; }   //这个script同时放在了敌人和角色里

    #endregion

    public int knockBackDir { get; private set; }   //控制收到攻击后的朝向
    public int facingDir { get; private set; } = 1;
    protected bool facingRight = true;

    public System.Action onFlipped;     //创建了一个事件

    protected virtual void Awake()
    { 
    
    }

    protected virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponentInChildren<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        stats = GetComponent<CharacterStats>();
        cd = GetComponentInChildren<CapsuleCollider2D>();
    }

    protected virtual void Update()
    { 
    
    }

    public virtual void SlowEntityBy(float _slowPercentage, float _slowDuration)
    { 
    
    }

    public virtual void ReturnDefaultSpeed()
    {
        anim.speed = 1;
    }

    public virtual void DamageImpact() => StartCoroutine("HitKnockBack");

    public virtual void SetupKnockbackDirection(Transform _damageDirection)     //这个方法用来根据收到攻击的方向，改变角色的朝向
    {
        if (_damageDirection.position.x > transform.position.x)
        {
            knockBackDir = -1;
        }
        else if (_damageDirection.position.x < transform.position.x)
        {
            knockBackDir = 1;
        }

        SetupZeroKnockPower();
    }

    protected virtual IEnumerator HitKnockBack()
    { 
        isKnocked= true;

        float xOffset = Random.Range(knockbackOffset.x, knockbackOffset.y); //给敌人一个随机的受击的力度，重叠在一起的敌人就不会一直重叠了

        if(knockbackPower.x > 0 || knockbackPower.y > 0)
            rb.velocity = new Vector2((knockbackPower.x + xOffset)* knockBackDir, knockbackPower.y);       //knockBackDir变量的值在SetupKnockbackDirection方法中改
        
        yield return new WaitForSeconds(knockbackDuration);
       
        isKnocked = false;
    }

    public void SetupKnockbackPower(Vector2 _knockbackPower)
    {
        knockbackPower = _knockbackPower;
    }

    protected virtual void SetupZeroKnockPower()
    { 
    
    }


    #region Velocity
    public void SetZeroVelocity()
    {
        if(isKnocked)
            { return; }

        rb.velocity = new Vector2(0, 0);
    }
    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        if(isKnocked)
            return;

        rb.velocity = new Vector2(_xVelocity, _yVelocity);
        FlipController(_xVelocity);
    }

    #endregion
    #region Collision
    public virtual bool IsGroundDetected() => Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);
    public virtual bool IsWallDetected() => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);

    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckDistance));
        Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + wallCheckDistance * facingDir, wallCheck.position.y));
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);
    }
    #endregion
    #region Flip
    public virtual void Flip()
    {
        facingDir = facingDir * -1;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);

        if(onFlipped != null)    //解决了player script在调用Flip时，不会订阅onFlipped，所以会产生的bug 
            onFlipped();         //一个事件，在这个事件发生的时候，同时会发生另一件事
    }

    public virtual void FlipController(float _x)
    {
        if (_x > 0 && !facingRight)
        {
            Flip();
        }
        else if (_x < 0 && facingRight)
        {
            Flip();
        }
    }

    public virtual void SetupDefaultFacingDirection(int _direction)
    {
        facingDir = _direction;

        if (facingDir == -1)
            facingRight = false;
    }
    #endregion

   
    public virtual void Die()
    { 
    
    }

}
