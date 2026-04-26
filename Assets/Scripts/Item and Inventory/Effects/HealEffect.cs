using UnityEngine;


[CreateAssetMenu(fileName = "Heal Effect", menuName = "Data / ItemEffect / Heal")]
public class HealEffect : ItemEffect
{
    [Range(0f, 1f)]
    [SerializeField] private float healPercentage;



    public override void ExecuteEffect(Transform _enemyPosition)
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        int healAmount = Mathf.RoundToInt(playerStats.GetMaxHealthValue() * healPercentage);

        playerStats.IncreaseHealthBy(healAmount);
    }
}
