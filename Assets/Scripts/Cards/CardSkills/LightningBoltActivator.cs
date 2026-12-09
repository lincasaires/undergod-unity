using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightningBoltActivator : MonoBehaviour
{
    //public ParticleSystem sparksPs;
    public float activeTime = .8f;//.3f;
    public GameObject capsuleCollider;
    private WeaponCapsule capsuleColliderScript;
    public float alternateKnockOriginCooldown = .5f;
    private float alternateKnockOriginCountdown = .5f;
    public LightningSide side;

    //public float colliderDuration = 1f;
    private void Awake()
    {
        capsuleColliderScript = capsuleCollider.GetComponent<WeaponCapsule>();
    }
    private void OnEnable() {

        transform.position = new Vector2(transform.position.x,PlayerManager.instance.transform.position.y - 220f);
        transform.GetChild(1).gameObject.SetActive(false);
        transform.GetChild(3).gameObject.SetActive(false);
        transform.GetChild(0).gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(true);
        transform.GetChild(3).gameObject.SetActive(true);
        Vector3 playSoundPos = new Vector2(transform.position.x, Game_Manager.instance.player.transform.position.y);
        //OldSoundManager.PlaySound(OldSoundManager.Sound.LightningBolt, OldSoundManager.Volume.EffectVolume, new Vector2(transform.position.x, Game_Manager.instance.player.transform.position.y));
        int randomIndex = Random.Range(0, 2); // gera 0 ou 1

        if (randomIndex == 0)
        {
            SoundManager.Play(SoundId.LightningBolt, playSoundPos);
        }
        else
        {
            SoundManager.Play(SoundId.LightningBolt2, playSoundPos);
        }


        capsuleCollider.SetActive(true);
        Invoke("Disable", activeTime);
    }
    private void Update()
    {
        transform.position = new Vector2(transform.position.x, PlayerManager.instance.transform.position.y - 220f);
        alternateKnockOriginCountdown -= Time.deltaTime;
        if (alternateKnockOriginCountdown <= 0)
        {
            AlternateKnockOriginOffset();
            alternateKnockOriginCountdown = alternateKnockOriginCooldown;
        }
    }

    private void AlternateKnockOriginOffset()
    {
        capsuleColliderScript.customKnockBackOriginOffset *= -1;
    }
    private void Disable(){
        capsuleCollider.SetActive(false);
        transform.GetChild(0).gameObject.SetActive(false);
     
        gameObject.SetActive(false);
    }

    
}
