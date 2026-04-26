using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DashSkill : Skill
{
    [Header("dash")]
    [SerializeField] private UI_SkillTreeSlot dashUnlockedButton;
    public bool dashUnlocked { get; private set; }

    [Header("clone on dash")]
    [SerializeField] private UI_SkillTreeSlot cloneOnDashUnlockedButton;
    public bool cloneOnDashUnlocked { get; private set; }

    [Header("clone on arrival")]
    [SerializeField] private UI_SkillTreeSlot cloneOnArrivalUnlockedButton;
    public bool cloneOnArrivalUnlocked { get; private set; }

    public override void UseSkill()
    {
        base.UseSkill();
    }

    protected override void Start()
    {
        base.Start();
        dashUnlockedButton.GetComponent<Button>().onClick.AddListener(UnlockDash);
        cloneOnDashUnlockedButton.GetComponent<Button>().onClick.AddListener(UnlockCloneOnDash);
        cloneOnArrivalUnlockedButton.GetComponent<Button>().onClick.AddListener(UnlockCloneOnArrival);
    }

    protected override void CheckUnlock()
    {
        UnlockCloneOnArrival();
        UnlockCloneOnDash();
        UnlockDash();
    }


    private void UnlockDash()       //下面三个方法对dash进行控制，但是需要一个限制对这三个bool进行限制 => 在使用dash的地方
    {
        if (dashUnlockedButton.unlocked)
            dashUnlocked = true;
    }
    private void UnlockCloneOnDash()
    {
        if (cloneOnDashUnlockedButton.unlocked)
            cloneOnDashUnlocked = true;
    }

    private void UnlockCloneOnArrival()
    {
        if (cloneOnArrivalUnlockedButton.unlocked)
            cloneOnArrivalUnlocked = true;
    }

    public void CloneOnDash()    //冲刺开始的时候创建克隆
    {
        if (cloneOnDashUnlocked)
            SkillManager.instance.clone.createClone(player.transform, Vector3.zero);
        
    }

    public void CloneOnArrival()     //冲刺结束的的时候创建克隆
    {
        if (cloneOnArrivalUnlocked)
            SkillManager.instance.clone.createClone(player.transform, Vector3.zero);
    }


}
