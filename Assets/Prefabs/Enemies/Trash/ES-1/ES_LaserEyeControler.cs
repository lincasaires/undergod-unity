using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ES_LaserEyeControler : MonoBehaviour
{
    public EnemyManager enemyManager;
    public float laserBeamCooldown = 10f; // intervalo em segundos
    public float distanceFromPlayerToCastSkill1 = 100f; 
    private float laserBeamCountdown = 0f;

    private Animator animator;
    private GameObject laserSoundObj;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("O objeto não possui um componente Animator.");
        }

    }

    void Update()
    {
        laserBeamCountdown += Time.deltaTime;

        if (laserBeamCountdown >= laserBeamCooldown && enemyManager.render.isVisible)
        {
            laserBeamCountdown = 0f;
            CastLaserBeam();
        }
        if (laserSoundObj != null)
        {
            laserSoundObj.transform.position = transform.position;
        }
    }

    void CastLaserBeam()
    {
        //laserSoundObj = null;
        animator.SetTrigger("Attack1");
    }
    //void TurnOffLaserSoundEvent()
    //{
    //        Debug.Log("----Turn Laser off-----");
    //        Debug.Log("laserSoundObj is null: " + laserSoundObj == null);
    //    if (laserSoundObj != null)
    //    {
    //        laserSoundObj.GetComponent<AudioSource>().Stop();
    //        Debug.Log("Stoping audio");
    //        Debug.Log("Audio isPlaying: " + laserSoundObj.GetComponent<AudioSource>().isPlaying);
    //        laserSoundObj.SetActive(false);
    //        //laserSoundObj = null;

    //    }
    //}
    //void TurnOnLaserSoundEvent()
    //{
    //    //laserSoundObj =  SoundManager.Play2DSound(SoundManager.Sound.LaserBeam, SoundManager.Volume.EffectVolume, true);
    //    laserSoundObj = SoundManager.PlaySound(SoundManager.Sound.LaserBeam, SoundManager.Volume.EffectVolume,1.3f, transform.position, false);
    //    if(laserSoundObj != null)
    //    {
    //        Debug.Log("----Turn Laser on-----");
    //        laserSoundObj.SetActive(true);
    //        Debug.Log("laserSoundObj " + laserSoundObj);

    //    }
    //}
    //private void OnDisable()
    //{
    //    TurnOffLaserSoundEvent();
    //}

}
