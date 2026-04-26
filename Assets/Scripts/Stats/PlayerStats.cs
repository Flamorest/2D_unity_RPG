using UnityEngine;

public class PlayerStats : CharacterStats
{
    private Player player;

    protected override void Start()
    {
        base.Start();

        player = GetComponent<Player>();
    }

    public override void TakeDamage(int _damege)
    {
        base.TakeDamage(_damege);

    }

    protected override void Die()
    {
        base.Die();
        player.Die();

        GameManager.instance.lostCurrencyAmount = PlayerManager.instance.currency;
        PlayerManager.instance.currency = 0;

        GetComponent<PlayerItemDrop>()?.GenerateDrop();
    }

    //角色是如何减少生命值的
    protected override void DecreaseHealthBy(int _damage)   
    {
        base.DecreaseHealthBy(_damage);

        if (_damage > GetMaxHealthValue() * .3f)    //如果角色受到很高的伤害
        {
            player.SetupKnockbackPower(new Vector2(5,7));   //角色会被击退
            player.fx.ScreenShake(player.fx.shakeHighDamage);   //触发屏幕抖动特效

            AudioManager.instance.PlaySFX(Random.Range(34, 35), null);  //播放特殊的音效
        }

        ItemData_equipment currentArmor = Inventory.instance.GetEquipment(EquipmentType.Armor);
        if (currentArmor != null)
            currentArmor.Effect(player.transform);

    }

    public override void OnEvasion()
    {
        player.skill.dodge.CreateMirageOnDodge();

    }

    public void CloneDoDamage(CharacterStats _targetStats, float _multiplier)       //第二个变量可以变化克隆攻击的攻击倍率
    {
        if (TargetCanAvordAttack(_targetStats))     //进行闪避计算
            return;

        int totalDamege = damage.GetValue() + strength.GetValue();

        if (_multiplier > 0)
        {
            totalDamege = Mathf.RoundToInt(_multiplier * totalDamege);
        }

        if (CanCrit())  //如果可以暴击，就要加上暴击伤害
        {
            totalDamege = CalculateCriticalDamage(totalDamege);
        }

        totalDamege = CheckTargetArmor(_targetStats, totalDamege);
        _targetStats.TakeDamage(totalDamege);  //上面进行所有计算，最后造成伤害

        DoMagicDamage(_targetStats);    //这行代码可以让普通攻击附带魔法效果
    }


}
