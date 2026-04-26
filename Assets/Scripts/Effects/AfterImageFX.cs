using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//创建一个临时的 "残影" 游戏对象，让其逐渐变得透明，最终自动销毁，从而模拟物体移动时留下的拖影效果
public class AfterImageFX : MonoBehaviour
{
    private SpriteRenderer sr;
    private float colorLoseRate;

    //
    public void SetupAfterImage(float _losingSpeed, Sprite _spriteImage)
    {
        sr = GetComponent<SpriteRenderer>();

        sr.sprite = _spriteImage;
        colorLoseRate = _losingSpeed;
    }

    //计算当前残影的透明度（alpha），使其按colorLoseRate随时间逐渐降低；更新SpriteRenderer的颜色，保持 RGB 值不变，只降低透明度；
    private void Update()
    {
        float alpha = sr.color.a - colorLoseRate * Time.deltaTime;
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);

        if (sr.color.a <= 0)
        {
            Destroy(gameObject);
        }
    }

}
