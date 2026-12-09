using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class BulletActivator : MonoBehaviour
{
    public ParticleSystem bodyPs;
    public ParticleSystem smokePs;
    public ParticleSystem explodePs;
    private int hitsLeft;
    EnemySimulationWorld world;
    public GameObject collider;

    private void Start()
    {
        
         world = EnemySimulationWorld.Instance;
    }
    private void OnEnable()
    {
        collider.SetActive(true);
        hitsLeft = PlayerManager.instance.numOfExtraBulletHit;
    }
    private void LateUpdate()
    {
        float distanceFromPlayer = Vector2.Distance(transform.position, PlayerManager.instance.transform.position);
        if (Mathf.Abs(distanceFromPlayer) > 300f)
        {
            gameObject.SetActive(false);
        }
    }
    public void CustomOnTriggerEnemy(int id)
    {

        DealHit(id);
        if (hitsLeft != 0)
        {
            hitsLeft--;
        }
        else
        {
            collider.SetActive(false);
            smokePs.Stop();
            bodyPs.Stop();
            bodyPs.Clear();
            explodePs.Play();
            //OldSoundManager.PlaySound(OldSoundManager.Sound.BulletExplode, OldSoundManager.Volume.EffectVolume, transform.position);
            SoundManager.Play(SoundId.BulletHit, transform.position);

            StartCoroutine(WaitForParticleSystemStop());

        }
    }

    private void DealHit(int id)
    {
        float2 pos = world.positions[id];

        world.RegisterCircle(
            pos,
            0.1f, // raio mínimo só pra acertar ele
            PlayerManager.instance.infernoWingsAttackDmg,
            Game_Manager.instance.playerPos

        );
    }

    private IEnumerator WaitForParticleSystemStop()
    {
        while (explodePs.isPlaying)
        {
            yield return null;
        }
        gameObject.SetActive(false);
    }



}
