using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGlobals : MonoBehaviour
{
    public static EnemyGlobals instance;

    public const float EnemyCollisionCooldown = 0.00001f;
    public const float SpawnDistance = 1815;
    public const float MinRespawnDistance = 900;
    public const float MaxRespawnDistance = 1500;
    public static float RespawnDistanceSq = MinRespawnDistance* MinRespawnDistance;
    //public float enemyCollisionCountdown = 0;
    public  float cameraShakeIntensity = 0.1f;
    public  float cameraShakeDuration = 0.1f;
    public const float SpeedByDistanceFromTarget = 0.1f;
    public Vector2 targetToFollowPos;
    public Transform targetToFollow;
    public int minLives = 5;
    public int maxLives = 30;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        
    }
    private void Start()
    {
        
        targetToFollow = PlayerManager.instance.transform;
    }
    private void LateUpdate()
    {
        targetToFollowPos = targetToFollow.position;
        //SetRespawnDistance();
    }

    public void SetRespawnDistance()
    {
        if (PlayerManager.instance == null)
            return;

        float playerHpPercent = PlayerManager.instance.PercentageOfHealthLeft();

        if (Game_Manager.HardPression() || Game_Manager.MediumPression())
        {
            playerHpPercent = 1;
        }

        // Interpolação linear inversa
        float respawnDistance =  Mathf.Lerp(MaxRespawnDistance, MinRespawnDistance, playerHpPercent);
        RespawnDistanceSq = respawnDistance * respawnDistance;



    }

    //private void FixedUpdate()
    //{
    //    enemyCollisionCountdown -= Time.deltaTime;
    //}
}
