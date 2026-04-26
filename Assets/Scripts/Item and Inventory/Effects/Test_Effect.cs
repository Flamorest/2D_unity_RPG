using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

[CreateAssetMenu(fileName = "Test Effect", menuName = "Data / ItemEffect / Test")]
public class Test_Effect : ItemEffect
{
    private PlayerStats stats;
    public override void ExecuteEffect(Transform _enemyPosition)
    {
        stats = PlayerManager.instance.player.GetComponent<PlayerStats>();
  }
}
