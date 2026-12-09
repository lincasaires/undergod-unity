using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wings : MonoBehaviour
{

    public Transform parentTransform;



    void PlayWingSound()
    {
        if(Input.GetButton("Jump"))/*if(!Input.GetButtonUp("Jump"))*/
        OldSoundManager.PlaySound(OldSoundManager.Sound.PlayerDoubleJump, OldSoundManager.Volume.EffectVolume, Game_Manager.instance.player.transform.position);
    }
}
