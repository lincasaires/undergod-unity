using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss2_Teleport : MonoBehaviour
{
    private Transform player;

    
    void Start()
    {
        player = Game_Manager.instance.player.transform;
       
    }

    
    private Vector3 teleportPosition = new Vector3();

    public void Teleport(){
        teleportPosition.x = player.position.x;
        teleportPosition.y = 170f;
        teleportPosition.z = 0f;
        GetComponent<Rigidbody2D>().gravityScale = 100;
        //SoundManager.PlaySound(SoundManager.Sound.PlayerBlink,SoundManager.Volume.EffectVolume, transform.position, true);
        OldSoundManager.Play2DSound(OldSoundManager.Sound.PlayerBlink,OldSoundManager.Volume.EffectVolume, true);
        transform.position = teleportPosition;
    }

}
