using System.Collections;
using UnityEngine;

public enum StatType
{
    strength,
    agility,
    intellience,
    vitality,
    damage,
    health,
    critchance,
    critpower,
    armor,
    evasion,
    magicregistance,
    icedamage,
    firedamage,
    lightningdamage
}


public class CharacterStats : MonoBehaviour
{
    private EntityFX fx;

    [Header("Major Stats")]
    public Stats strength;      //力量
    public Stats agility;       //敏捷
    public Stats intelligence;  //智力
    public Stats vitality;      //活力（血量

    [Header("Offensive stats")]
    public Stats damage;
    public Stats critChance;
    public Stats critPower;


    [Header("Defensive stats")]
    public Stats maxHealth;     //最大血量
    public Stats armor;         //防御力
    public Stats evasion;       //闪避
    public Stats magicResistance;

    [Header("Magic stats")]
    public Stats fireDamage;
    public Stats iceDamage;
    public Stats lightningGamage;

    public bool isIgnited;  //燃烧可以持续造成伤害
    public bool isChilled;  //减速，并减少20%的护甲
    public bool isShocked;  //减少20%的准确度

    [SerializeField] private float ailmentsDuration = 4;
    private float ignitedTimer;
    private float chilledTimer;
    private float shockedTimer;

    private float igniteDamageCoolDown = .3f;
    private float igniteDamageTimer;
    private int igniteDamage;
    private int shockDamage;
    [SerializeField] private GameObject shockStrikePrefab;

    public int currentHealth;

    public System.Action onHealthChanged;   //当currentHealth发生变化时，触发所有注册到这个委托上的回调函数，以此通知其他依赖生命值状态的组件进行相应更新。

    public bool isDead { get; private set; }
    public bool isInvincible { get; private set; }
    private bool isVulnerable;

    protected virtual void Start()
    {
        critPower.SetDefaultValue(150);         //用方法获得初始值

        currentHealth = GetMaxHealthValue();

        fx = GetComponent<EntityFX>();
    }

    protected virtual void Update()
    {
        chilledTimer -= Time.deltaTime;
        shockedTimer -= Time.deltaTime;
        ignitedTimer -= Time.deltaTime;
        igniteDamageTimer -= Time.deltaTime;

        if (ignitedTimer < 0)
            isIgnited = false;
        if (chilledTimer < 0)
            isChilled = false;
        if (shockedTimer < 0)
            isShocked = false;

        if (isIgnited)
            ApplyIgniteDamage();
    }




    public void MakeVulnarableFor(float _duration)
    {
        StartCoroutine(VulnerableCorotine(_duration));    
    }

    private IEnumerator VulnerableCorotine(float _duration)
    {
        isVulnerable = true;

        yield return new WaitForSeconds(_duration);

        isVulnerable = false;
    }

    public virtual void IncreaseStatsBy(int _modifiers, float _duration, Stats _statToModify)
    {
        StartCoroutine(StatModCoroutine(_modifiers, _duration, _statToModify));
    }

    private IEnumerator StatModCoroutine(int _modifiers, float _duration, Stats _statToModify)
    {
        _statToModify.AddModifier(_modifiers);

        yield return new WaitForSeconds(_duration);

        _statToModify.RemoveModifier(_modifiers);
    }

    //造成伤害的方法
    public virtual void DoDamage(CharacterStats _targetStats)   //将stats作为目标
    {
        bool criticalStrike = false;    //用来判断是否能暴击

        if (_targetStats.isInvincible)  //如果敌人正在无敌状态，就不要施加攻击效果
            return;

        if (TargetCanAvordAttack(_targetStats))     //进行闪避计算
            return;

        _targetStats.GetComponent<Entity>().SetupKnockbackDirection(transform); //当角色受到攻击时，会产生一个击退效果，击退方向从攻击者位置指向被攻击者位置

        int totalDamege = damage.GetValue() + strength.GetValue();

        if (CanCrit())  //如果可以暴击，就要加上暴击伤害
        {
            totalDamege = CalculateCriticalDamage(totalDamege);
            criticalStrike = true;
        }

        fx.CreateHitFx(_targetStats.transform,criticalStrike);  //攻击特效

        totalDamege = CheckTargetArmor(_targetStats, totalDamege);
        _targetStats.TakeDamage(totalDamege);  //上面进行所有计算，最后造成伤害

        DoMagicDamage(_targetStats);    //这行代码可以让普通攻击附带魔法效果
    }

