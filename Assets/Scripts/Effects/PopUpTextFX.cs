using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PopUpTextFX : MonoBehaviour
{
    private TextMeshPro myText;

    [SerializeField] private float speed; // 文字向上移动的速度
    [SerializeField] private float disappearanceSpeed; // 文字消失阶段的移动速度
    [SerializeField] private float colorDisappearanceSpeed; // 颜色消失的速度

    [SerializeField] private float lifeTime; // 文字的总生存时间

    private float textTimer;

    void Start()
    {
        myText = GetComponent<TextMeshPro>();
        textTimer = lifeTime;   //初始化
    }

    void Update()
    {
        //每帧让文字向上移动（y轴 + 1方向）
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, transform.position.y + 1), speed * Time.deltaTime);
        textTimer -= Time.deltaTime;


        if (textTimer < 0)  // 生存时间结束后开始消失
        {
            // 逐渐降低透明度（alpha值）
            float alpha = myText.color.a - colorDisappearanceSpeed * Time.deltaTime;
            myText.color = new Color(myText.color.r, myText.color.g, myText.color.b, alpha);

            // 当透明度低于50时加速移动消失
            if (myText.color.a < 50)
                speed = disappearanceSpeed;

            // 透明度低于0时消失
            if (myText.color.a <= 0)
                Destroy(gameObject);
        }


    }
}
