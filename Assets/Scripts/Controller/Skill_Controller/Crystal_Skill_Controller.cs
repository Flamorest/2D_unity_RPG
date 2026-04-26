
using Unity.VisualScripting;
using UnityEngine;

public class Crystal_Skill_Controller : MonoBehaviour
{
    private Animator anim => GetComponent<Animator>();
    private CircleCollider2D cd => GetComponent<CircleCollider2D>();

    private Player player;
    private float crystalExitTimer;

    private float moveSpeed;
    private bool canMove;
    private bool canExplode;
    private bool canGrow;
    private float growSpeed = 5;

    private Transform closestEnemy;
    [SerializeField] private LayerMask whatIsEnemy;


    public void SetupCrystal(float _crystalDuration, bool _canExplode, bool _canMove, float _moveSpeed, Transform _closestEnemy, Player _pkayer)
    {
        crystalExitTimer = _crystalDuration;
        canExplode = _canExplode;
        canMove = _canMove;
        moveSpeed = _moveSpeed;
        closestEnemy = _closestEnemy;
        player = _pkayer;
    }

    public void ChooseRandomEnemy()
    {
        float blackholeRadius=SkillManager.instance.blackHole.GetBlackRadius();

        Collider2D[] collider = Physics2D.OverlapCircleAll(transform.position, blackholeRadius, whatIsEnemy);

        if(collider.Length>0)       //确保collider中有对象
            closestEnemy = collider[Random.Range(0, collider.Length)].transform;
    }

    private void Update()
    {
        crystalExitTimer -= Time.deltaTime;

        if (crystalExitTimer < 0)
        {
            FinishCrystal();
        }

        if (canMove)
        {
            if (closestEnemy == null)
                return;

            transform.position = Vector2.MoveTowards(transform.position, closestEnemy.position, moveSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, closestEnemy.position) < 1.5)        //水晶和敌人距离小于1时，水晶爆炸
            {
                FinishCrystal();
                canMove = false;
            }
        }
        if (canGrow)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(3, 3), growSpeed * Time.deltaTime);
        }

    }

    private void AnimationExplodeEvent()    //这个事件可以找到范围内所有敌人，并对敌人造成伤害
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, cd.radius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                player.stats.DoMagicDamage(hit.GetComponent<CharacterStats>());

                ItemData_equipment equipedAmulet = Inventory.instance.GetEquipment(EquipmentType.Amulet);   //获得护符对象
                if (equipedAmulet != null)
                {
                    equipedAmulet.Effect(hit.transform);
                }



            }
        }
    }

    public void FinishCrystal()
    {
        if (canExplode)
        {
            canGrow = true;
            anim.SetTrigger("Explode");
        }
        else
            SelfDestroy();
    }

    public void SelfDestroy() => Destroy(gameObject);

}
