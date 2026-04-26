using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dodge_Skill :Skill
{
    [Header("Dodge")]
    [SerializeField] private UI_SkillTreeSlot unlockDodgeButton;
    [SerializeField] private int evasionAmount;
    public bool dodgeUnlocked;

    [Header("Dodge with mirage")]
    [SerializeField] private UI_SkillTreeSlot unlockDodgeWithMirage;
    public bool dodgeWithMirageUnlocked;

    protected override void Start()
    {
        base.Start();

        unlockDodgeButton.GetComponent<Button>().onClick.AddListener(UnlockDodge);
        unlockDodgeWithMirage.GetComponent<Button>().onClick.AddListener(UnlockDodgeWithMirage);
    }

    protected override void CheckUnlock()
    {
        UnlockDodge();
        UnlockDodgeWithMirage();
    }



    private void UnlockDodge()
    {
        if (unlockDodgeButton.unlocked && !dodgeUnlocked)   //第二个条件让这个技能只会触发一次
        {
            player.stats.evasion.AddModifier(evasionAmount);        //解锁闪避技能，还会给闪避数值加10
            Inventory.instance.UpdateStatsUI();
            dodgeUnlocked = true;
        
        }
    }

    private void UnlockDodgeWithMirage()
    {
        if (unlockDodgeWithMirage.unlocked)
            dodgeWithMirageUnlocked = true;
    }

    //闪避的时候创建一个克隆体
    public void CreateMirageOnDodge()   
    {
        if (dodgeWithMirageUnlocked)
            SkillManager.instance.clone.createClone(player.transform, new Vector3(2 * player.facingDir,0));
    }

}
