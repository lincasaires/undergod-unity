using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStaff : MonoBehaviour
{
    public static PlayerStaff instance;
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private GameObject missileShooter;
    [SerializeField] private ParticleSystem puffEffect;
    
    private void Awake() {
        if(instance == null){
            instance = this;
        }
    }
 
    

    public void CastMissile(){
        GameObject missile = MissilePool.instance.GetPooledMissile();
        if(missile != null){
            missile.GetComponent<MissileActivator>().isTeleGuided = true;
                puffEffect.Play();
                missile.transform.position = missileShooter.transform.position;
                //OldSoundManager.PlaySound(OldSoundManager.Sound.BulletLaunch, OldSoundManager.Volume.EffectVolume, missile.transform.position);
                
                missile.SetActive(true);             
        }
        else Debug.Log("missileIsNull");
        
    }
}
