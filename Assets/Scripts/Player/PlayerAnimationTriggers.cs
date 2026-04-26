using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();    //设置了只读属性，并赋值

    private void AnimationTrigger()
    {
        player.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                EnemyStats target = hit.GetComponent<EnemyStats>();
                
                if (target != null)     //当没有掉落的时候，变成了掉落列表变为-1
                    player.stats.DoDamage(target);

                ItemData_equipment weaponData = Inventory.instance.GetEquipment(EquipmentType.Weapon);
                if (weaponData != null)    //获得装备类型，调用对应类型的装备效果
                    weaponData.Effect(target.transform);

            }
        }

    }

    private void WeaponEffect()
    {
        
    }

    private void ThrowSword()
    {
        SkillManager.instance.sword.CreateSword();
    }


}
