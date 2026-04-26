using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    public float cooldown;
    public float cooldownTimer;

    protected Player player;

    protected virtual void Start()
    { 
        player = PlayerManager.instance.player;   
        CheckUnlock();
    }

    protected virtual void CheckUnlock()
    {

    }

    protected virtual void Update()
    { 
        cooldownTimer -= Time.deltaTime;
    }

    public virtual bool CanUseSkill()
    {
        if (cooldownTimer < 0)
        {
            UseSkill();
            cooldownTimer = cooldown;   //使用技能
            return true;
        }
        player.fx.CreatPopUpText("CoolDown");   //技能冷却时，会有cool down特效
        return false;       //技能正在冷却
    }

    public virtual void UseSkill()
    {

    }

    //这个方法会返回找到的最近的敌人的坐标
    protected virtual Transform FindClosestEnemy(Transform _checkTransform)      
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(_checkTransform.position, 25);

        float closestDistance = 1000000;

        Transform closestEnemy = null;

        foreach (var hit in colliders)
        {
            if ((hit.GetComponent<Enemy>() != null))
            {
                float distanceToEnemy = Vector2.Distance(_checkTransform.position, hit.transform.position);
                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }
            }
        }
        return closestEnemy;
    }

}
