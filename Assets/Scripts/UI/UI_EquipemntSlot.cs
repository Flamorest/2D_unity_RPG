using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_EquipemntSlot : UI_ItemSlot
{
    public EquipmentType slotType;

    private void OnValidate()
    {
        gameObject.name = "Equipment Slot - " + slotType.ToString();
    }

    public override void OnPointerDown(PointerEventData eventData)      
    {
        if (item == null || item.data == null)
            return;

        Inventory.instance.UnequipItem(item.data as ItemData_equipment);    //里氏转换调用UnequipItem方法来点一下卸下装备
        Inventory.instance.AddItem(item.data as ItemData_equipment);

        ui.itemToolTip.HideToolTip();   //装备物品后，隐藏描述栏
        
        CleanUpSlot();


    }


}
