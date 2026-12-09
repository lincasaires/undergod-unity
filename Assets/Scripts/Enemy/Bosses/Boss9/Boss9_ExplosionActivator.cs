using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss9_ExplosionActivator : MonoBehaviour
{
    public ParticleSystem sparksPs;
    public ParticleSystem glowPs;
    public ParticleSystem smokePs;

    private void OnEnable()
    {
        sparksPs.Play();   //TODO
        glowPs.Play();
        smokePs.Play();
        //OldSoundManager.PlaySound(OldSoundManager.Sound.EnemyExplode, OldSoundManager.Volume.EffectVolume, transform.position);
        SoundManager.Play(SoundId.Explosion, transform.position);
        GetComponent<CircleCollider2D>().enabled = true;
        GetComponent<CircleCollider2D>().radius = 15;
        StartCoroutine(WaitForParticleSystemStop());
        GetComponent<TurnOnOffCollider>().enabled = true;
    }

    private IEnumerator WaitForParticleSystemStop()
    {
        yield return new WaitForSeconds(0.5f);
        GetComponent<TurnOnOffCollider>().enabled = false;
        GetComponent<CircleCollider2D>().enabled = false;  //TODO
        while (smokePs.isPlaying)
        {
            yield return null;
        }
        Destroy(gameObject);
    }
}
