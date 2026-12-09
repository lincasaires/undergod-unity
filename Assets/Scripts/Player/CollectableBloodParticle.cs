using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableBloodParticle : MonoBehaviour
{
    ParticleSystem ps;
    List<ParticleSystem.Particle> particles = new List<ParticleSystem.Particle>();

    public float absortionDelay = .5f;
    //public int bloodCollected = 0;
    float absortionCountdown;

    private void Start()
    {
        InitPs();
        absortionCountdown = absortionDelay;
    }
    private void FixedUpdate()
    {
        absortionCountdown -= Time.deltaTime;
    }

    private void OnParticleTrigger()
    {
        if (CanAbsorbBlood())
        {
            absortionCountdown = absortionDelay;
            PlayerManager.instance.catHead.GetComponent<Animator>().SetTrigger("DrinkBlood");

            //PlayerManager.instance.vampireGift.GetComponent<Animator>().SetBool("isDrinkingBlood", true);
            AbsorbBlood();
        }
    }
    bool CanAbsorbBlood()
    {

        return absortionCountdown <= 0;
    }

    void AbsorbBlood()
    {
        int triggeredParticles = ps.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, particles);

        for (int i = 0; i < triggeredParticles; i++)
        {

            ParticleSystem.Particle p = particles[i];
            p.remainingLifetime = 0.5f;
            if (!(PlayerManager.instance.DrinkBlood(PlayerManager.instance.bloodBathEffectivity * (PlayerManager.instance.PercentageOfHealthLost() + 0.0001f))))
            {
                if (!PlayerManager.instance.isBerserkMode)
                {
                    Game_Manager.instance.playerCurrentHp = PlayerManager.instance.playerAttributes.Health;

                }
                PlayerManager.instance.TurnBloodWeapon();
                if (BloodWeaponPool.instance.pooledBloodWeapon.Count > 0)
                {
                    IncreaseAllBloodWeaponSize();

                }
            }
            particles[i] = p;


        }
        LifeBarManager.instance.UpdateLifeBar(false);
        ps.SetTriggerParticles(ParticleSystemTriggerEventType.Enter, particles);
        PlayerManager.instance.vampireGift.GetComponent<Animator>().SetBool("isDrinkingBlood", false);
    }

    private void IncreaseRandomBloodWeaponSize()
    {
        GameObject randomBloodWeapon = BloodWeaponPool.instance.pooledBloodWeapon[Random.Range(0, BloodWeaponPool.instance.pooledBloodWeapon.Count - 1)];
        if (randomBloodWeapon.activeSelf)
        {
            BloodWeaponActivator randomBloodWeaponActivator = randomBloodWeapon.GetComponent<BloodWeaponActivator>();
            if (randomBloodWeapon.transform.localScale.x < randomBloodWeaponActivator.maxScale.x)
            {
                randomBloodWeaponActivator.ScaleObj(0.02f);

            }
        }
    }
    private void IncreaseAllBloodWeaponSize()
    {
        foreach (GameObject bloodWeapon in BloodWeaponPool.instance.pooledBloodWeapon)
        {

            if (bloodWeapon.activeSelf)
            {
                BloodWeaponActivator bloodWeaponActivator = bloodWeapon.GetComponent<BloodWeaponActivator>();
                if (bloodWeapon.transform.localScale.x < bloodWeaponActivator.maxScale.x)
                {
                    bloodWeaponActivator.ScaleObj(0.02f);

                }
            }
        }
    }

    void InitPs()
    {
        ps = GetComponent<ParticleSystem>();
        ps.trigger.AddCollider(PlayerManager.instance.bloodCollector.GetComponent<Collider2D>());

    }


}
