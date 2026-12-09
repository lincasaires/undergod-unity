using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/LaserBeam")]
public class LaserBeam : Skill
{
    private GameObject soundObj;

    public override bool HoldActivate(GameObject player)
    {
        if(CanCast()){
            PlayerManager.instance.isLaserBeamActive = true;
            PlayerManager.instance.anim.SetBool("isCastingLaserBeam", true);
            PlayerManager.instance.anim.StopPlayback();
            PlayerManager.instance.anim.SetLayerWeight(1,0.5f);
            PlayerManager.instance.anim.Play("LaserBeam");
             soundObj = OldSoundManager.PlaySound(OldSoundManager.Sound.LaserBeam, OldSoundManager.Volume.EffectVolume, player.transform.position);
            CameraManager.instance.ShakeCamera(4f, this.GetActiveTime(), true);
        return true;
        }
        return false;
    }

    public override void WhileIsActive(GameObject player)
    {
        if (soundObj != null)
        {
            try
            {

                soundObj.transform.position = player.transform.position;
            }
            catch (System.Exception)
            {

                throw;
            }

        }
    }

    public override void BeginCooldown(GameObject player)
    {
        PlayerManager.instance.isLaserBeamActive = false;
        PlayerManager.instance.anim.SetBool("isCastingLaserBeam", false);
        if (soundObj != null){
            soundObj.GetComponent<AudioSource>().Stop();
            soundObj.SetActive(false);
        }
        PlayerManager.instance.anim.SetLayerWeight(1,0);
    }
    public override void ActivateEquipment()
    {
        PlayerManager.instance.laserEye.SetActive(true);
    }

    void FlipLayersWeight(){
        PlayerManager.instance.anim.SetLayerWeight(1,100);
        PlayerManager.instance.anim.SetLayerWeight(0,0);
    }
}
