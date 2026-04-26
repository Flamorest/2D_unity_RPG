using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftWindow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private Image itemIcon;
    [SerializeField] private Button craftButton;

    [SerializeField] private Image[] materialImage;

    public void SetupCraftWindow(ItemData_equipment _data)
    {
        craftButton.onClick.RemoveAllListeners();       //移除按钮上所有已注册的点击事件监听器,保证后续为按钮添加的新监听器是唯一有效的

        for (int i = 0; i < materialImage.Length; i++)      //这个循环把所有图片都清除
        {
            materialImage[i].color = Color.clear;
            materialImage[i].GetComponentInChildren<TextMeshProUGUI>().color = Color.clear;
        }

        for (int i = 0; i < _data.craftingMaterials.Count; i++)     //设置新图片
        {
            if (_data.craftingMaterials.Count > materialImage.Length)       //如果插槽数量多于4，就报错
                Debug.LogWarning("you have more material than you need");

            materialImage[i].sprite = _data.craftingMaterials[i].data.icon;
            materialImage[i].color = Color.white;

            TextMeshProUGUI materialSlotText = materialImage[i].GetComponentInChildren<TextMeshProUGUI>();

            materialSlotText.text = _data.craftingMaterials[i].stackSize.ToString();
            materialSlotText.color = Color.white;


            

        }

        itemName.text = _data.itemName;
        itemIcon.sprite = _data.icon;
        itemDescription.text = _data.GetDescription();

        craftButton.onClick.AddListener(() => Inventory.instance.CanCraft(_data,_data.craftingMaterials));  //为按钮添加了一个新的点击事件监听器并执行一个 lambda 表达式，调用CanCraft方法，

    }

}
