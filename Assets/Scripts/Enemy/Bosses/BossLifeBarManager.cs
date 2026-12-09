using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossLifeBarManager : MonoBehaviour
{
    public EnemyManager enemyManager;
    public Image lifeBarImg;

    private float inicialHp;
    private void Start() {
        if (enemyManager == null)
        {
            enemyManager = GetComponentInParent<EnemyManager>();
        }
        inicialHp = enemyManager.CalculateHealthValue();
    }

    private void LateUpdate() {
        UpdateLifeBar();
        if(PlayerManager.instance.isDead){
            gameObject.SetActive(false);
        }
    }
    public void UpdateLifeBar(){
        lifeBarImg.fillAmount = 1;
        lifeBarImg.fillAmount -= 1 - EnemySimulationWorld.Instance.hp[enemyManager.id] / inicialHp;//enemyManager._attributes.health/inicialHp;
    }
}
