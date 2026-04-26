using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DB_Spell_Controller : MonoBehaviour
{
    [SerializeField] private Transform check;
    [SerializeField] private Vector2 boxSize;
    [SerializeField] private LayerMask whatIsPlayer;

    private CharacterStats myStats;

    public void SetupSpell(CharacterStats _stats) => myStats = _stats;

    private void AnimationTrigger()    //这个事件可以找到范围内所有敌人，并对敌人造成伤害
    {
        Collider2D[] colliders = Physics2D.OverlapBoxAll(check.position, boxSize, whatIsPlayer);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Player>() != null) //只有player会收到伤害
            {
                hit.GetComponent<Entity>().SetupKnockbackDirection(transform);
                myStats.DoDamage(hit.GetComponent<CharacterStats>());

            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(check.position, boxSize);
    }

    private void SelfDestory() => Destroy(gameObject);

}
