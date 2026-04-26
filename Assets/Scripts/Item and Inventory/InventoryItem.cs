using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventoryItem      //给每一个捡到的物品都创建一个独立的库存来统计堆叠数（类似MC每个物品可以有64个）
{
    public ItemData data;

    public int stackSize;

    public InventoryItem(ItemData _newItemData)
    { 
        data = _newItemData;
        AddStack();         //默认值是1
    }

    public void AddStack() => stackSize++;
    public void RemoveStack() => stackSize--;


}
