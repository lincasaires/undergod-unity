using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;

public abstract class EnemyManager : MonoBehaviour
{
    public float xp = 1f;
    public SpriteRenderer render;
    [HideInInspector] public bool isVulnerable = true;
    [HideInInspector] public int bleedingFactor = 0;
    [Range(5f, 100f)]
    public int occupyingSpace = 1;

    [Range(0.05f, 50f)]
    [Tooltip("value*playerBaseHp")] public float minAttack = .1f;
    [Tooltip("value*playerBaseDamage")] public float minHealth = .9f;
    [Range(0.01f, 30f)]
    public float knockBackFacility = 3f;
    [Range(0.1f, 35f)]
    public float minSpeed = .1f;
    [HideInInspector] public bool isFrozen = false;

    public EnemyAttributes _attributes;

    public GameObject dieEffect;
    public float rotateToPlayerDistance = 10f;
    public float maxAnchorDistance = 1200f;

    public int id;






    private void Start()
    {
        if (render == null)
        {
            render = GetComponent<SpriteRenderer>();

            if (render == null)
            {
                render = GetComponentInChildren<SpriteRenderer>();
            }
        }
        knockBackFacility *= PlayerManager.instance.playerAttributes.KnockbackForce;
    }



    private void OnEnable()
    {
        _OnEnable();
    }
    public virtual void _OnEnable()
    {

    }
    public virtual void OnDie()
    {
        if (!PlayerManager.instance.isDead && !Game_Manager.instance.isLeavingToMainMenu)
        {

            PlayerManager.instance.playerXp += CalculateXp();
            PlayerController.instance.ManagePlayerLevel();
            Game_Manager.instance.enemyKilled++;
            Game_Manager.instance.cardPoints += CalculateCardPoints();
        }
        Game_Manager.instance.enemiesAlive--;

        bleedingFactor = 0;
    }

    public virtual void IncreaseBleedingFactor(int value)
    {
        bleedingFactor += value;
    }
    public void RespawnVisual(Vector2 pos)
    {
        transform.parent.position = pos;
        gameObject.SetActive(true);

    }
    public virtual void RotateToTarget()
    {
        if (EnemyGlobals.instance.targetToFollowPos.x > transform.position.x + rotateToPlayerDistance && transform.rotation.y != 0)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else if (EnemyGlobals.instance.targetToFollowPos.x < transform.position.x - rotateToPlayerDistance && transform.rotation.y == 0)
        {
            transform.rotation = Quaternion.Euler(0f, -180f, 0f);
        }
    }

    public virtual void PlayBossDieEffect()
    {

        _attributes.health = float.MaxValue;
        LeanTween.scale(gameObject, Vector2.zero, .2f).setEase(LeanTweenType.easeInOutBounce).setOnComplete(DisableObj);
        float qntSpawns = UndestructableGameManager.instance.isWebGL ? 3 : 20;

        for (int i = 0; i < qntSpawns; i++)
        {
            float bloodEffectMargin = Random.Range(-20, 20);
            Vector2 bloodEffectPos = new Vector2(transform.position.x + bloodEffectMargin, transform.position.y + bloodEffectMargin);
            ParticleSystem ps = Instantiate(dieEffect, bloodEffectPos, transform.rotation).GetComponent<ParticleSystem>();
            ps.Play();
            Destroy(ps.gameObject, ps.main.duration);
        }

    }




    public virtual bool IsClose()
    {
        if (Vector3.Distance(transform.position, Game_Manager.instance.player.transform.position) < 500)
        {
            return true;
        }
        return false;
    }



    public virtual float CalculateHealthValue()
    {
        //float baseHealth = minHealth * PlayerAttributes.BaseDamage;// * transform.localScale.x;

        //if (Game_Manager.instance.isMonsterRage)
        //{
        //    baseHealth *= 10 * Game_Manager.instance.rageLevel * Game_Manager.instance.rageLevel;
        //}

        //return baseHealth;
        return minHealth * PlayerAttributes.BaseDamage;
    }

    public virtual byte CalculateQntLives()
    {
        return (byte)UnityEngine.Random.Range(EnemyGlobals.instance.minLives, EnemyGlobals.instance.maxLives);
    }

    public virtual float GetMoveSpeed()
    {
        float baseSpeed = minSpeed * ((PlayerAttributes.BaseMoveSpeed)) / 10;
        //if (Game_Manager.instance.isMonsterRage)
        //{
        //    baseSpeed *= 2f * Game_Manager.instance.rageLevel;
        //}
        return baseSpeed;
    }

    public virtual float GetKnockbackFacility()
    {
        return knockBackFacility;
    }

    private float CalculateXp()
    {
        return xp * (PlayerManager.instance.GetXpMultiplier());// + 2);
    }
    private int CalculateCardPoints()
    {
        return (int)xp * (int)UndestructableGameManager.instance.matchSpeed;
    }

    private void DisableObj()
    {
        gameObject.SetActive(false);
    }


    public void BatchUpdate()
    {
        RotateToTarget();
    }


    public float GetEnemyDamage()
    {
        return minAttack * PlayerAttributes.BaseHealth + (Game_Manager.instance.playerCurrentHp * (PlayerManager.GetTimeAlive() / 4600));
        //return minAttack * PlayerAttributes.BaseHealth * (1 + Game_Manager.instance.rageLevel);
    }


