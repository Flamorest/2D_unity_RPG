using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShockStrike_Controller : MonoBehaviour
{
    [SerializeField] CharacterStats targetStats;
    [SerializeField] float speed;
    private int damage;

    private Animator anim;
    private bool triggered;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void Setup(int _damage, CharacterStats _targetStats)
    {
        damage = _damage;
        targetStats = _targetStats;
    }

    
    void Update()
    {
        if(!targetStats)        //没有目标就不执行
            return;

        if (triggered)
            return;

        transform.position = Vector2.MoveTowards(transform.position, targetStats.transform.position, speed * Time.deltaTime);
        transform.right = transform.position - targetStats.transform.position;

        if (Vector2.Distance(transform.position, targetStats.transform.position) < .1f)
        {
            anim.transform.localPosition = new Vector3(0, .5f);  //闪电往上移动一点
            anim.transform.localRotation= Quaternion.identity;   //闪电变为竖直的
            transform.localRotation = Quaternion.identity;
            transform.localScale = new Vector3(3,3);

            Invoke("DamageAndSelfDestroy", .2f);   //间隔0.2s后造成伤害，并删掉自己
            triggered = true;
            anim.SetTrigger("Hit");
        }

    }

    private void DamageAndSelfDestroy()
    {
        targetStats.ApplyShock(true);   //造成伤害的同时，对连锁闪电击中的敌人也施加闪电效果
        targetStats.TakeDamage(damage);
        Destroy(gameObject, .4f);  //延迟0.4s后摧毁
    }
}
