using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_FadeScreen : MonoBehaviour
{
    private Animator anim;

    private void Awake()
    {
        // 尝试获取自身的Animator组件
        anim = GetComponent<Animator>();

        // 若自身没有，尝试查找子物体的Animator（防止组件挂载在子对象上）
        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        // 最终检查，强制提示错误
        if (anim == null)
        {
            Debug.LogError("UI_FadeScreen：未找到Animator组件！请在挂载该脚本的对象或其子对象上添加Animator组件。", this);
        }
    }


    //void Start()
    //{
    //    anim = GetComponent<Animator>();
    //    if (anim == null)
    //        Debug.Log("UI_FadeScreen: 未找到Animator组件！");
    //}

    public void FadeOut() //=> anim.SetTrigger("fadeOut");
    {
        if(anim != null)
            anim.SetTrigger("fadeOut");
        else
            Debug.LogError("UI_FadeScreen.FadeOut()：anim为null，无法触发fadeOut动画！", this);
    }
    public void FadeIn() //=> anim.SetTrigger("fadeIn");
    {
        if(anim != null)
            anim.SetTrigger("fadeIn");
        else
            Debug.LogError("UI_FadeScreen.FadeIn()：anim为null，无法触发fadeIn动画！", this);
    }
}