    #region Magical damage and ailments
    public virtual void DoMagicDamage(CharacterStats _targetStats)
    {
        int _fireDamage = fireDamage.GetValue();
        int _iceDamage = iceDamage.GetValue();
        int _lightningDamage = lightningGamage.GetValue();

        int totalMagicDamage = _fireDamage + _iceDamage + _lightningDamage + intelligence.GetValue();
        totalMagicDamage = CheckTargetResistance(_targetStats, totalMagicDamage);

        _targetStats.TakeDamage(totalMagicDamage);

        if (Mathf.Max(_fireDamage, _iceDamage, _lightningDamage) <= 0)   //在三者都为0时（三类魔法伤害相同），退出循环
            return;

        AttemptyToApplyAilments(_targetStats, _fireDamage, _iceDamage, _lightningDamage);

    }

    private void AttemptyToApplyAilments(CharacterStats _targetStats, int _fireDamage, int _iceDamage, int _lightningDamage)
    {
        bool canApplyIgnite = _fireDamage > _iceDamage && _fireDamage > _lightningDamage;       //三个bool的条件判断，来确定受到什么类型的魔法伤害
        bool canApplyChill = _iceDamage > _fireDamage && _iceDamage > _lightningDamage;
        bool canApplyShock = _lightningDamage > _fireDamage && _lightningDamage > _iceDamage;

        while (!canApplyIgnite && !canApplyChill && !canApplyIgnite)    //如果有两个或以上的魔法伤害相同时
        {
            if (Random.value < .5f && _fireDamage > 0)
            {
                canApplyIgnite = true;
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }

            if (Random.value < .5f && _iceDamage > 0)
            {
                canApplyChill = true;
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }

            if (Random.value < .5f && _lightningDamage > 0)
            {
                canApplyShock = true;
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
        }

        if (canApplyIgnite)     //燃烧伤害
            _targetStats.SetupIgniteDamage(Mathf.RoundToInt(_fireDamage * .2f));

        if (canApplyShock)      //闪电伤害
            _targetStats.SetupShockStrikeDamage(Mathf.RoundToInt(_lightningDamage * .1f));

        _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
    }

    public void ApplyAilments(bool _ignite, bool _chill, bool _shock)
    {
        bool canApplyIgnite = !isIgnited && !isChilled && !isShocked;
        bool canApplyChill = !isIgnited && !isChilled && !isShocked;
        bool canApplyShock = !isIgnited && !isChilled;

        if (_ignite && canApplyIgnite)    //燃烧四秒
        {
            isIgnited = _ignite;
            ignitedTimer = ailmentsDuration;

            fx.IgniteFXFor(ailmentsDuration);
        }
        if (_chill & canApplyChill)
        {
            isChilled = _chill;
            chilledTimer = ailmentsDuration;
            float slowPercentage = .2f;

            GetComponent<Entity>().SlowEntityBy(slowPercentage, ailmentsDuration);     //冰冻的效果是减慢运动和动画的速度
            fx.ChillFXFor(ailmentsDuration);    //冰冻颜色产生，并且有一定的持续时间
        }
        if (_shock && canApplyShock)
        {
            if (!isShocked)
            {
                ApplyShock(_shock);
            }
            else     //找到最近的敌人目标，初始化闪电，并创建闪电
            {
                if (GetComponent<Player>() != null)     //如果玩家收到闪电伤害，并不会向敌人发射闪电
                    return;

                HitCloestEnemyWithShockStrike();
            }
        }

    }

    public void ApplyShock(bool _shock)
    {
        if (isShocked)
            return;

        isShocked = _shock;
        shockedTimer = ailmentsDuration;

        fx.ShockFXFor(ailmentsDuration);
    }
    private void ApplyIgniteDamage()
    {
        if (igniteDamageTimer < 0 && isIgnited)
        {
            DecreaseHealthBy(igniteDamage);

            if (currentHealth < 0 && !isDead)   //第二个条件用来判断是否已经死了，解决了燃烧时一直触发死亡动画的bug
                Die();

            igniteDamageTimer = igniteDamageCoolDown;
        }
    }
    private void HitCloestEnemyWithShockStrike()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 25);
        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (var hit in colliders)  //寻找最近的目标
        {
            if ((hit.GetComponent<Enemy>() != null) && Vector2.Distance(transform.position, hit.transform.position) > 1)    //第二个条件让寻找的敌人不是自己    
            {
                float distanceToEnemy = Vector2.Distance(transform.position, hit.transform.position);
                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }
            }

