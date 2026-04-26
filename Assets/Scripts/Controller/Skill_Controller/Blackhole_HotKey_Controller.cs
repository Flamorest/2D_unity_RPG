using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Blackhole_HotKey_Controller : MonoBehaviour
{
    private SpriteRenderer sr;
    private KeyCode myHotKey;
    private TextMeshProUGUI myText;

    private Transform MyEnemy;
    private BlackGole_Skill_Controller blackhole;

    public void SetupHotkey(KeyCode _myNewHotkey, Transform _myEnemy, BlackGole_Skill_Controller _myBlackhole)  //获取当前对象上的TextMeshProUGUI组件,将传入的热键保存,将热键转换为字符串显示在UI文本上
    { 
        sr= GetComponent<SpriteRenderer>();
        myText = GetComponentInChildren<TextMeshProUGUI>();

        MyEnemy = _myEnemy;
        blackhole= _myBlackhole;
        myHotKey = _myNewHotkey;
        myText.text = myHotKey.ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(myHotKey))
        {
            blackhole.AddEnemyToList(MyEnemy);

            myText.color = Color.clear;
            sr.color = Color.clear;
        }
    }
}
