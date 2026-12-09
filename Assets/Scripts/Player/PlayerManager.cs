using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;


    public float maxFlySpeed = 10;
    public Rigidbody2D rb;
    public bool isFlying = false;
    public GameObject takeDamageCollider;
    public SpriteRenderer swordCableSpriteRenderer;
    public SpriteRenderer swordBladeSpriteRenderer;
    public SpriteRenderer headSpriteRenderer;
    public SpriteRenderer playerSpriteRefer;
    public GameObject dieEffect;
    public GameObject catHead;
    public CastGhostTrail[] ghostTrailEmiters;
    public GameObject ghostTrailEffectPool;
    public float healthMultiplier = 1;
    [HideInInspector] public bool ghostTrailEffectEnabled = false;

    [Header("Skill_Items")]
    public Material thunderSwordMaterial;
    public Material infernoWingMaterial;
    public Sprite helmetSprite;
    public GameObject playerSpikes;
    public GameObject[] spikeCollidersHandler;
    public GameObject playerSpikesBuildLightObj;
    public GameObject playerWings;
    public SpriteRenderer[] playerWingSprites;
    public GameObject laserEye;
    public GameObject trombeta;
    public Transform spikesSkill;
    public GameObject spikesSkillColliders;
    public GameObject invulnerableAura;
    public GameObject missileShooter;
    public GameObject[] wingShooters;
    public GameObject bloodCollector;
    public GameObject spiderLegs;
    public GameObject vampireGift;
    public GameObject pentagramSkill;
    public GameObject crossSkill;
    public GameObject obliterateWeapon;
    public GameObject obliterateProjectile;
    public GameObject obliterateExplosion;
    public GameObject mightyCrown;
    public GameObject mightyCrownLight;
    public GameObject shield;
    public GameObject bosonizerObj;

    [HideInInspector] public bool canAttack = true;
    [HideInInspector] public bool isAttacking = false;
    [HideInInspector] public bool isBorning = true;
    [HideInInspector] public bool canDie = true;
    [HideInInspector] public bool isDead;
    [HideInInspector] public bool isVulnerable = true;
    [HideInInspector] public bool isLaserBeamActive = false;
    [HideInInspector] public bool isLightningBoltActive = false;
    [HideInInspector] public bool isDashing = false;
    [HideInInspector] public bool isBlinking = false;
    [HideInInspector] public bool isPlayerGravityChanging = false;
    [HideInInspector] public bool isFacingRight = true;
    [HideInInspector] public bool isBerserkMode = false;
    [HideInInspector] public bool spikeIsActive = false;
    public float receiveDmgCooldown = 0f;
    [HideInInspector] public float originalGravityScale;

    public float maxAltitude = 220f;
    public float minAltitude = 0f;
    public float flyForce;
    public float criticalFactor;
    public byte isCritical;

    #region PlayerScores
    [HideInInspector] public double maxDpsScore = 0f;
    [HideInInspector] public double damageDealtScore = 0f;
    [HideInInspector] public double damageToBossScore = 0f;
    [HideInInspector] public float timeAliveScore = 0f;
    #endregion

    #region SwordMaster
    [HideInInspector] public float swordAttackDmg = 1f;
    [HideInInspector] public float swordSlashDmg = 1f;
    [HideInInspector] public float basicAttackCooldown = 0.6f;
    [HideInInspector] public float swordDamageMultiplier = 1f;
    [HideInInspector] public bool swordUlt = false;
    [HideInInspector] public int swordHitCount = 1;
    [HideInInspector] public int swordMaxHitCount = 10;
    [HideInInspector] public float swordHitCountFactor = 0f;

    #endregion

    #region SharpShooter
    [HideInInspector] public int numOfBullets = 0;
    [HideInInspector] public int numOfExtraBulletHit = 0;
    [HideInInspector] public float infernoWingsAttackDmg = 1f;
    //[HideInInspector]public float bulletAttackDmgMultiplier = 1f;
    #endregion

    #region MightBuild
    [HideInInspector] public float aditionalAttackDmg = 1f;
    [HideInInspector] public float criticalChance = 0.02f;
    [HideInInspector] public float criticalDamage = 1.1f;
    [HideInInspector] public float aerialAttackFactor = 0;
    [HideInInspector] public float doubleDamageChance = 0f;
    [HideInInspector] public float mightySkillDamageMultiplier = 0f;
    #endregion

    #region StormBringerBuild
    [HideInInspector] public float lightningBoltAttackDmg = 1f;
    [HideInInspector] public float lightningBoltAttackDmgMultiplier = 1f;
    [HideInInspector] public int numOfLightningBolt = 0;
    [HideInInspector] public float deadEnemyCastLightningChance = 0f;
    [HideInInspector] public float blinkCastLightningChance = 0f;
    public bool canSpamLightningBolt = false;
    #endregion

    #region BerserkerBuild
    [HideInInspector] public float berserkTime = 0f;
    [HideInInspector] public float berserkTimeCountdown = 0f;
    [HideInInspector] public float berserkDamage = 0f;
    [HideInInspector] public float furyDamage = 0f;
    [HideInInspector] public float furyDamageFactor = 0;
    #endregion

    #region BomberBuild
    [HideInInspector] public float deadEnemyCastExplosionChance = 0f;
    [HideInInspector] public bool spawnBomb = false;
    public int numOfExtraMissiles = 3;
    public float explosionRadius = 20f;
    public float explosionDuration = .1f;
    [HideInInspector] public float explosionAttackDmg = 1f;
    [HideInInspector] public float explosionAttackDmgMultiplier = 1f;
    [HideInInspector] public bool explosionUltActivated = false;
    public float explosionDamageMultiplier = 1;
    [HideInInspector] public float explosionDamageMultiplierFactor = 1;
    #endregion

    #region RazorMasterBuild

    public float spikesDamageMultiplier = 0.5f;
    [HideInInspector] public float pentagramAttackDamage = 1f;
    [HideInInspector] public float pentagramUltAttackDamage = 1f;
    [HideInInspector] public float pentagramDamageMultiplier = 1f;
    [HideInInspector] public float deadEnemyCastPentagramChance = 0f;
    [HideInInspector] public float dashCastPentagramChance = 0f;
    [HideInInspector] public float dashStartCastPentagramChance = 0f;
    [HideInInspector] public int deadEnemyPentagramLimit = 5;
    [HideInInspector] public float deadEnemyPentagramDuration = 5f;
    [HideInInspector] public float deadEnemyPentagramSize = 1f;
    #endregion

    #region PhotonBlaster
    public bool quazarEnabled = false;
    [HideInInspector] public float laserSummonDuration = 4f;
    [HideInInspector] public float laserSummonCooldown = 15f;
    [HideInInspector] public float laserAttackDamage = 2f;
    [HideInInspector] public float laserSkillAttackDamage = 2f;
    [HideInInspector] public float laserAttackDamageMultiplier = 1f;
    #endregion

    #region RenewerBuild
    [HideInInspector] public float lifeStealChance = 0f;
    [HideInInspector] public float lifeStealEffectivity = 1f;
    [HideInInspector] public float totalHealthFactor = 1f;
    #endregion

    #region Resilient Build
    public float aditionalReceiveDmgCooldown = 1f;
    public float evasionChance = 0;
    [HideInInspector] public float secondChancePercentage = 0;
    #endregion

    #region QuakerBuild
     public float shockWaveAttackDamage = 1f;
    [HideInInspector] public float shockWaveDamageMultiplier = 1f;
    [HideInInspector] public float shockWaveFrequency = 1f;
     public float shockWaveHitCooldown = 0.025f;
    [HideInInspector] public float shockWaveDashChance = 0f;
    [HideInInspector] public float shockWaveStartingDashChance = 0f;
    [HideInInspector] public float shockWaveBlinkChance = 0f;
    public float shockWaveRadius = 75f; //100
    public float shockWaveKnockBackMultiplier = 40f; //100
    [HideInInspector] public float shockWaveEnemyCloseChance = 0f;
    #endregion
    #region InfernoWings
    public const float BulletMaxCooldown = 0.6f;
    public const float BulletMinCooldown = 0.3f;
    [HideInInspector] public float bulletMaxCoolDown = 0.4f;
    [HideInInspector] public float bulletMinCoolDown = .2f;
    [HideInInspector] public float infernoWingsAttackDmgMultiplier = 1f;
    #endregion


    #region Vampire
    [HideInInspector] public float bloodAttackDamage = 1f;
    [HideInInspector] public float bloodAttackDamageMultiplier = 5f;
    [HideInInspector] public float bloodBathEffectivity = 0.1f;
    [HideInInspector] public float bloodAttractionForce = 15f;
    // [HideInInspector] public float bloodWeaponDifficult = 20f;
    [HideInInspector] public int maxBloodWeaponQnt = 4;
    [HideInInspector] public float vampireWeaponAttackDamage = 1f;
    [HideInInspector] public float vampireWeaponAttackDamageMultiplier = 1f;
    [HideInInspector] public float vampireBaseCooldown = 6f;
    #endregion
    #region CrystalSpine
    [HideInInspector] public float spikesAttackDamage = 1f;
    [HideInInspector] public float spikesAttackDamageMultiplier = 1f;

    [HideInInspector] public float bleedDamage = 1f;
    [HideInInspector] public float bleedDamageMultiplier = 1f;
    [HideInInspector] public float bleedCooldown = 1f;
    public int maxBleedFactor = 2000;
    [HideInInspector] public bool canApplyBleeding = false;
    public byte bleedIsCritical = 0;

    #endregion

    #region ImmortalBuild

    [HideInInspector] public bool canRechargeBarrier = false;
    [HideInInspector] public float defense = 0;
    [HideInInspector] public int barrier = 0;
    #endregion
    #region Grinder Build
    [HideInInspector] public float xpMultiplier = 1;
    [HideInInspector] public float xpByTimeFactor = 0.0001f;
    public int rerollQnt = 0;
    [HideInInspector] public int rerollIncrement = 1;
    [HideInInspector] public bool doubleLevel = false;
    #endregion

    #region ObliterateBuild
    [HideInInspector] public float obliterateBaseCooldown = 14.9f;
    [HideInInspector] public float obliterateExtraSize = 1;
    [HideInInspector] public bool obliterateUlt = false;

    #endregion

    #region SpiderGoatBuild
    [HideInInspector] public float webExtraDuration = 0;
    [HideInInspector] public float webExtraCooldown = 5;
    [HideInInspector] public float webScale = 4;
    [HideInInspector] public float webDmgMultiplier = 0;
    [HideInInspector] public float webUltimate = 0;
    [HideInInspector] public float minDistanceFromMonsters;

    #endregion

    #region FakeProphet Build
    [HideInInspector] public bool crossColliderEnabled = false;
    [HideInInspector] public bool crossUltimate = false;
    [HideInInspector] public float lightningOnHitCrossChance = 0;
    [HideInInspector] public float explosionOnHitCrossChance = 0;
    [HideInInspector] public float obliterateOnHitCrossChance = 0;
    [HideInInspector] public float crossRdnSkillsRadius = 50f;

    #endregion

    #region Bosonizer Build
    public float bosonizerScale = 25;
    public float bosonizerExtraCooldown = 5;
    public float bosonizerExtraDuration = 0;
    public float bosonizerDamageFactor = 1;
    public bool bosonJailBox = false;

    #endregion

    [HideInInspector] public int takenCardsBonus = 0;
    [HideInInspector] public int activatedCards = 0;
    [HideInInspector] public float goldenCardAttractor = 1;

    public Animator anim;
    public float timeBtwAttack;
    public float throwUpForce = 20f;
    public float yVelocityBeforeLand;
    public PlayerAttributes playerAttributes = new PlayerAttributes();
    public Dictionary<string, float> tagAndDamage;

    public float playerXp;
    public int tempPlayerLevel = 1;
    public float damageDealtInSecond = 0f;
    public float damageDealtTotal = 0f;
    private float dpsTime = 0f;
    private float updateAllAttacksCountdown = .5f;
    public float updateAllAttacksCooldown = .5f;
    public float dps = 0f;
    public double mDps = 0f;


    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        originalGravityScale = rb.gravityScale;
        TurnWingShooter(false);
        if (UndestructableGameManager.instance.qntRerolls > 0)
        {
            IncreaseRerollsQnt(UndestructableGameManager.instance.qntRerolls);

        }

    }
    private void FixedUpdate()
    {
        DpsCounter();
        berserkTimeCountdown -= Time.deltaTime;
    }
    private void LateUpdate()
    {
        //anim.SetBool("isTooHigh", transform.position.y >= maxAltitude);
        UpdateAllAttacksDamages();
        criticalFactor = GetCriticalFactor();
        isCritical = criticalFactor > 0 ? (byte)1:(byte)0;
    }
    void Start()
    {
        if (!Game_Manager.instance.gameHasBeenLoaded)
        {
            playerAttributes = new PlayerAttributes();
            UpdateSwordSpriteRenderer();
        }
        //maxAltitude += playerAttributes.jumpForce * 3f;
        defense = playerAttributes.extraDefense;
        evasionChance = playerAttributes.extraEvasion;
        criticalChance += playerAttributes.extraCriticalChance;
        IncreaseCritDamage(playerAttributes.ExtraCriticalDamage * 100);
        IncreaseCritDamage(playerAttributes.permanentCritDmgValue);


        IncreaseBerserkTime(playerAttributes.extraBerserkTime - PlayerAttributes.BaseBerserkTime);
        IncreaseBerserkTime(playerAttributes.permanentBerserkTimeValue);

        IncreaseBaseDamage(DataManager.instance._playerAttributes.permanentDmgValue);

        IncreaseXpMultiplier(playerAttributes.extraXpMultiplier);
        IncreaseXpMultiplier(playerAttributes.permanentXpMultiplierValue);

        //xpMultiplier += playerAttributes.extraXpMultiplier;
        xpByTimeFactor += playerAttributes.ExtraXpByTime;
        goldenCardAttractor = playerAttributes.ExtraGoldenCardAttractor;
        IncreaseRerollsQnt(playerAttributes.ExtraReroll);
        IncreaseRerollsQnt(playerAttributes.permanentRerollsValue);
        if (!Game_Manager.instance.isTutorial)
        {
        IncreaseHealthMultiplier(playerAttributes.permanentHealthMultiplier);

        }
        //flyForce = PlayerAttributes.BaseJumpForce + playerAttributes.jumpForce / PlayerAttributes.BaseJumpForce;
        flyForce = playerAttributes.JumpForce;
        Game_Manager.instance.playerCurrentHp = playerAttributes.Health;
        InvokeRepeating("UpdateAllAttacksDamages", 0f, 10f);

        EnableIsBorning();
        Invoke("DisableIsBorning", 3f);
        InitCardsBonus();

    }

    private void InitCardsBonus()
    {
        takenCardsBonus += UndestructableGameManager.instance.qntExtraCardsAtTheStart;
        CardUIAnimation.instance.qntCardsText.text = "x" + (takenCardsBonus + 1).ToString();
    }


    #region Update Attack Functions
    public void UpdateAllAttacksDamages()
    {
        updateAllAttacksCountdown -= Time.deltaTime;
        if (updateAllAttacksCountdown < 0)
        {
            updateAllAttacksCountdown = updateAllAttacksCooldown;
            UpdateSwordAttackDamage();
            UpdateSwordSlashDamage();
            UpdateSpikesAttackDamage();
            UpdateBulletAttackDamage();
            UpdateLightningBoltAttackDamage();
            UpdateExplosionAttackDamage();
            UpdateFuryDamage();
            UpdateLaserAttackDamage();
            UpdateLaserSkillAttackDamage();
            UpdateShockWaveAttackDamage();
            UpdateShurikenAttackDamage();
            UpdateShurikenUltAttackDamage();
            UpdateBloodAttackDamage();
            UpdateBleedAttackDamage();
            UpdateVampireWeaponAttackDamage();


            UpdateAttacksDictionary();
        }
    }

    public void UpdateSwordAttackDamage()
    {
        swordAttackDmg = (GetPlayerBaseDmg() + furyDamage) * GetSwordDmgPercentage() * IsDoubleDamage();

    }
    public float UpdateSwordSlashDamage()
    {
        float swordUltPercentage = swordUlt ? (swordHitCount * swordHitCountFactor) : 0;
        return swordSlashDmg = swordAttackDmg*(3 + swordUltPercentage);
    }
    public void UpdateSpikesAttackDamage()
    {
        spikesAttackDamage = (GetPlayerBaseDmg() + furyDamage) * GetSpikesDmgPercentage() * IsDoubleDamage();
    }
    public void UpdateBleedAttackDamage()
    {
        bleedDamage = ((GetPlayerBaseDmg() + furyDamage) / 30) * GetBleedingDmgPercentage() * IsDoubleDamage();
    }
    public void UpdateBulletAttackDamage()
    {
        infernoWingsAttackDmg = (GetPlayerBaseDmg() + furyDamage) * GetInfernoWingsDmgPercentage() * IsDoubleDamage();
    }
    public void UpdateLightningBoltAttackDamage()
    {
        lightningBoltAttackDmg = (GetPlayerBaseDmg() + furyDamage) * GetLightningBoltDmgPercentage() * IsDoubleDamage();
    }
    public void UpdateExplosionAttackDamage()
    {
        explosionAttackDmg = (GetPlayerBaseDmg() + furyDamage) * explosionDamageMultiplier * GetExplosionDmgPercentage() * IsDoubleDamage();
    }
    public void UpdateShockWaveAttackDamage()
    {
        shockWaveAttackDamage = (GetPlayerBaseDmg() + playerAttributes.KnockbackForce + furyDamage) * GetQuakeDmgPercentage() * IsDoubleDamage();
    }
    public void UpdateShurikenAttackDamage()
    {
        pentagramAttackDamage = (GetPlayerBaseDmg() + furyDamage) * GetPentagramDmgPercentage() * IsDoubleDamage();
    }
    public void UpdateShurikenUltAttackDamage()
    {
        pentagramUltAttackDamage = (GetPlayerBaseDmg() + furyDamage) * GetPentagramDmgPercentage()*3 * IsDoubleDamage();
    }
    public void UpdateLaserAttackDamage()
    {
        laserAttackDamage = (GetPlayerBaseDmg() + furyDamage) * (GetLaserBeamDmgPercentage() /2) * IsDoubleDamage();
    }
    public void UpdateLaserSkillAttackDamage()
    {
        laserSkillAttackDamage = (GetPlayerBaseDmg() + furyDamage) * (GetLaserBeamDmgPercentage()) * IsDoubleDamage();
    }
    public void UpdateBloodAttackDamage()
    {
        bloodAttackDamage = (GetPlayerBaseDmg() + furyDamage) * (bloodAttackDamageMultiplier) * IsDoubleDamage();
    }
    public void UpdateVampireWeaponAttackDamage()
    {
        vampireWeaponAttackDamage = (GetPlayerBaseDmg() + furyDamage) * (((PercentageOfHealthLost() + 0.04f) * 300) + vampireWeaponAttackDamageMultiplier) * IsDoubleDamage();
    }
    public void UpdateFuryDamage()
    {
        if (GetFuryDmgPercentage() > 0)
            furyDamage = GetFuryDamage();
    }


    void UpdateAttacksDictionary()
    {
        tagAndDamage = new Dictionary<string, float>();

        tagAndDamage.Add("PlayerSword", swordAttackDmg);
        tagAndDamage.Add("SwordSlash", swordSlashDmg);
        tagAndDamage.Add("PlayerBullet", infernoWingsAttackDmg);
        tagAndDamage.Add("PlayerExplosion", explosionAttackDmg);
        tagAndDamage.Add("LightningBolt", lightningBoltAttackDmg);
        tagAndDamage.Add("PlayerSpikes", spikesAttackDamage);
        tagAndDamage.Add("PlayerMissile", explosionAttackDmg);
        tagAndDamage.Add("LaserBeam", laserAttackDamage);
        tagAndDamage.Add("LaserSkill", laserSkillAttackDamage);
        tagAndDamage.Add("ShockWave", shockWaveAttackDamage);
        tagAndDamage.Add("Shuriken", pentagramAttackDamage);
        tagAndDamage.Add("ShurikenUlt", pentagramUltAttackDamage);
        tagAndDamage.Add("BloodWeapon", bloodAttackDamage);
        tagAndDamage.Add("Bleed", bleedDamage);
        tagAndDamage.Add("VampireWeapon", vampireWeaponAttackDamage);
        tagAndDamage.Add("Player", swordAttackDmg);
    }



    public void IncreaseBaseDamage(float percentageToIncrease)
    {
        aditionalAttackDmg += percentageToIncrease / 100;
    }
    public void IncreaseCritDamage(float percentageToIncrease)
    {
        criticalDamage += percentageToIncrease / 100;
    }
    public void IncreaseXpMultiplier(float valueToIncrease)
    {
        xpMultiplier += valueToIncrease;
    }
    public void IncreaseBerserkTime(float valueToIncrease)
    {
        berserkTime += valueToIncrease;
    }
    public void IncreaseRerollsQnt(float valueToIncrease)
    {
        rerollQnt += (int)valueToIncrease;
    }
    public void IncreaseHealthMultiplier(float valueToIncrease)
    {
        healthMultiplier += valueToIncrease;
        LifeBarManager.instance.inicialHp = playerAttributes.Health;
        LifeBarManager.instance.UpdateLifeBar(false);
        PlayerManager.instance.HealPlayer(100);
    }

    public void IncreaseLightningBoltDamage(float percentageToIncrease)
    {
        lightningBoltAttackDmgMultiplier += percentageToIncrease / 100;
    }

    public void IncreaseSwordDamage(float percentageToIncrease)
    {
        swordDamageMultiplier += percentageToIncrease / 100;
    }
    public void UpdateSwordSpriteRenderer()
    {
        swordCableSpriteRenderer.transform.localScale = Vector3.one;
        float newSize = playerAttributes.SwordRange / 250;
        newSize = newSize > 0.9f ? 0.9f : newSize;
        swordCableSpriteRenderer.transform.localScale += new Vector3(newSize, newSize, 0f);

        swordBladeSpriteRenderer.transform.localScale = Vector3.one;
        newSize = playerAttributes.SwordRange / 250;
        swordBladeSpriteRenderer.transform.localScale += new Vector3(newSize / 3, newSize, 0f);
    }

    public float GetPlayerBaseDmg()
    {
        return Mathf.Round((playerAttributes.AttackDamage * aditionalAttackDmg) + (playerAttributes.AttackDamagePerLevel * tempPlayerLevel)) * (Random.Range(0.8f, 1.2f) + AerialAttackDamage() + GetBerserkPercentage() + GetWebPercentage() + GetMightySkillPercentage());// + (UndestructableGameManager.instance.matchSpeed - 1));
    }
    public float GetFuryDamage()
    {

        return GetPlayerBaseDmg() * PercentageOfHealthLost() * furyDamageFactor;
    }
    public float GetFuryDmgPercentage()
    {
        return furyDamageFactor;
    }
    public float GetLightningBoltDmgPercentage()
    {
        return 10 + (lightningBoltAttackDmgMultiplier + DataManager.instance._playerAttributes.permanentLightningBoltDmgValue / 100);
    }

    public float GetLaserBeamDmgPercentage()
    {
        return 6 + (laserAttackDamageMultiplier + DataManager.instance._playerAttributes.permanentLaserBeamDmgValue / 100);
    }

    public float GetQuakeDmgPercentage()
    {
        return (shockWaveDamageMultiplier + DataManager.instance._playerAttributes.permanentQuakeDmgValue / 100);
    }

    public float GetExplosionDmgPercentage()
    {
        return 3 + ((explosionAttackDmgMultiplier + DataManager.instance._playerAttributes.permanentExplosionDmgValue / 100) );
    }
    public float GetPentagramDmgPercentage()
    {
        return (pentagramDamageMultiplier + DataManager.instance._playerAttributes.permanentPentagramDmgValue / 100);
    }
    

    public float GetSwordDmgPercentage()
    {
        
        return (swordDamageMultiplier +(DataManager.instance._playerAttributes.permanentSwordDmgValue / 100));
    }

    public float GetInfernoWingsDmgPercentage()
    {
        return (infernoWingsAttackDmgMultiplier + DataManager.instance._playerAttributes.permanentInfernoWingsDmgValue / 100);
    }

    public float GetBleedingDmgPercentage()
    {
        return (bleedDamageMultiplier + DataManager.instance._playerAttributes.permanentBleedingDmgValue / 100);
    }
    public float GetSpikesDmgPercentage()
    {
        return (spikesAttackDamageMultiplier + DataManager.instance._playerAttributes.permanentCrystalSpineDmgValue / 100);
    }


    public float AerialAttackDamage()
    {
        if (aerialAttackFactor > 0 && transform.position.y > 0)
            return (aerialAttackFactor * transform.position.y);
        //return (Mathf.Abs(transform.position.y)*GetPlayerBaseDmg())/100 * aerialAttackFactor;
        else
            return 0;
    }
    public float GetBerserkPercentage()
    {
        if (isBerserkMode)
        {
            return berserkDamage + PlayerManager.instance.playerAttributes.ExtraBerserkWrathfulPerLevel/100;
        }
        return 0f;
    }

    public float GetWebPercentage()
    {
        return webDmgMultiplier;
    }
    public float GetMightySkillPercentage()
    {
        return mightySkillDamageMultiplier;
    }

    public float GetCriticalFactor()
    {
        if (Random.value < criticalChance)
            return criticalDamage;

        return 0;
    }
    public int IsDoubleDamage()
    {
        if (doubleDamageChance > 0)
        {
            if (Random.value < doubleDamageChance)
                return 2;
        }

        return 1;
    }

    public void DpsCounter()
    {
        dpsTime += Time.deltaTime;
        if (dpsTime >= 1f)
        {
            dpsTime = 0;
            damageDealtTotal += dps;
            mDps = damageDealtTotal / (Game_Manager.instance.elapsedTime + 1);
            CalculateAndDisplayDPS();
            ResetDpsCounters();
        }
    }
    public void CalculateAndDisplayDPS()
    {
        // Calcula o DPS
        dps = damageDealtInSecond;// / dpsTime;

    }
    private void ResetDpsCounters()
    {
        damageDealtScore += damageDealtInSecond / 1000000;
        damageDealtInSecond = 0f;
        dpsTime = 0f;
    }
    #endregion
    public void IncreaseReceiveDamageCooldown(float valueToIncrease)
    {
        if (!Game_Manager.IsFirstPlay() && !Game_Manager.instance.isTutorial)
        {
            if (!isBerserkMode)
            {
                receiveDmgCooldown += valueToIncrease;
                LifeBarManager.instance.UpdateInvulnerableBar(true);

            }

        }
    }

    public void TurnWingShooter(bool enable)
    {
        bulletMaxCoolDown = BulletMaxCooldown;
        bulletMinCoolDown = BulletMinCooldown;
        foreach (GameObject wingShooter in wingShooters)
        {
            wingShooter.SetActive(enable);
        }
    }

    public void TurnBloodWeapon()
    {
        GameObject bloodWeapon = BloodWeaponPool.instance.GetPooledBloodWeapon();
        if (bloodWeapon != null)
        {
            bloodWeapon.SetActive(true);

        }
    }
    public bool IsGoingUp()
    {
        return rb.velocity.y > 0;
    }
    public bool IsMovingBack()
    {
        if (isFacingRight)
        {
            if (PlayerController.instance.moveInputHorizontal > 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        else
        {
            if (PlayerController.instance.moveInputHorizontal > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public void CastLucky()
    {
        int qntRerolls = 3;
        int qntCards = 1;
        for (int i = 0; i < qntRerolls; i++)
        {
            if (Random.value <= playerAttributes.Lucky)
            {
                IncreaseRerollsQnt(1);
            }
        }
        for (int i = 0; i < qntCards; i++)
        {
            if (Random.value <= playerAttributes.Lucky)
            {
                Game_Manager.instance.InstantiateXCardPrefab(1, 0.1f);
            }
        }
    }
    public bool DrinkBlood(float value)
    {
        if ((Game_Manager.instance.playerCurrentHp + value) < playerAttributes.Health && !isBerserkMode)
        {
            Game_Manager.instance.playerCurrentHp += value;
            LifeBarManager.instance.UpdateLifeBar(false);
            return true;
        }
        return false;
    }

    public float PercentageOfHealthLost()
    {
        float hpAtual = Game_Manager.instance.playerCurrentHp;
        float hpTotal = (playerAttributes.Health);
        return (hpTotal - hpAtual) / hpTotal;
    }
    public float PercentageOfHealthLeft()
    {
        float hpAtual = Game_Manager.instance.playerCurrentHp;
        float hpTotal = playerAttributes.Health;

        // Retorna a porcentagem de vida restante (entre 0 e 1)
        return hpAtual / hpTotal;
    }
    public void EnableIsBorning()
    {
        isBorning = true;
        anim.SetBool("isBorning", true);
    }
    public void DisableIsBorning()
    {
        isBorning = false;
        anim.SetBool("isBorning", false);
    }
    public int GetXpMultiplier()
    {
       // Debug.Log("xpByTime: " + GetXpByTime());
        return ((int)xpMultiplier + GetXpByTime());// * (1 + Game_Manager.instance.rageLevel);
    }
    public int GetSoulReward()
    {
        return Mathf.RoundToInt(tempPlayerLevel * (1 + DataManager.instance._playerAttributes.soulsPerLevel)
            + (Game_Manager.instance.enemyKilled/1000 * DataManager.instance._playerAttributes.soulsPerEnemy)
            +(timeAliveScore/60 * DataManager.instance._playerAttributes.soulsPerTime) 
            //+(timeAliveScore/60 * DataManager.instance._playerAttributes.questTimeAliveObjective)
            +((float)damageToBossScore * DataManager.instance._playerAttributes.soulsPerDmgBoss)
            
            
            
            
            );
    }
    public int GetXpByTime()
    {
        return (int)(xpByTimeFactor * ((Game_Manager.instance.elapsedTime / 60) * UndestructableGameManager.instance.matchSpeed));
    }
    public static float GetTimeAlive()
    {
        return Game_Manager.instance.elapsedTime * UndestructableGameManager.instance.matchSpeed;
    }
    public void HealPlayer(float percentageToRegen)
    {
        float currentHp = Game_Manager.instance.playerCurrentHp;
        float hpToRegen = PlayerManager.instance.playerAttributes.Health * percentageToRegen / 100;
        Debug.Log("Game_Manager.instance.playerHp: " + Game_Manager.instance.playerCurrentHp);
        Debug.Log("_playerAttributes.Health: " + PlayerManager.instance.playerAttributes.Health);
        if (currentHp > PlayerManager.instance.playerAttributes.Health * (1f - percentageToRegen / 100))
            Game_Manager.instance.playerCurrentHp = PlayerManager.instance.playerAttributes.Health;
        else
            Game_Manager.instance.playerCurrentHp += hpToRegen;

        LifeBarManager.instance.UpdateLifeBar(false);
        PlayerManager.instance.UpdateFuryDamage();
    }
    public void TakeDamageFunction(float enemyDamage)
    {
        bool evaded = PlayerController.instance.Evade() && barrier <= 0;
        float dmgToTake = (enemyDamage - (enemyDamage * defense));
        dmgToTake = (dmgToTake > playerAttributes.Health && GetTimeAlive() < 1200) ? (playerAttributes.Health * 95 / 100) : dmgToTake;
        IncreaseReceiveDamageCooldown(aditionalReceiveDmgCooldown);
        if (evaded)
        {
            Vector2 popupPosition = new Vector2(Game_Manager.instance.player.transform.position.x - 20, Game_Manager.instance.player.transform.position.y + 20);
            GameObject evadedPopup = Instantiate(Game_Manager.instance.evadedPopupObj, popupPosition, Quaternion.Euler(0, 0, 0));
            evadedPopup.SetActive(true);
        }
        else if (barrier <= 0 )
        {
            CardSkillFunctions.instance.RechargeBarrier(dmgToTake);
            OldSoundManager.PlaySound(OldSoundManager.Sound.PlayerGetHit, OldSoundManager.Volume.EffectVolume, transform.position);
            Game_Manager.instance.playerCurrentHp -= dmgToTake;
            UpdateFuryDamage();
            LifeBarManager.instance.UpdateLifeBar(true);
            if (PlayerEffectManager.instance.barrierStack.Count > barrier)
            {
                PlayerEffectManager.instance.RemoveBarrier();

            }
        }
        else
        {
            barrier--;
            PlayerEffectManager.instance.RemoveBarrier();
            LifeBarManager.instance.UpdateBarrierBar(-1);
            //ExtraInfoManager.instance.UpdateGuardianAngelText();
        }
        //GAMBIARRA
       
        if (!Game_Manager.instance.isPaused)
        {
            StartCoroutine(StopTime());

        }
    }
    private IEnumerator StopTime()
    {
        anim.SetBool("isTakingDamage", true);
        anim.StopPlayback();
        anim.Play("TakeDamage");
        if (Time.timeScale > 0.05f)
        {
            Time.timeScale = 0.05f; // pausa o tempo

        }

        yield return new WaitForSecondsRealtime(0.6f); // espera pelo tempo de pausa
        anim.Play("Idle");
        anim.SetBool("isTakingDamage", false);


        if (!Game_Manager.instance.isPaused)
            Time.timeScale = 1f; // volta o tempo ao normal
    }

}
