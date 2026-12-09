using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrossSkillActivator : MonoBehaviour
{
    // Start is called before the first frame update
    public float toSize = 10;
    public Collider2D crossCollider;
    private float changeEnemiesTargetCountdown = .5f;
    private float collideCountdown = 0f;
    public float collideCooldown = 0.01f;

    //public AudioSource[] audioSources;
    private Vector3 sizeIncrementPerHit = new Vector3(0.1f, 0.1f, 0.1f);
    private void OnEnable()
    {
        collideCountdown = collideCooldown;
        //EnemyPoolManager.instance.ChangeAllEnemiesTarget(transform);
        transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject, new Vector2(toSize, toSize), 1f)
            .setEase(LeanTweenType.easeOutCubic);
        OldSoundManager.PlaySound(OldSoundManager.Sound.CrossSkill, OldSoundManager.Volume.EffectVolume, transform.position);
    }
    private void LateUpdate()
    {
        crossCollider.enabled = PlayerManager.instance.crossColliderEnabled;
        changeEnemiesTargetCountdown -= Time.deltaTime;
        collideCountdown -= Time.deltaTime;
        if (changeEnemiesTargetCountdown < 0)
        {
            changeEnemiesTargetCountdown = .5f;
            //EnemyPoolManager.instance.ChangeAllEnemiesTarget(transform);
            EnemyGlobals.instance.targetToFollow = transform;
        }

    }
    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.CompareTag("SwordSlash") && collideCountdown <= 0)
        {
            collideCountdown = collideCooldown;
            transform.localScale += sizeIncrementPerHit;
            SoundManager.Play(SoundId.CrossHit, transform.position);
            //PlayAudio();
            PlayHitEffect();
            CastSkillsOnChance();
        }
    }
    void CastSkillsOnChance()
    {
        int qntTries = PlayerManager.instance.crossUltimate ? 2 : 1;
        for (int i = 0; i < qntTries; i++)
        {
            CastLightningBolt(PlayerManager.instance.lightningOnHitCrossChance);
            CastExplosion(PlayerManager.instance.explosionOnHitCrossChance);
            CastObliterate(PlayerManager.instance.obliterateOnHitCrossChance);

        }
    }
    void CastLightningBolt(float chance)
    {
        Vector2 positionToCast = (Vector2)transform.position + Random.insideUnitCircle * PlayerManager.instance.crossRdnSkillsRadius;
        CardSkillFunctions.instance.CastLightningBoltOnChance(positionToCast, chance, true);
    }
    void CastExplosion(float chance)
    {
        Vector2 positionToCast = (Vector2)transform.position + Random.insideUnitCircle * PlayerManager.instance.crossRdnSkillsRadius;
        CardSkillFunctions.instance.CastExplosionOnChance(positionToCast, chance, true);
    }

    void CastObliterate(float chance)
    {
        Vector2 positionToCast = (Vector2)transform.position + Random.insideUnitCircle * PlayerManager.instance.crossRdnSkillsRadius;
        CardSkillFunctions.instance.CastObliterateSkillOnChance(transform.position, positionToCast, chance);
    }
    //void PlayAudio()
    //{
    //    foreach (AudioSource audio in audioSources)
    //    {
    //        if (!audio.isPlaying)
    //        {
    //            audio.time = 0.3f;
    //            audio.Play();
    //            return;

    //        }
    //    }
    //    ForceAudioPlay();
    //}
    //void ForceAudioPlay()
    //{
    //    AudioSource olderAudio = new();
    //    float olderAudioTime = 0;
    //    foreach (AudioSource audio in audioSources)
    //    {
    //        if (audio.isPlaying && (audio.time > olderAudioTime))
    //        {
    //            olderAudioTime = audio.time;
    //            olderAudio = audio;

    //        }
    //    }

    //    olderAudio.Play();



    //}
    void PlayHitEffect()
    {
        GameObject hitEffect = IronHitEffectPool.instance.GetPooledIronHitEffect();
        if (hitEffect != null)
        {
            hitEffect.transform.position = transform.position;
            hitEffect.SetActive(true);
        }
    }

    public void DisableCross()
    {
        changeEnemiesTargetCountdown = 999;
        collideCountdown = 999;
        LeanTween.scale(gameObject, Vector2.zero, 1f)
            .setEase(LeanTweenType.easeOutCubic).setOnComplete(DestroyCross);



    }
    private void DestroyCross()
    {
        //EnemyPoolManager.instance.ChangeAllEnemiesTarget(Game_Manager.instance.player.transform);
        EnemyGlobals.instance.targetToFollow = PlayerManager.instance.transform;
        Destroy(gameObject);
    }
    //private void OnDestroy()
    //{
    //    EnemyPoolManager.instance.ChangeAllEnemiesTarget(Game_Manager.instance.player.transform);

    //}


}
