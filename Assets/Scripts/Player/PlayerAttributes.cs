using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttributes
{
    public const float MaxLevel = 9999;
    public const float BaseDamage = 100f;
    public const float BaseSwordSize = 200f;//175f;
    public const float BaseHealth = 100f;
    public const float BaseJumpForce = 20f;
    public const float BaseKnockBackForce = 100f;
    public const float BaseMoveSpeed = 80f;
    public const float BaseLucky = 1f;
    public const float BaseDefense = 0.001f;
    public const float BaseEvasion = 0.001f;
    public const float BaseCriticalChance = 0.001f;
    public const float BaseCriticalDamage = 0.001f;
    public const float BaseBerserkTime = 0.001f;
    public const float BaseXpMultiplier = 0.001f;
    public const float BaseMatchSpeed = 1f;
    public const float BaseReroll = 1f;
    public const float BaseXpByTime = 0.0001f;
    public const float BaseGoldenCardAttractor = 1f;
    public const float BaseDamagePerLevel = 0.0001f;
    public const float BaseHealthPerLevel = 0.0001f;
    public const float BaseCriticalDamagePerLevel = 0.00001f;
    public const float BaseBerserkWrathfulPerLevel = 0.000001f;

    public const float MaxDamage = 180f;
    public const float MaxSwordSize = 210f;//210f;//235f;
    public const float MaxHealth = 300f;
    public const float MaxJumpForce = 30f;
    public const float MaxKnockBackForce = 100f;
    public const float MaxMoveSpeed = 30f;
    public const float MaxLucky = 70f;
    public const float MaxDefense = 0.3f;
    public const float MaxEvasion = 0.3f;
    public const float MaxCriticalChance = 0.3f;
    public const float MaxCriticalDamage = 1f;
    public const float MaxBerserkTime = 60f;
    public const float MaxXpMultiplier = 20f;
    public const float MaxMatchSpeed = 2f;
    public const float MaxReroll = 50f;
    public const float MaxXpByTime = 1.5f;
    public const float MaxGoldenCardAttractor = 60f;
    public const float MaxDamagePerLevel = 0.3f;
    public const float MaxHealthPerLevel = 0.2f;
    public const float MaxCriticalDamagePerLevel = 0.003f;
    public const float MaxBerserkWrathfulPerLevel = 0.03f; //0.1f

    public const float DamageFactor = MaxDamage / BaseDamage;
    public const float SwordSizeFactor = MaxSwordSize / BaseSwordSize;
    public const float HealthFactor = MaxHealth / BaseHealth;
    public const float JumpForceFactor = MaxJumpForce / BaseJumpForce;
    public const float KnockBackForceFactor = MaxKnockBackForce / BaseKnockBackForce;
    public const float MoveSpeedFactor = MaxMoveSpeed / BaseMoveSpeed;
    public const float LuckyFactor = MaxLucky / BaseLucky;
    public const float DefenseFactor = MaxDefense / BaseDefense;
    public const float EvasionFactor = MaxEvasion / BaseEvasion;
    public const float CriticalChanceFactor = MaxCriticalChance / BaseCriticalChance;
    public const float CriticalDamageFactor = MaxCriticalDamage / BaseCriticalDamage;
    public const float BerserkTimeFactor = MaxBerserkTime / BaseBerserkTime;
    public const float XpMultiplierFactor = MaxXpMultiplier / BaseXpMultiplier;
    public const float MatchSpeedFactor = MaxMatchSpeed / BaseMatchSpeed;
    public const float RerollFactor = MaxReroll / BaseReroll;
    public const float XpByTimeFactor = MaxXpByTime / BaseXpByTime;
    public const float GoldenCardAttractorFactor = MaxGoldenCardAttractor / BaseGoldenCardAttractor;
    public const float DamagePerLevelFactor = MaxDamagePerLevel / BaseDamagePerLevel;
    public const float HealthPerLevelFactor = MaxHealthPerLevel / BaseHealthPerLevel;
    public const float CriticalDamagePerLevelFactor = MaxCriticalDamagePerLevel / BaseCriticalDamagePerLevel;
    public const float BerserkWrathfulPerLevelFactor = MaxBerserkWrathfulPerLevel / BaseBerserkWrathfulPerLevel;

    public PlayerAttributes()
    {
        playerLvl = 0;
        swordRange = 0f;
        moveSpeed = 0f;
        jumpForce = 0f;
        health = 0f;
        knockbackForce = 0f;
        attackDamage = 0f;
        lucky = 0f;
        extraDefense = 0f;
        extraEvasion = 0f;
        extraCriticalChance = 0f;
        extraCriticalDamage = 0f;
        extraBerserkTime = 0f;
        extraXpMultiplier = 0f;
        matchSpeed = 0f;
        extraReroll = 0f;
        extraXpByTime = 0f;
        extraGoldenCardAttractor = 0f;
        souls = 0;
        permanentDmgValue = 0;
        permanentCritDmgValue = 0;
        attackDamagePerLevel = 0f;
        healthPerLevel = 0f;
        extraCriticalDamagePerLevel = 0f;
        extraBerserkWrathfulPerLevel = 0f;
        unlockedSkillSlots = 1;
        //boughtSkills = new List<string>();

    }

    public int playerLvl = 0;
    public float swordRange = 0;
    public float moveSpeed = 0;
    public float jumpForce = 0;
    public float health = 0;
    public float knockbackForce = 0;
    public float attackDamage = 0;
    public float lucky = 0;
    public float extraDefense = 0;
    public float extraEvasion = 0;
    public float extraCriticalChance = 0;
    public float extraCriticalDamage = 0;
    public float extraBerserkTime = 0;
    public float extraXpMultiplier = 0;
    public float matchSpeed = 0;
    public float extraReroll = 0;
    public float extraXpByTime = 0;
    public float extraGoldenCardAttractor = 0;
    public float attackDamagePerLevel = 0;
    public float healthPerLevel = 0;
    public float extraCriticalDamagePerLevel = 0;
    public float extraBerserkWrathfulPerLevel = 0;

    public int unlockedSkillSlots = 1;
    public bool questTimeAlive = false;
    public int questTimeAliveObjective = 20; //+=1
    public bool questLevel = false;
    public int questLevelObjective = 400; //+=100
                                          //public int questTimeAliveFactor = 0; //30  cost 500

    public int souls = 0;
    public float soulsPerLevel = 0;
    public float soulsPerEnemy = 0;
    public float soulsPerTime = 0;
    public float soulsPerDmgBoss = 0;
    public float permanentDmgValue = 0;
    public float permanentCritDmgValue = 0;
    public float permanentXpMultiplierValue = 0;
    public float permanentBerserkTimeValue = 0;
    public float permanentRerollsValue = 0;
    public float permanentDamageMultiplierValue = 0;
    public float permanentSwordDmgValue = 0;
    public float permanentLightningBoltDmgValue = 0;
    public float permanentLaserBeamDmgValue = 0;
    public float permanentQuakeDmgValue = 0;
    public float permanentCrystalSpineDmgValue = 0;
    public float permanentBleedingDmgValue = 0;
    public float permanentExplosionDmgValue = 0;
    public float permanentPentagramDmgValue = 0;
    public float permanentInfernoWingsDmgValue = 0;
    public float permanentMaxCardTakeValue = 0;
    public float permanentMaxCardSpawnValue = 0;
    public float permanentHealthMultiplier = 0;

    public HashSet<string> boughtSkills = new HashSet<string>();

    public float SwordRange { get => swordRange + BaseSwordSize; }
    public float JumpForce { get => jumpForce + BaseJumpForce; }
    public float AttackDamage { get => attackDamage + BaseDamage; }
    public float AttackDamagePerLevel { get => attackDamagePerLevel + BaseDamagePerLevel; }
    public float Health { get => ((health + BaseHealth)*(PlayerManager.instance != null ? PlayerManager.instance.healthMultiplier : 1) + (PlayerManager.instance != null ? HealthPerLevel * PlayerManager.instance.tempPlayerLevel : 0f)); }
    public float HealthPerLevel { get => (healthPerLevel + BaseHealthPerLevel); }
    public float KnockbackForce { get => knockbackForce + BaseKnockBackForce; }
    public float MoveSpeed { get => moveSpeed + BaseMoveSpeed; }
    public float Lucky { get => (lucky + BaseLucky) / 100; }
    public float ExtraDefense { get => (extraDefense + BaseDefense) / 100; }
    public float ExtraEvasion { get => (extraEvasion + BaseEvasion) / 100; }
    public float ExtraCriticalChance { get => (extraCriticalChance + BaseCriticalChance) / 100; }
    public float ExtraCriticalDamage { get => (extraCriticalDamage + BaseCriticalDamage) + (PlayerManager.instance != null ? ExtraCriticalDamagePerLevel * PlayerManager.instance.tempPlayerLevel : 0f); }
    public float ExtraCriticalDamagePerLevel { get => (extraCriticalDamagePerLevel + BaseCriticalDamagePerLevel) / 100; }
    public float ExtraBerserkTime { get => (extraBerserkTime + BaseBerserkTime) / 100; }
    public float ExtraBerserkWrathfulPerLevel { get => (extraBerserkWrathfulPerLevel + BaseBerserkWrathfulPerLevel) * (PlayerManager.instance != null ? PlayerManager.instance.tempPlayerLevel : 1f); }
    public float ExtraXpMultiplier { get => (extraXpMultiplier + BaseXpMultiplier); }
    public float MatchSpeed { get => (matchSpeed + BaseMatchSpeed); }
    public float ExtraReroll { get => (extraReroll + BaseReroll); }
    public float ExtraXpByTime { get => (extraXpByTime + BaseXpByTime); }
    public float ExtraGoldenCardAttractor { get => (extraGoldenCardAttractor + BaseGoldenCardAttractor); }


}
