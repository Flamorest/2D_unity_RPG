using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]   //可以在unity中看到这个值
public class Stats      //这个类用来统一管理属性值，并方便做拓展
{
    [SerializeField] private int baseValue;

    public List<int> modifiers;     //将角色和敌人的属性进行封装，对一些属性的改变在这个脚本进行计算
   
    public int GetValue()       //baseValue是私有的，无法在CharacterStats中获得，因此用方法获得
    {
        int finalValue = baseValue;

        foreach (int modifier in modifiers)
        {
            finalValue += modifier;
        }
        
        return finalValue;
    }

    public void SetDefaultValue(int _value)
    {
        baseValue = _value;
    }

    public void AddModifier(int _modifier)
    {
        modifiers.Add(_modifier);
    }
    public void RemoveModifier(int _modifier)
    {
        modifiers.Remove(_modifier);
    }

}
