using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver    //Unity 自带的Dictionary<TKey, TValue>不支持序列化，而序列化在 Unity 开发中是刚需
{
    //在 Unity 语境中，“序列化”（Serialization）指的是将对象的状态转换为可存储或传输格式的过程（比如二进制、JSON 等）。它主要用于两个场景：
    //在 Inspector 面板中显示和编辑数据：让开发者能在编辑器中直观地配置数据（比如拖入资源、修改数值）。
    //数据持久化：将游戏状态（如存档、设置）保存到本地文件，或通过网络传输。

    //具体实现逻辑（如你之前的代码）：
    //继承Dictionary<TKey, TValue>，保留字典的所有方法（Add、ContainsKey、索引访问等）；
    //用两个List（List<TKey> 和List<TValue>）存储键和值 —— 因为List是 Unity 能序列化的类型（带[Serializable] 且结构简单）；
    //实现ISerializationCallbackReceiver接口，在序列化 / 反序列化时同步字典和列表：
    //序列化前（OnBeforeSerialize）：把字典中的键值对分别 “拷贝” 到两个列表中（让 Unity 能序列化列表）；
    //反序列化后（OnAfterDeserialize）：从两个列表中读取键值对，重建字典（恢复字典的映射关系）。

    [SerializeField] private List<TKey> keys = new List<TKey>();
    [SerializeField] private List<TValue> values = new List<TValue>();

    public void OnBeforeSerialize()
    {
        keys.Clear();
        values.Clear();

        foreach (KeyValuePair<TKey, TValue> pair in this)
        {
            keys.Add(pair.Key);
            values.Add(pair.Value);
        }
    }
    public void OnAfterDeserialize()
    {
        this.Clear();

        if (keys.Count != values.Count)
        {
            Debug.Log("键值的数量不同");
        }

        for (int i = 0; i < keys.Count; i++)
        {
            this.Add(keys[i], values[i]);
        }


    }

}
