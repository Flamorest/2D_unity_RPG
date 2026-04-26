using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemDrop : ItemDrop
{
    [Header("Player's drop")]
    [SerializeField] private float chanceToLooseItems;
    [SerializeField] private float chanceToLooseMaterials;

    public override void GenerateDrop()
    {
        Inventory inventory = Inventory.instance;   //获得单例模式对象

        List<InventoryItem> currentStash = inventory.GetStashList();    //获得材料的列表
        List<InventoryItem> currentEquipment = inventory.GetEquipmentList();    //获得装备的列表

        List<InventoryItem> itemToEquip = new List<InventoryItem>();      //一个中间传递的列表
        List<InventoryItem> materialsToLose = new List<InventoryItem>();

        foreach (InventoryItem item in currentEquipment)
        {
            if (Random.Range(0, 100) <= chanceToLooseItems)
            {
                DropItem(item.data);
                itemToEquip.Add(item);
            }
        }
        for (int i = 0; i < itemToEquip.Count; i++)
        {
            inventory.UnequipItem(itemToEquip[i].data as ItemData_equipment);
        }

        foreach (InventoryItem item in materialsToLose)
        {
            if (Random.Range(0, 100) <= chanceToLooseMaterials)
            {
                DropItem(item.data);
                materialsToLose.Add(item);
            }
        }
        for (int i = 0; i < materialsToLose.Count; i++)
        {
            inventory.RemoveItem(materialsToLose[i].data);
        }




    }




}
