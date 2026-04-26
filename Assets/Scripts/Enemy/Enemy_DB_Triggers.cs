using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_DB_Triggers : EnemyAnimationTrigger
{
    private Enemy_DeadthBringer enemy_DeadthBringer => GetComponentInParent<Enemy_DeadthBringer>();

    private void ReLocate() => enemy_DeadthBringer.FindPosition();

    private void MakeInvisible() => enemy_DeadthBringer.fx.MakeTransparent(true);
    private void MakeVisible() => enemy_DeadthBringer.fx.MakeTransparent(false);



}
