using UnityEngine;

public class Clone_Skill_Controller : MonoBehaviour
{
    private Player player;
    private SpriteRenderer sr;
    private Animator anim;
    [SerializeField] private float colorLosingSpeed;

    private float cloneTimer;
    private float attackMultiplier;
    [SerializeField] private Transform attackCheck;
    [SerializeField] private float attackCheckRadius = .8f;
    private Transform closestEnemy;


    private bool canDuplicateClone;
    private float chanceToDuplicate;
    private int facingDir = 1;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        cloneTimer -= Time.deltaTime;

        if (cloneTimer < 0)
        {
            sr.color = new Color(1, 1, 1, sr.color.a - (Time.deltaTime * colorLosingSpeed));

            if (sr.color.a <= 0)
                Destroy(gameObject);
        }
    }


    public void SetUpClone(Transform _newtransform,float _cloneDuration, bool _canAttack, Vector3 _offset, Transform _closestEnemy, bool _canDuplicateClone, float _chanceToDuplicate, Player _player, float _attackMultiplier)
    {
        if (_canAttack)
            anim.SetInteger("AttackNumber", Random.Range(1,4));
        

        transform.position = _newtransform.position + _offset;

        attackMultiplier = _attackMultiplier;   //克隆体的攻击倍率在AttackTrigger中设置，造成伤害的方法在PlayerStats中
        cloneTimer = _cloneDuration;
        closestEnemy = _closestEnemy;
        canDuplicateClone = _canDuplicateClone;
        chanceToDuplicate = _chanceToDuplicate;
        player = _player;

        FaceClosestTarget();
    }

    private void AnimationTrigger()
    {
        cloneTimer = -.1f;
    }

    private void AttackTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Entity>().SetupKnockbackDirection(transform);    //当角色受到攻击时，会产生一个击退效果，击退方向从攻击者位置指向被攻击者位置
               
                //player.stats.DoDamage(hit.GetComponent<CharacterStats>());  这行代码的克隆体使用的是完全角色的伤害，下面写了一个新方法来给克隆体的攻击进行设置
                PlayerStats playerStats = GetComponent<PlayerStats>();
                EnemyStats enemyStats = hit.GetComponent<EnemyStats>();

                playerStats.CloneDoDamage(enemyStats, attackMultiplier);

                if (player.skill.clone.canApplyOnHitEffect)
                {
                    ItemData_equipment weaponData = Inventory.instance.GetEquipment(EquipmentType.Weapon);
                    if (weaponData != null)    //获得装备类型，调用对应类型的装备效果
                        weaponData.Effect(hit.transform);


                }


                if (canDuplicateClone)
                {
                    if (Random.Range(0, 100) < chanceToDuplicate)  //35%的几率复制一个克隆体
                    {
                        
                        SkillManager.instance.clone.createClone(hit.transform, new Vector3(.5f * facingDir, 0));
                    }
                }
            }
        }

    }

    private void FaceClosestTarget()
    {

        if (closestEnemy != null)
        {
            if (transform.position.x > closestEnemy.position.x)
            {
                facingDir = -1;         //在运行AttackTrigger的时候，可以左攻击一下，右攻击一下
                transform.Rotate(0, 180, 0);
            }
        }
    }
}
