using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastShockWave : MonoBehaviour
{
    public static CastShockWave instance;
    public const float _radius = 75f; 
    public GameObject player;
   
   void Awake(){
        if (instance == null){
            instance = this;
        }
    }
    private void Start() {
        
    }

    public void Activate()
    {   

        ShockWave();

        

    }

    void ShockWave(){
        GameObject shockWave = ShockWavePool.instance.GetPooledShockWave();
            if(shockWave != null){
                shockWave.transform.position = Game_Manager.instance.player.transform.position;
                float radius = PlayerManager.instance.shockWaveRadius + CameraManager.instance._currentCamera.m_Lens.OrthographicSize - CameraManager.instance.inicialOrthoSize;
                //shockWave.GetComponent<CircleCollider2D>().radius = radius/shockWave.transform.lossyScale.x;//0.2f + PlayerManager.instance._playerAttributes.knockbackForce/3000;
                shockWave.SetActive(true);
                OldSoundManager.PlaySound(OldSoundManager.Sound.ShockWave, OldSoundManager.Volume.EffectVolume, shockWave.transform.position);
            }
    }


    
   
}
