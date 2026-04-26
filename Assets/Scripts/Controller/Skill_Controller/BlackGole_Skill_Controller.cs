using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class BlackGole_Skill_Controller : MonoBehaviour
{
    [SerializeField] private GameObject hotkeyPrefab;
    [SerializeField] private List<KeyCode> keycodeList;

    private float shrinkSpeed;
    private float maxSize;
    private float growSpeed;
    private bool canGrow = true;
    private bool canShrink;
    private float blackholeTimer;
    private bool playerCanDisapear = true;

    private bool canCreateHotkey = true;
    private bool cloneAttackReleased;
    private int amountOfAttacks;
    private float cloneAttackCoolDown;
    private float cloneAttackTimer;

    private List<Transform> target = new List<Transform>();
    private List<GameObject> createdHotkey = new List<GameObject>();

    public bool playerCanExitState { get; private set; }

    public void SetupBlackHole(float _shrinkSpeed, float _maxSize, float _growSpeed, int _amountOfAttacks, float _cloneAttackCoolDown, float _blackholeDuration)
    {
        blackholeTimer = _blackholeDuration;
        shrinkSpeed = _shrinkSpeed;
        maxSize = _maxSize;
        growSpeed = _growSpeed;
        amountOfAttacks = _amountOfAttacks;
        cloneAttackCoolDown = _cloneAttackCoolDown;

        if (SkillManager.instance.clone.crystalInsteadOfClone)      //在黑洞技能的时候，角色会消失并释放水晶攻击（一种技能树），但是角色消失观感不好
            playerCanDisapear = false;
    }

    private void Update()
    {
        cloneAttackTimer -= Time.deltaTime;
        blackholeTimer -= Time.deltaTime;

        if (blackholeTimer < 0)     //如果过了黑洞窗口时间，就会自动开始使用技能
        {
            blackholeTimer = 100000;

            if (target.Count > 0)
                RelecseCloneAttack();
            else FinishBlackholeAbility();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            RelecseCloneAttack();
        }

        CloneAttackLogic();

        if (canGrow && !canShrink)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime);
        }

        if (canShrink)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(1, -1), shrinkSpeed * Time.deltaTime);

            if (transform.localScale.x < 0)
                Destroy(gameObject);
        }



    }

    private void RelecseCloneAttack()
    {
        if (target.Count <= 0)      //解决了攻击数量为0时依然可以攻击的bug
            return;

        DestroyHotkeys();   //创建的热键要删掉
       
        cloneAttackReleased = true;
        canCreateHotkey = false;

        if (playerCanDisapear)
        {
            playerCanDisapear = false;      //没按下R键退出，角色会变透明的bug
            PlayerManager.instance.player.fx.MakeTransparent(true);  //释放技能时角色变透明
        }
    }

    private void CloneAttackLogic()
    {
        if (cloneAttackTimer < 0 && cloneAttackReleased && amountOfAttacks>0)       //第三个条件解决了攻击数量为1时的bugs
        {
            cloneAttackTimer = cloneAttackCoolDown;

            int randomIndex = UnityEngine.Random.Range(0, target.Count);

            float xOffset = UnityEngine.Random.Range(0, 100) > 50 ? 2 : -2;

            if (SkillManager.instance.clone.crystalInsteadOfClone)
            {
                SkillManager.instance.crystal.CreateCrystal();
                SkillManager.instance.crystal.CurrentCrystalChooseRandomTarget();
            }
            else 
            {
                SkillManager.instance.clone.createClone(target[randomIndex], new Vector3(xOffset, 0));
            }

            amountOfAttacks--;

            if (amountOfAttacks <= 0)
            {
                Invoke("FinishBlackholeAbility", 1f);      //结束技能后会有1s的延迟
            }
        }
    }

    private void FinishBlackholeAbility()
    {
        DestroyHotkeys();   //如果点了热键，但是没有点R键（也就是自动攻击了），这个时候热键不会删掉，这行代码把热键删掉了

        playerCanExitState = true;
        //PlayerManeger.instance.player.ExitBlackholeAbility();
        canShrink = true;
        cloneAttackReleased = false;
    }

    private void DestroyHotkeys()
    {
        if (createdHotkey.Count <= 0)
            return;

        for (int i = 0; i < createdHotkey.Count; i++)
        { 
             Destroy(createdHotkey[i]);
        }
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            collision.GetComponent<Enemy>().FreezeTime(true);
            CreateHotkey(collision);

        }
    }

    private void OnTriggerExit2D(Collider2D collision)  //收回黑洞后结束冻结敌人
    {
        if(collision.GetComponent<Enemy>()!=null)
            collision.GetComponent<Enemy>().FreezeTime(false);  
    }

    private void CreateHotkey(Collider2D collision)
    {
        if (keycodeList.Count <= 0)
            return;

        if (!canCreateHotkey)
            return;

        GameObject newHotkey = Instantiate(hotkeyPrefab, collision.transform.position + new Vector3(0, 2), Quaternion.identity);
        createdHotkey.Add(newHotkey);   //将创建的热键加入列表

        KeyCode choosenKey = keycodeList[UnityEngine.Random.Range(0, keycodeList.Count)];
        keycodeList.Remove(choosenKey);

        Blackhole_HotKey_Controller newHotkeyScript = newHotkey.GetComponent<Blackhole_HotKey_Controller>();
        newHotkeyScript.SetupHotkey(choosenKey, collision.transform, this);
    }

    public void AddEnemyToList(Transform _enemyTransform) => target.Add(_enemyTransform);

}
