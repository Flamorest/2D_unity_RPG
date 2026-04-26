using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;
    private ItemDrop myDropSystem;
    public Stats soulsDropAmount;

    [Header("Level Details")]
    [SerializeField] private int level;

    [Range(0f, 1f)]
    [SerializeField] private float percentageModifier = .4f;

    protected override void Start()
    {
        soulsDropAmount.SetDefaultValue(100);  //在base.Start();之前就先更新
        ApplyLevelModifiers();    //在base.Start();之前就先更新“等级变化造成的伤害血量变化”
        base.Start();

        enemy = GetComponent<Enemy>();
        myDropSystem = GetComponent<ItemDrop>();

    }

    private void ApplyLevelModifiers()
    {
        //下面四个尽量不要改，毕竟是敌人的属性
        Modify(strength);
        Modify(agility);
        Modify(vitality);
        Modify(intelligence);

        Modify(damage);
        Modify(critChance);
        Modify(critPower);

        Modify(armor);
        Modify(magicResistance);
        Modify(evasion);
        Modify(maxHealth);    

        Modify(iceDamage);
        Modify(fireDamage);
        Modify(lightningGamage);

        Modify(soulsDropAmount);

    }

    private void Modify(Stats _stats)
    {
        for (int i = 1; i < level; i++)
        {
            float modifier = _stats.GetValue() * percentageModifier;
            _stats.AddModifier(Mathf.RoundToInt(modifier));
        }
    }

    public override void TakeDamage(int _damege)
    {
        base.TakeDamage(_damege);


    }

    protected override void Die()
    {
        base.Die();
        enemy.Die();

        PlayerManager.instance.currency += soulsDropAmount.GetValue();
        myDropSystem.GenerateDrop();

        Destroy(gameObject, 5f);
    }

}
