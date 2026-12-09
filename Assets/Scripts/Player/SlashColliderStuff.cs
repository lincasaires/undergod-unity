using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashColliderStuff : MonoBehaviour
{
[Header("Camera Stuff")]
[SerializeField]private float cameraShakeIntensity = .1f;
[SerializeField]private float cameraShakeDuration = .1f;
    //private ThrowPlayerUp throwPlayerUp;


//private LayerMask enemyLayer;
private float numOfCollisions;



    private void Start()
    {
       // throwPlayerUp = GetComponent<ThrowPlayerUp>();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if ((Game_Manager.instance.enemyLayer.value & (1 << collider.gameObject.layer)) != 0)
        {
            CameraShaker();
       

        }

    }

    void LateUpdate(){
        if(numOfCollisions > 0)
            numOfCollisions -= Time.deltaTime*10;
        //throwPlayerUp.enabled = Game_Manager.instance.player.transform.position.y +10 > PlayerController.instance.mousePos.y;
        
    }

    void CameraShaker(){
        if (numOfCollisions <= 20)
                numOfCollisions++;
           // if(CameraManager.instance._cinemachineBasicMultiChannelPerlin.m_AmplitudeGain == 0)
                CameraManager.instance.ShakeCamera((numOfCollisions + 5) / 4 + cameraShakeIntensity, cameraShakeDuration, false);
    }

    



    

    
}
