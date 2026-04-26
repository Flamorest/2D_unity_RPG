
using UnityEngine;

public class Enemy_DeadthBringer : Enemy
{
    #region
    public DB_AttackState attackState { get; private set; }
    public DB_BattleState battleState { get; private set; }
    public DB_DeadState deadState { get; private set; }
    public DB_IdleState idleState { get; private set; }
    public DB_SpellCastState spellCastState { get; private set; }
    public DB_TeleportState teleportState { get; private set; }
    #endregion

    public bool bossFightBegun;

    [Header("Spell cast details")]
    [SerializeField] private GameObject spellPrefab;
    public int amountOfSpells;
    public float spellCoolDown;
    public float lastTimeCast;
    [SerializeField] private float SpellStateCoolDown;
    [SerializeField] private Vector2 spellOffset;

    [Header("Teleport details")]
    [SerializeField] private BoxCollider2D arena;
    [SerializeField] private Vector2 surroundingCheckSize;
    public float chanceToTeleport;
    public float defaultChanceToTeleport = 25;
 
    protected override void Awake()
    {
        base.Awake();

        SetupDefaultFacingDirection(-1);

        attackState = new DB_AttackState(this, stateMachine, "Attack", this);
        battleState = new DB_BattleState(this, stateMachine, "Move", this);
        deadState = new DB_DeadState(this, stateMachine, "Idle", this);
        idleState = new DB_IdleState(this, stateMachine, "Idle", this);
        spellCastState = new DB_SpellCastState(this, stateMachine, "SpellCast", this);
        teleportState = new DB_TeleportState(this, stateMachine, "Teleport", this);

    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }

    //进行CastSpell的攻击方式
    public void CastSpell()
    {
        Player player = PlayerManager.instance.player;
        float xOffset = 0;

        if (player.rb.velocity.x != 0)
            xOffset = player.facingDir * spellOffset.x;

        //它会获取玩家，并检查玩家的移动速度。如果玩家在移动，它会根据玩家的朝向 (facingDir) 和 spellOffset.x 计算一个预判位置。
        Vector3 spellPosition = new Vector3(player.transform.position.x + xOffset, player.transform.position.y + spellOffset.y);

        GameObject newSpell = Instantiate(spellPrefab, spellPosition, Quaternion.identity);
        newSpell.GetComponent<DB_Spell_Controller>().SetupSpell(stats);
    }


    public void FindPosition()
    {
        float x = Random.Range(arena.bounds.min.x + 3, arena.bounds.max.x - 3);
        float y = Random.Range(arena.bounds.min.y + 3, arena.bounds.max.y - 3);

        transform.position = new Vector3(x, y);
        //生成坐标后，它会通过 GroundBelow() 检测下方地面的位置，并将 Boss 的 Y 轴位置调整到地面上（distance 计算），确保 Boss 站在地上而不是悬空。
        transform.position = new Vector3(transform.position.x, transform.position.y - GroundBelow().distance + (cd.size.y / 2));

        if (!GroundBelow() || SomethingIsAround())
        {
            Debug.Log("Finding new position");
            FindPosition();
        }
    }


    //向下发射射线（Raycast），检测下方是否有地面层（whatIsGround）。
    private RaycastHit2D GroundBelow() => Physics2D.Raycast(transform.position, Vector2.down, 100, whatIsGround);

    //在自身周围发射盒形射线（BoxCast），检测是否有碰撞体，防止传送进墙壁里。
    private bool SomethingIsAround() => Physics2D.BoxCast(transform.position, surroundingCheckSize, 0, Vector2.zero, 0, whatIsGround);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y - GroundBelow().distance));
        Gizmos.DrawWireCube(transform.position, surroundingCheckSize);
    }

    public bool CanTeleport()
    {
        if (Random.Range(0, 100) <= chanceToTeleport)
        {
            chanceToTeleport = defaultChanceToTeleport;
            Debug.Log("can teleport state");
            return true;
        }
        return false;
    }

    public bool CanSpellCast()
    {
    
        if (Time.time >= lastTimeCast+SpellStateCoolDown)
        {

            return true;
        }
        return false;
    
    }

}
