using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class BossEnemy : EnemyManager
{
    private bool isDeadBoss = false;
    public Skill skillToUnlock;
    public float changeAnchorTime = 10f;
    public float unfreezeTime = 10f;
    public bool changeAnchor = true;
    public bool useCustomAnchor = false;
    public float2 customAnchor = new float2(0, 0);

    [Tooltip("Começa no 3")] public int bossIndex;
    public override void _OnEnable()
    {

        if (useCustomAnchor)
        {
            changeAnchorTime = 1f;
        }
        InvokeRepeating(nameof(ChangeAnchor), changeAnchorTime, changeAnchorTime);
        InvokeRepeating(nameof(Unfreeze), unfreezeTime, unfreezeTime);

        Game_Manager.instance.bossInArea = true;

    }

    public override void PlayDesintegrateEffect()
    {
        //base.PlayDesintegrateEffect();
    }
    public override void UpdatePlayerDmgScore(float damageToTake)
    {
        base.UpdatePlayerDmgScore(damageToTake);
        PlayerManager.instance.damageToBossScore += damageToTake / 1000000;
    }

    public override float GetMoveSpeed()
    {
        float baseSpeed = minSpeed * ((PlayerAttributes.BaseMoveSpeed / 2) / 3);


        return baseSpeed;
    }
    public override float CalculateHealthValue()
    {
        return base.CalculateHealthValue() * (DataManager.instance._playerAttributes.playerLvl / 50 + 1) * (PlayerManager.GetTimeAlive() / 600 + 1) * Mathf.Pow( EnemySpawner.Instance.qntBossesSpawned,2);
    }
    public override byte CalculateQntLives()
    {
        return 1;
    }
    public override float GetKnockbackFacility()
    {
        return base.GetKnockbackFacility()/EnemySpawner.Instance.qntBossesSpawned;
    }

    public override void Die()
    {
        if (!isDeadBoss)
        {
            isDeadBoss = true;
            Game_Manager.instance.bossInArea = false;
            PlayerManager.instance.tempPlayerLevel += 100;
            LevelUpPool.instance.BurstPlayerLevelPopup();
            Debug.Log("bossisedead");
            EnemySpawner.Instance.spawnBossTime = PlayerManager.GetTimeAlive() + (300 * UndestructableGameManager.instance.matchSpeed);
            EnemySpawner.Instance.canSpawnBoss = true;

        }
        DataManager.instance.deadBosses[bossIndex] = true;
        //skillToUnlock.SetIsEnabled(true);
        AllPlayerSkills.instance.EnableSkillOnce(skillToUnlock);


        PlayBossDieEffect();
        //BossMenuManager.instance.Activate(3);
        //Destroy(gameObject);
    }

    private void ChangeAnchor()
    {
        Unity.Mathematics.float2 newAnchor = UnityEngine.Random.insideUnitCircle * UnityEngine.Random.Range(maxAnchorDistance / 4, maxAnchorDistance);
        newAnchor.y = Mathf.Abs(newAnchor.y);
        if (useCustomAnchor)
        {
            newAnchor = customAnchor;
        }

        EnemySimulationWorld.Instance.anchors[id] = newAnchor;
    }

    private void Unfreeze()
    {
        EnemySimulationWorld.Instance.isFrozen[id] = 0;
    }
    //public override bool ForceDisable()
    //{
    //    return false;
    //}

}
