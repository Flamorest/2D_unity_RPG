using UnityEngine;




[CreateAssetMenu(fileName = "Buff Effect2", menuName = "Data / ItemEffect / Buff2")]
public class Buff_Effect2 : ItemEffect
{
    private PlayerStats stats;
    [SerializeField] private StatType buffType;
    [SerializeField] private int buffAmount;
    [SerializeField] private float buffDuration;

    public override void ExecuteEffect(Transform _enemyPosition)
    {
        stats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        stats.IncreaseStatsBy(buffAmount, buffDuration, stats.StatOfType(buffType));
    }

    


}
