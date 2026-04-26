using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StatSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private UI ui;
    [SerializeField] private string statName;

    [SerializeField] private StatType statType;
    [SerializeField] private TextMeshProUGUI statValueText;
    [SerializeField] private TextMeshProUGUI statNameText;

    [TextArea]
    [SerializeField] private string statDescription;

    private void OnValidate()
    {
        gameObject.name = "Stat - " + statName;

        if (statNameText != null)
        {
            statNameText.text = statName;
        }
    }

    private void Start()
    {
        UpdateStatValueUI();

        ui = GetComponentInParent<UI>();
    }
        
    public void UpdateStatValueUI()
    {
        PlayerStats playerstats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        if (playerstats != null)
        {
            statValueText.text=playerstats.StatOfType(statType).GetValue().ToString();

            if (statType == StatType.health)
                statValueText.text = playerstats.GetMaxHealthValue().ToString();

            if (statType == StatType.damage)
                statValueText.text = (playerstats.damage.GetValue()+playerstats.strength.GetValue()).ToString();

            if (statType == StatType.critpower)
                statValueText.text = (playerstats.critPower.GetValue() + playerstats.strength.GetValue()).ToString();

            if (statType == StatType.critchance)
                statValueText.text = (playerstats.critChance.GetValue() + playerstats.agility.GetValue()).ToString();

            if (statType == StatType.evasion)
                statValueText.text = (playerstats.evasion.GetValue() + playerstats.agility.GetValue()).ToString();

            if (statType == StatType.magicregistance)
                statValueText.text = (playerstats.magicResistance.GetValue() + (playerstats.intelligence.GetValue() * 3)).ToString();




        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.statToolTip.ShowStatToolTip(statDescription);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.statToolTip.HideStatToolTip();
    }
}
