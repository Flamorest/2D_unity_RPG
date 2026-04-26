using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_HealthBar : MonoBehaviour
{
    private Entity entity => GetComponentInParent<Entity>();
    private RectTransform myTransform;
    private CharacterStats myStats => GetComponentInParent<CharacterStats>();
    private Slider slider;

    private void Start()
    {
        myTransform = GetComponent<RectTransform>();
        slider = GetComponentInChildren<Slider>();


        UpdateHealthUI();  //初始化UI

    }


    private void UpdateHealthUI()
    {
        slider.maxValue = myStats.GetMaxHealthValue();
        slider.value = myStats.currentHealth;
    }
    private void OnEnable()
    {
        entity.onFlipped += FlipUI;     //onFlipped方法使用的时候，也会调用FlipUI方法
        myStats.onHealthChanged += UpdateHealthUI;      //在调用onHealthChanged的时候，同时调用UpdateHealthUI

    }

    private void OnDisable()
    {
        if (entity != null)
            entity.onFlipped -= FlipUI;
        if (myStats != null)
            myStats.onHealthChanged -= UpdateHealthUI;
    }
    private void FlipUI() => myTransform.Rotate(0, 180, 0);



}
