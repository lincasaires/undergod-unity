using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss5_Controller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    public GameObject skill1;
    public BossPushCircle quakePushCircle;

    private Animator anim;
    //private float distanceThreshold = 50f; // Distância de detecção do jogador

    private float skill1CooldownCountdown = 10f;
    [SerializeField] private float skill1Cooldown = 9f;
    private float inicialHp = 0;
    private bool isRaged = false;
    
    void Start()
    {
        anim = GetComponent<Animator>();
        inicialHp = enemyManager.GetCurrentHP();
        quakePushCircle.knockBackMultiplier *= EnemySpawner.Instance.qntBossesSpawned;
    }

    void LateUpdate()
    {

        if (enemyManager.render.isVisible && skill1CooldownCountdown <= 0)
        {   
            anim.SetTrigger("Skill1");
            skill1CooldownCountdown = skill1Cooldown;
        }
        if (!isRaged && enemyManager.GetCurrentHP() <= inicialHp/2)
        {
            isRaged = true;
            Debug.Log("Boss5 rage activated!");
            skill1Cooldown /= 2;
            quakePushCircle.knockBackMultiplier *= 1.5f;
        }

       
        skill1CooldownCountdown -= Time.deltaTime;

    }

 
}
