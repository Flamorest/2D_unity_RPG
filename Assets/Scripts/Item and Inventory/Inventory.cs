using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Inventory : MonoBehaviour, ISaveManager
{
    public static Inventory instance;   //单例模式

    public List<ItemData> startingItems;
    public List<InventoryItem> equipment;
    public Dictionary<ItemData_equipment, InventoryItem> equipmentDictionary;

    public List<InventoryItem> inventory;
    public Dictionary<ItemData, InventoryItem> inventoryDictionary;

    public List<InventoryItem> stash;
    public Dictionary<ItemData, InventoryItem> stashDictionary;

    [Header("Inventory UI")]

    [SerializeField] private Transform inventorySlotParent;
    [SerializeField] private Transform stashSlotParent;
    [SerializeField] private Transform equipmentSlotParent;
    [SerializeField] private Transform statSlotParent;

    private UI_ItemSlot[] inventoryItemSlot;
    private UI_ItemSlot[] stashItemSlot;
    private UI_EquipemntSlot[] equipmentSlot;
    private UI_StatSlot[] statSlot;

    [Header("Item Cooldown")]
    private float lastTimeUseFlask;
    private float lastTimeUseArmorAbility;

    [Header("Data base")]
    public List<ItemData> itemDataBase;
    public List<InventoryItem> loadedItems;
    public List<ItemData_equipment> loadedEquipment;


    public float flaskCoolDown { get; private set; }
    private float armorCoolDown;




    private void Awake()
    {
        if (instance == null)     //避免创建多个背包管理器，确保全局数据一致
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        inventory = new List<InventoryItem>();
        inventoryDictionary = new Dictionary<ItemData, InventoryItem>();

        stash = new List<InventoryItem>();
        stashDictionary = new Dictionary<ItemData, InventoryItem>();

        equipment = new List<InventoryItem>();
        equipmentDictionary = new Dictionary<ItemData_equipment, InventoryItem>();

        inventoryItemSlot = inventorySlotParent.GetComponentsInChildren<UI_ItemSlot>();      //获得UI_ItemSlot中的所有子组件
        stashItemSlot = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        equipmentSlot = equipmentSlotParent.GetComponentsInChildren<UI_EquipemntSlot>();
        statSlot = statSlotParent.GetComponentsInChildren<UI_StatSlot>();


    }

    private void AddStartingItem()
    {
        // 1. 加载装备：将loadedEquipment中的装备实际装备到角色身上
        foreach (ItemData_equipment item in loadedEquipment)
        {
            EquipItem(item);    // 调用装备方法，将装备添加到装备栏
        }


        // 2. 加载物品：如果有加载的物品，将其添加到背包
        if (loadedItems.Count > 0)
        {
            foreach (InventoryItem item in loadedItems)
            {
                for (int i = 0; i < item.stackSize; i++)
                {
                    AddItem(item.data);
                }
            }
            return;
        }


        for (int i = 0; i < startingItems.Count; i++)
        {
            if (startingItems[i] != null)
                AddItem(startingItems[i]);
        }
    }

    public void EquipItem(ItemData _item)
    {
        ItemData_equipment newEquipment = _item as ItemData_equipment;   //里氏转换

        InventoryItem newItem = new InventoryItem(newEquipment);
        ItemData_equipment oldEquipment = null;

        // 通过遍历装备字典，查找是否已有相同类型的物品，如果有则卸下旧物品并将其返回物品栏。
        foreach (KeyValuePair<ItemData_equipment, InventoryItem> item in equipmentDictionary)   //同一种类的装备只能有一个
        {
            if (item.Key.equipmentType == newEquipment.equipmentType)
            {
                oldEquipment = item.Key;
            }
        }

        // 如果找到了已有的装备（同类装备），需要先卸下旧装备，再将新装备添加到物品栏
        if (oldEquipment != null)
        {
            UnequipItem(oldEquipment);  // 卸下旧装备
            AddItem(oldEquipment);   //将新装备添加到物品栏

        }

        // 将新装备添加到装备槽
        equipment.Add(newItem);
        equipmentDictionary.Add(newEquipment, newItem);

        newEquipment.AddMOdifiers();

        // 从物品栏中移除当前装备物品
        RemoveItem(_item);
        // 更新UI界面，显示装备后的物品
        UpdateSlotUI();
    }

    public void UnequipItem(ItemData_equipment itemToRemove)
    {
        if (equipmentDictionary.TryGetValue(itemToRemove, out InventoryItem value))
        {
            //AddItem(itemToRemove);    将卸下的装备放回插槽，但是不能替换，也不灵活，因此这行代码写在UI_EquipemntSlot里了
            equipment.Remove(value);
            equipmentDictionary.Remove(itemToRemove);

            itemToRemove.RemoveMOdifiers();
        }
    }

    private void UpdateSlotUI()     //更新 UI 显示，清空所有插槽并重新根据当前物品列表填充插槽
    {
        for (int i = 0; i < equipmentSlot.Length; i++)      //保证每个槽位只有一个，并且可以替换
        {
            foreach (KeyValuePair<ItemData_equipment, InventoryItem> item in equipmentDictionary)   //同一种类的装备只能有一个
            {
                if (item.Key.equipmentType == equipmentSlot[i].slotType)
                {
                    equipmentSlot[i].UpdateSlot(item.Value);
                }
            }
        }

        for (int i = 0; i < inventoryItemSlot.Length; i++)
        {
            inventoryItemSlot[i].CleanUpSlot();
        }
        for (int i = 0; i < stashItemSlot.Length; i++)
        {
            stashItemSlot[i].CleanUpSlot();
        }



        for (int i = 0; i < inventory.Count; i++)
        {
            inventoryItemSlot[i].UpdateSlot(inventory[i]);
        }
        for (int i = 0; i < stash.Count; i++)
        {
            stashItemSlot[i].UpdateSlot(stash[i]);
        }

        UpdateStatsUI();

    }

    public void UpdateStatsUI()     //要在技能等其他地方改变角色的数值
    {
        for (int i = 0; i < statSlot.Length; i++)
        {
            statSlot[i].UpdateStatValueUI();
        }
    }

    public void AddItem(ItemData _item)     //支持堆叠物品（如金币叠加），并保证新物品能被存储。
    {
        if (_item.itemType == ItemType.Equipment && CanAddItem())
            AddToInventory(_item);
        else if (_item.itemType == ItemType.Material)
            AddToStash(_item);


        UpdateSlotUI();
    }

    private void AddToStash(ItemData _item)
    {
        if (stashDictionary.TryGetValue(_item, out InventoryItem value))
            value.AddStack();
        else
        {
            InventoryItem newItem = new InventoryItem(_item);
            stash.Add(newItem);
            stashDictionary.Add(_item, newItem);
        }
    }

    private void AddToInventory(ItemData _item)
    {
        if (inventoryDictionary.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);
            inventory.Add(newItem);
            inventoryDictionary.Add(_item, newItem);
        }
    }

    public void RemoveItem(ItemData _item)
    {
        if (inventoryDictionary.TryGetValue(_item, out InventoryItem value))
        {
            if (value.stackSize <= 1)
            {
                inventoryDictionary.Remove(_item);
                inventory.Remove(value);
            }
            else
                value.RemoveStack();
        }

        if (stashDictionary.TryGetValue(_item, out InventoryItem stashValue))
        {
            if (stashValue.stackSize <= 1)
            {
                stashDictionary.Remove(_item);
                stash.Remove(stashValue);
            }
            else
                stashValue.RemoveStack();
        }

        UpdateSlotUI();
    }

    public bool CanAddItem()
    {
        if (inventory.Count >= inventoryItemSlot.Length)
        {
            return false;

        }
        return true;
    }

    public bool CanCraft(ItemData_equipment _itemToCraft, List<InventoryItem> _requiredMaterials)
    {
        List<InventoryItem> materialsToReomve = new List<InventoryItem>();

        for (int i = 0; i < _requiredMaterials.Count; i++)
        {
            if (stashDictionary.TryGetValue(_requiredMaterials[i].data, out InventoryItem stashValue))
            {
                //使用后，移入“使用过的材料”
                if (stashValue.stackSize < _requiredMaterials[i].stackSize)
                {
                    Debug.Log("not enough materials");
                    return false;
                }
                else
                {
                    materialsToReomve.Add(stashValue);
                }

            }
            else
            {
                //材料数量不足
                Debug.Log("not enough materials");
                return false;
            }
        }

        for (int i = 0; i < materialsToReomve.Count; i++)   //从列表移除
        {
            RemoveItem(materialsToReomve[i].data);
        }

        AddItem(_itemToCraft);      //加入craft
        Debug.Log("here is your item " + _itemToCraft.name);

        return true;

    }

    public List<InventoryItem> GetEquipmentList() => equipment;

    public List<InventoryItem> GetStashList() => stash;

    public ItemData_equipment GetEquipment(EquipmentType _type)
    {
        ItemData_equipment equipedItem = null;

        // 通过遍历装备字典，查找是否已有相同类型的物品
        foreach (KeyValuePair<ItemData_equipment, InventoryItem> item in equipmentDictionary)   //同一种类的装备只能有一个
        {
            if (item.Key.equipmentType == _type)
                equipedItem = item.Key;
        }
        return equipedItem;
    }

    public void UseFlask()
    {
        ItemData_equipment currentFlask = GetEquipment(EquipmentType.Flask);
        if (currentFlask == null)
        {
            return;
        }

        bool canUseFlask = Time.time > lastTimeUseFlask + flaskCoolDown;    //flaskCoolDown变量的初值是0，第一次使用之前的冷却是0，之后会加上冷却时间

        if (canUseFlask)
        {
            flaskCoolDown = currentFlask.itemCoolDown;
            currentFlask.Effect(null);
            lastTimeUseFlask = Time.time;
        }
        else
            Debug.Log("Flash is on cooldown");

    }

    public bool CanUseArmor()
    {
        ItemData_equipment currentAArmor = Inventory.instance.GetEquipment(EquipmentType.Armor);

        if (Time.time > lastTimeUseArmorAbility + armorCoolDown)
        {
            armorCoolDown = currentAArmor.itemCoolDown;
            lastTimeUseArmorAbility = Time.time;
            return true;
        }
        return false;

    }

    public void LoadData(GameData _data)
    {
        //加载逻辑分为两步：先从 GameData 中读取数据并暂存，再通过初始化方法将暂存数据还原为实际的物品 / 装备对象。

        // 1. 加载背包/仓库物品：从GameData.inventory中读取ID和数量，找到对应物品数据并暂存到loadedItems
        foreach (KeyValuePair<string, int> pair in _data.inventory)
        {
            foreach (var item in itemDataBase) // 从物品数据库中查找对应ID的物品
            {
                if (item != null && item.itemID == pair.Key)
                {
                    InventoryItem itemToLoad = new InventoryItem(item);     //创建实例
                    itemToLoad.stackSize = pair.Value;   //设置数量
                    loadedItems.Add(itemToLoad);    //暂存入itemtoload
                }
            }
        }

        // 2. 加载装备：从GameData.equipmentId中读取ID，找到对应装备数据并暂存到loadedEquipment
        foreach (string loadedItemId in _data.equipmentId)
        {
            foreach (var item in itemDataBase)     // 从物品数据库中查找对应ID的装备
            {
                if (item != null && loadedItemId == item.itemID)
                {
                    loadedEquipment.Add(item as ItemData_equipment);    // 暂存到loadedEquipment
                }
            }
        }
        AddStartingItem();



    }

    public void SaveData(ref GameData _data)
    {
        //保存时不直接存储物品对象，而是存储物品的唯一标识（itemID）和数量（stackSize），这样可以减少存储体积，且避免序列化对象的复杂问题。
        //背包（inventory）和仓库（stash）的物品统一存在 GameData.inventory 中，通过 itemID 区分；装备则单独存在 GameData.equipmentId 中，只记录已装备的物品 ID。


        _data.inventory.Clear();
        _data.equipmentId.Clear();

        //遍历背包中的物品，将物品ID和数量存入GameData.inventory
        foreach (KeyValuePair<ItemData, InventoryItem> pair in inventoryDictionary)
        {
            _data.inventory.Add(pair.Key.itemID, pair.Value.stackSize);
        }

        //遍历仓库中的物品，同样存入GameData.inventory
        foreach (KeyValuePair<ItemData, InventoryItem> pair in stashDictionary)
        {
            _data.inventory.Add(pair.Key.itemID, pair.Value.stackSize);
        }

        //遍历装备字典，将装备的ID存入GameData.equipmentId
        foreach (KeyValuePair<ItemData_equipment, InventoryItem> pair in equipmentDictionary)
        {
            _data.equipmentId.Add(pair.Key.itemID);
        }

    }


#if UNITY_EDITOR
    [ContextMenu("Fill up item data base")]
    private void FillUpItemDataBase() => itemDataBase = new List<ItemData>(GetItemDataBase());

    private List<ItemData> GetItemDataBase()
    {
        //作用：从项目资源中加载所有 ItemData 类型的 ScriptableObject（物品配置文件），作为 “物品数据库”。
        //保存时只存了 itemID，加载时需要通过 itemID 从数据库中找到对应的物品原型，才能重建物品实例。
        itemDataBase = new List<ItemData>();
        // 从Assets/Data/Items路径下加载所有ItemData资源
        string[] assetNames = AssetDatabase.FindAssets("", new[] { "Assets/Data/Items" });
        foreach (string SOName in assetNames)
        {
            var SOpath = AssetDatabase.GUIDToAssetPath(SOName);
            var itemData = AssetDatabase.LoadAssetAtPath<ItemData>(SOpath);
            itemDataBase.Add(itemData);
        }
        return itemDataBase;
    }


#endif
}
