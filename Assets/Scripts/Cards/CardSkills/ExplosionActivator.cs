using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionActivator : MonoBehaviour
{
    public ParticleSystem sparksPs;
    public ParticleSystem glowPs;
    public ParticleSystem smokePs;
    public GameObject collidersFather;
    public WeaponBase[] circleColliders;

    public float shakeCameraIntensity = 7;
    public float shakeCameraDuration = 0.05f;





    private void OnEnable()
    {
        InitParticlesDuration();
        sparksPs.Play();
        glowPs.Play();
        smokePs.Play();
        //OldSoundManager.PlaySound(OldSoundManager.Sound.EnemyExplode, OldSoundManager.Volume.EffectVolume, transform.position);
        SoundManager.Play(SoundId.Explosion, transform.position);

        CameraManager.instance.ShakeCamera(shakeCameraIntensity, shakeCameraDuration, false);
            collidersFather.SetActive(true);
        foreach (var circleCollider in circleColliders)
        {
            circleCollider.radius = PlayerManager.instance.explosionRadius;

        }
        StartCoroutine(WaitForParticleSystemStop());
        if (PlayerManager.instance.explosionUltActivated)
        {
            PlayerManager.instance.explosionDamageMultiplier += PlayerManager.instance.explosionDamageMultiplierFactor; ;
            PlayerManager.instance.UpdateExplosionAttackDamage();
        }
    }

    private void InitParticlesDuration()
    {
        UpdateParticleBurst(sparksPs, ExplosionPool.instance._sparksCount, ExplosionPool.instance._sparksCycleCount);

        UpdateParticleLifeTime(smokePs, ExplosionPool.instance._smokeMinLifeTime, ExplosionPool.instance._smokeMaxLifeTime);

    }
    void UpdateParticleBurst(ParticleSystem particleSystem, int qntParticles, int qntCycles)
    {
        ParticleSystem.Burst burst = particleSystem.emission.GetBurst(0);
        burst.cycleCount = qntCycles;

        ParticleSystem.MinMaxCurve count = burst.count;
        count.constant = qntParticles;

        burst.count = count;
        particleSystem.emission.SetBurst(0, burst);
    }
    void UpdateParticleLifeTime(ParticleSystem ps, float minValue, float maxValue)
    {
        ParticleSystem.MainModule psmain = ps.main;
        psmain.startLifetime = new ParticleSystem.MinMaxCurve(minValue, maxValue);
    }
    public void SetKnockbackOppositeToPlayer()
    {
        foreach (WeaponBase colliderObj in circleColliders)
        {
            colliderObj.customKnockBackOrigin = PlayerManager.instance.transform;
        }
    }
    public void SetKnockbackMultiplier(float value)
    {
        foreach (WeaponCircle colliderObj in circleColliders)
        {
            colliderObj.knockBackMultiplier = value;
        }
    }
    private IEnumerator WaitForParticleSystemStop()
    {
        // Armazena o raio inicial do collider
        float startRadius = circleColliders[0].radius;
        float timer = 0f;

        // Loop para reduzir o raio ao longo do tempo
        while (timer < PlayerManager.instance.explosionDuration)
        {
            // Calcula a porcentagem do tempo decorrido (0 a 1)
            float t = timer / PlayerManager.instance.explosionDuration;

            // Interpola linearmente do raio inicial para 0
            for (int i = 0; i < circleColliders.Length; i++)
            {
                circleColliders[i].radius = Mathf.Lerp(startRadius * (i + 1), 0f, t);

            }

            // Incrementa o temporizador com base no tempo do frame
            timer += Time.deltaTime;

            // Aguarda o próximo frame
            yield return null;
        }

        // Garante que o raio seja exatamente 0 no final
        foreach (var circleCollider in circleColliders)
        {
            circleCollider.radius = 0f;

        }

        // Desativa os componentes e o objeto como no código original
        collidersFather.SetActive(false);
        while (smokePs.isPlaying)
        {
            yield return null;
        }
        if (PlayerManager.instance.explosionUltActivated && PlayerManager.instance.explosionDamageMultiplier > 1)
        {
            PlayerManager.instance.explosionDamageMultiplier -= PlayerManager.instance.explosionDamageMultiplierFactor;
            PlayerManager.instance.UpdateExplosionAttackDamage();
        }
        gameObject.SetActive(false);
    }
}