    public void TakeDamageEffect(Vector2 hitPos, float damageToTake, byte isCriticalHit)
    {
        try
        {

            if (render.isVisible)
            {
            PlayHitAudio(isCriticalHit);
                PlayHitEffect(hitPos);
                CastDamagePopup(hitPos, ((int)damageToTake), isCriticalHit);

            }

            UpdatePlayerDmgScore(damageToTake);
            PlayerManager.instance.CalculateAndDisplayDPS();
            // _attributes.health -= damageToTake;
            // CheckDeath();
        }
        catch (System.NullReferenceException ex)
        {
            Debug.LogError($"NullReferenceException em TakeDamage: {ex.Message}\n{ex.StackTrace}");
        }
    }

    public void PlayHitAudio(byte isCriticalHit)
    {
        if (isCriticalHit == 1)
        {
            //damageToTake *= PlayerManager.instance.criticalDamage;
            SoundManager.Play(SoundId.EnemyCrit, transform.position);
            //OldSoundManager.PlaySound(OldSoundManager.Sound.EnemyGetCriticalHit, OldSoundManager.Volume.EffectVolume, transform.position);
        }
        else
        {
            SoundManager.Play(SoundId.EnemyHit, transform.position);
            //OldSoundManager.PlaySound(OldSoundManager.Sound.EnemyGetHit, OldSoundManager.Volume.EffectVolume, transform.position);
        }
    }

    public virtual void UpdatePlayerDmgScore(float damageToTake)
    {
        PlayerManager.instance.damageDealtInSecond += damageToTake;


    }
    public virtual void ReceiveHitKill()
    {


    }
    public virtual void SneezeBlood(Vector2 hitPos)
    {

        CastDieBloodEffect();
    }



    public virtual void Die()
    {
        CastDieBloodEffect();
        SoundManager.Play(SoundId.EnemyDie, transform.position);
        //OldSoundManager.PlaySound(OldSoundManager.Sound.EnemyDie, OldSoundManager.Volume.EffectVolume, transform.position);
        if (IsClose())
        {
            try
            {

                CardSkillFunctions.instance.CastExplosionOnChance(transform.position, PlayerManager.instance.deadEnemyCastExplosionChance, false);
                CardSkillFunctions.instance.CastShurikenOnChance(transform.position, PlayerManager.instance.deadEnemyCastPentagramChance);
                CardSkillFunctions.instance.CastLightningBoltOnChance(new Vector2(transform.position.x, 0f), PlayerManager.instance.deadEnemyCastLightningChance, false);
                PlayDesintegrateEffect();
            }
            catch (System.Exception)
            {

                throw;
            }
        }
        OnDie();
        gameObject.SetActive(false);

    }


    public virtual void PlayDesintegrateEffect()
    {


        GameObject desintegrateEffect = DesintegrateEffectPool.instance.GetPooledDesintegrateEffect();
        if (desintegrateEffect != null)
        {
            desintegrateEffect.GetComponent<SpriteRenderer>().sprite = render.sprite;
            desintegrateEffect.GetComponent<SpriteRenderer>().material = render.sharedMaterial;
            desintegrateEffect.transform.localScale = render.transform.lossyScale;
            desintegrateEffect.transform.position = transform.position;
            desintegrateEffect.transform.rotation = render.transform.rotation;
            desintegrateEffect.SetActive(true);

        }

    }



    public void CastDieBloodEffect()
    {
        GameObject dieEffect = DieEffectPool.instance.GetPooledDieEffect();
        if (dieEffect != null)
        {
            dieEffect.transform.position = transform.position;
            dieEffect.SetActive(true);
        }
        else
        {
            CastSoftDieBloodEffect();
        }
    }
    void CastSoftDieBloodEffect()
    {
        GameObject dieEffect = DieEffectPool.instance.GetPooledSoftDieEffect();
        if (dieEffect != null)
        {
            dieEffect.transform.position = transform.position;
            dieEffect.SetActive(true);
        }


    }



    void PlayHitEffect(Vector2 hitPos)
    {
        GameObject hitEffect = HitEffectPool.instance.GetPooledHitEffect();
        if (hitEffect != null)
        {
            hitEffect.transform.position = hitPos;
            hitEffect.SetActive(true);
        }
    }



    public void CastDamagePopup(Vector2 hitPos, int damage, byte isCriticalHit)
    {

        GameObject dmgPopup = DamagePopupPool.instance.GetPooledDamagePopup();
        if (dmgPopup != null)
        {
            TextMeshPro text = dmgPopup.transform.GetComponent<TextMeshPro>();
            dmgPopup.transform.position = hitPos;
            dmgPopup.SetActive(true);


            if (isCriticalHit == 1)
            {
                text.fontSize *= 1.2f;
                text.color = new Color32(242, 38, 19, 255);
                text.sortingOrder = 100;
            }
            text.SetText(damage.ToString("N0", new CultureInfo("de-DE")));
        }


    }
    public float GetCurrentHP()
    {
        float hp = EnemySimulationWorld.Instance.hp[id];
        return hp;
    }



}

public struct EnemyAttributes
{
    public float moveSpeed, damage, health;

    public EnemyAttributes(float speed, float dmg, float hp)
    {
        moveSpeed = speed + 5f;
        damage = dmg + 1f;
        health = hp + 10f;
    }
}

