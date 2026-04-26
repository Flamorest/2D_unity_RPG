using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosive_Controller : MonoBehaviour
{
    private Animator anim;

    private CharacterStats myStats;
    private float growSpeed = 12;
    private float maxSize = 6;
    private float explosionRadius;

    private bool canGrow=true;


    private void Update()
    {
        if (canGrow)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime);
        }
        if (maxSize - transform.localScale.x < .5f)
        { 
            canGrow = false;
            anim.SetTrigger("Explode");
        }



    }

    public void SetupExplosion(CharacterStats _myStats, float _maxSiza, float _growSpeed, float _radius)
    {
        anim = GetComponent<Animator>();

        myStats = _myStats;
        maxSize = _maxSiza;
        growSpeed = _growSpeed;
        explosionRadius = _radius;
    }



    private void AnimationExplodeEvent()    //这个事件可以找到范围内所有敌人，并对敌人造成伤害
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<CharacterStats>() != null)
            {
                hit.GetComponent<Entity>().SetupKnockbackDirection(transform);
                myStats.DoDamage(hit.GetComponent<CharacterStats>());

            }
        }
    }

    private void SelfDestory() => Destroy(gameObject);



}
