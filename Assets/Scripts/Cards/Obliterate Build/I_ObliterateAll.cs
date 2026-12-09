using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;


[CreateAssetMenu(fileName = "I_ObliterateAll Card", menuName = "Cards/Obliterate/I_ObliterateAll")]
public class I_ObliterateAll : Card
{
    public float radius = 2000;
    public override void Activate()
    {
        base.Activate();
        Game_Manager.instance.enemiesWhereObliterated = true;
        //EnemyPoolManager.instance.CallFunctionFromAllEnemies(enemyManager => enemyManager.ReceiveHitKill());
        Vector3 p = PlayerManager.instance.transform.position;

        float2 pos = new float2(p.x, p.y);
        EnemySimulationWorld.Instance.RegisterCirclePercent(pos, radius, 1, 1);

    }

    public override bool PreRequisite()
    {
        return !Game_Manager.instance.enemiesWhereObliterated;
    }
}
