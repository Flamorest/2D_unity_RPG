using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_CraftList : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Transform craftSlotParent;
    [SerializeField] private GameObject craftSlotPrefab;

    [SerializeField] private List<ItemData_equipment> craftEquipment;

    void Start()
    {
        //获取 “当前脚本所在对象的父对象” 的 “第一个子对象” 的 Transform 组件。
        transform.parent.GetChild(0).GetComponent<UI_CraftList>().SetupCraftList();     //首先父对象的第一个子对象上的 UI_CraftList 组件，并调用其 SetupCraftList() 方法

        SetupDefaultWindow();
    }


    public void SetupCraftList()
    {
        for (int i = 0; i < craftSlotParent.childCount; i++)  //清除现有槽位
        {
            Destroy(craftSlotParent.GetChild(i).gameObject);
        }
       

        for (int i = 0; i < craftEquipment.Count; i++)  //为 craftEquipment 列表中的每个装备创建新的槽位：
        {
            GameObject newSlot = Instantiate(craftSlotPrefab, craftSlotParent);
            newSlot.GetComponent<UI_CraftSlot>().SetupCraftSlot(craftEquipment[i]);
        }
    
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetupCraftList();
    }

    public void SetupDefaultWindow()
    {
        if (craftEquipment[0] != null)
        {
            GetComponentInParent<UI>().craftWindow.SetupCraftWindow(craftEquipment[0]);
        }
    }


}
