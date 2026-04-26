using System.Text;
using UnityEngine;



#if UNITY_EDITOR
using UnityEditor;
#endif

public enum ItemType
{
    Material,
    Equipment
}


[CreateAssetMenu(fileName ="New Item Data", menuName ="Data/Item")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public string itemName;
    public Sprite icon;
    public string itemID;

    [Range(0,100)]
    public float dropChance;

    protected StringBuilder sb = new StringBuilder();

    private void OnValidate()   //在编辑器中，每当 ItemData 资源被修改或加载时，自动将其 GUID 同步到 itemID，保证 itemID 始终是该物品的唯一、稳定标识符
    {
#if UNITY_EDITOR    //这是 Unity 的条件编译指令，意思是仅在 Unity 编辑器环境下才会执行包含的代码，不会被打包到最终发布的游戏程序中。
        string path = AssetDatabase.GetAssetPath(this);  //接收一个 Object 类型的参数，返回该资源在项目中的相对路径

        //GUID 是 Unity 自动为每个资源生成的唯一字符串标识，即使资源被移动、重命名，其 GUID 也不会改变。这确保了资源的唯一识别性，比路径更可靠。
        //将资源的路径转换为 GUID（全局唯一标识符）,最终将获取到的 GUID 赋值给 itemID 变量，确保 itemID 始终与当前 ScriptableObject 资源的唯一标识绑定
        itemID = AssetDatabase.AssetPathToGUID(path);  
#endif

    }


    public virtual string GetDescription()
    {
        return "";
    }


}
