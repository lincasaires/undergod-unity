using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss4_Controller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;

    private float inicialHp = 0;
    private bool isRaged = false;

    void Start()
    {

        inicialHp = enemyManager.GetCurrentHP();

    }

    private void LateUpdate()
    {
        if (!isRaged && enemyManager.GetCurrentHP() <= inicialHp / 2)
        {
            isRaged = true;
            Debug.Log("Boss4 rage activated!");
            EnemySimulationWorld.Instance.moveSpeeds[enemyManager.id] *= 1.5f;
        }
    }
}
