using UnityEngine;



[CreateAssetMenu(fileName = "FreezeEnenmy Effect", menuName = "Data / ItemEffect / Freeze Enenmy")]
public class FreezeEnemy_Effect : ItemEffect
{
    [SerializeField] private float duration;


    public override void ExecuteEffect(Transform _transform)
    {

        PlayerStats stats = PlayerManager.instance.player.GetComponent<PlayerStats>();
        if(stats.currentHealth > .1f * stats.GetMaxHealthValue())
            return;

        if (!Inventory.instance.CanUseArmor())
            return;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(_transform.position, 2);

        foreach (var hit in colliders)
        {
            hit.GetComponent<Enemy>()?.FreezeTimeFor(duration);

        }
    }
}
