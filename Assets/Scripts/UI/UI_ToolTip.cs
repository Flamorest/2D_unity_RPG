using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    [SerializeField] private float xLimit = 960;
    [SerializeField] private float yLimit = 540;

    [SerializeField] private float xOffset = 150;
    [SerializeField] private float yOffset = 150;

    public virtual void AdjustPosition()        //这个方法只适用于同一种分辨率的屏幕，是根据屏幕分辨率的一半一半来设定的，改进方法可以使用canvas的一半的坐标
    {

        Vector2 mousePosition = Input.mousePosition;
        float newxOffset = 0;
        float newyOffset = 0;

        if (mousePosition.x > xLimit)
            newxOffset = -xOffset;
        else
            newxOffset = xOffset;
        if (mousePosition.y > yLimit)
            newyOffset = -yOffset;
        else
            newyOffset = yOffset;

        transform.position = new Vector2(mousePosition.x + newxOffset, mousePosition.y + newyOffset);     //根据鼠标箭头所在位置，技能描述框会进行偏移

    }

    public void AdjustFontSize(TextMeshProUGUI _text)       //用比较生硬的办法调整字体大小，在改变使用设备的时候可能会出问题
    {
        if (_text.text.Length > 12)
            _text.fontSize = _text.fontSize * .8f;
    }


}