            if (closestEnemy == null)
                closestEnemy = transform;
        }

        if (closestEnemy != null)
        {
            GameObject newShockStrike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);

            newShockStrike.GetComponent<ShockStrike_Controller>().Setup(shockDamage, closestEnemy.GetComponent<CharacterStats>());
        }
    }
    public void SetupIgniteDamage(int _damage) => igniteDamage = _damage;
    public void SetupShockStrikeDamage(int _damage) => shockDamage = _damage;
    #endregion

    //角色受伤的方法
    public virtual void TakeDamage(int _damege)
    {
        if (isInvincible)   //无敌时，不会受伤
            return;

        DecreaseHealthBy(_damege);

        GetComponent<Entity>().DamageImpact();

        fx.StartCoroutine("FlashFX");

        if (currentHealth < 0 && !isDead)
            Die();
    }

    //需要调用onHealthChanged方法、又不想要一些效果（击退等）时用
    protected virtual void DecreaseHealthBy(int _damage)    
    {
        if (isVulnerable)       //敌人便脆弱时，伤害变高
            _damage = Mathf.RoundToInt(_damage * 1.1f);

        currentHealth -= _damage;

        if (_damage > 0)
            fx.CreatPopUpText(_damage.ToString());

        if (onHealthChanged != null)
            onHealthChanged();
    }


    public virtual void IncreaseHealthBy(int _amount)
    {
        currentHealth += _amount;
        if (currentHealth > GetMaxHealthValue())
            currentHealth = GetMaxHealthValue();

        if (onHealthChanged != null)
            onHealthChanged();
    }

    //让角色无敌的方法
    public void MakeInvincible(bool _isInvincible)
    {
        isInvincible = _isInvincible;
    }



    protected virtual void Die()
    {
        isDead = true;
    }

    //这里不想把Die函数公开，于是创建了另外一个函数来调用Die
    public void KillEntity()
    {
        if (!isDead)
            Die();
    }

    #region Stats calculation
    //计算护甲的减伤
    protected int CheckTargetArmor(CharacterStats _targetStats, int totalDamege)
    {
        if (_targetStats.isChilled)     // 如果敌人被冰冻，敌人的护甲变为原来的80%
            totalDamege -= Mathf.RoundToInt(_targetStats.armor.GetValue() * .8f);
        else                            // 如果没有被冰冻，就是减去正常的护甲值
            totalDamege -= _targetStats.armor.GetValue();

        totalDamege = Mathf.Clamp(totalDamege, 0, int.MaxValue);    //限制总伤害的值在0-正无穷之间，防止总伤害的值变为负值
        return totalDamege;
    } //计算护甲的伤害减免          
    private int CheckTargetResistance(CharacterStats _targetStats, int totalMagicDamage)
    {

        totalMagicDamage -= _targetStats.magicResistance.GetValue() + (_targetStats.intelligence.GetValue() * 3);   //减去魔抗和智力点数给予的魔抗
        totalMagicDamage = Mathf.Clamp(totalMagicDamage, 0, int.MaxValue);      //避免伤害变成负值
        return totalMagicDamage;
    }//计算魔抗的伤害减免

    public virtual void OnEvasion()
    { 
    
    }

    //计算是否可以闪避
    protected bool TargetCanAvordAttack(CharacterStats _targetStats)    
    {
        int totalEvasion = _targetStats.agility.GetValue() + _targetStats.evasion.GetValue();

        if (isShocked)   //如果角色被闪电，那么敌人增加20%的闪避率
            totalEvasion += 20;

        if (Random.Range(1, 100) < totalEvasion)
        {
            _targetStats.OnEvasion();
            return true;
        }
        return false;
    }

    //计算是否可以暴击
    protected bool CanCrit()
    {
        int totalCriticalChance = critChance.GetValue() + agility.GetValue();

        if (Random.Range(0, 100) <= totalCriticalChance)
        { return true; }
        return false;
    }   //暴击率计算

    //计算暴击伤害
    protected int CalculateCriticalDamage(int _damage)
    {
        float totalCriticalPower = (critPower.GetValue() + strength.GetValue()) * .01f;
        float critDamage = totalCriticalPower + _damage;

        return Mathf.RoundToInt(critDamage);  //float四舍五入获得int
    }  

    //计算角色当前生命值
    public int GetMaxHealthValue()
    {
        return vitality.GetValue() * 5 + maxHealth.GetValue();
    }
    #endregion




    public Stats StatOfType(StatType buffType)
    {
        if (buffType == StatType.strength) return strength;
        else if (buffType == StatType.agility) return agility;
        else if (buffType == StatType.intellience) return intelligence;
        else if (buffType == StatType.vitality) return vitality;
        else if (buffType == StatType.damage) return damage;
        else if (buffType == StatType.health) return maxHealth;
        else if (buffType == StatType.armor) return armor;
        else if (buffType == StatType.evasion) return evasion;
        else if (buffType == StatType.critchance) return critChance;
        else if (buffType == StatType.critpower) return critPower;
        else if (buffType == StatType.magicregistance) return magicResistance;
        else if (buffType == StatType.icedamage) return iceDamage;
        else if (buffType == StatType.firedamage) return fireDamage;
        else if (buffType == StatType.lightningdamage) return lightningGamage;
        return null;
    }
}


