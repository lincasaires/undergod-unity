using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShakeOnTrigger : MonoBehaviour
{
    //public float shakeDelay = 0.3f;
    public float shakeIntensityPerCollision = .2f;
    public float shakeDuration = 0.05f;
    public bool enableShake = true;

    //float shakeCountdown = 0;
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (enableShake)
        {
            if ((Game_Manager.instance.enemyLayer.value & (1 << collider.gameObject.layer)) != 0)
            {
                CameraShaker();
            }
            //shakeCountdown = 0;
            CameraManager.instance.ShakeCamera(shakeIntensityPerCollision, shakeDuration, false);
        }
    }
    //private void FixedUpdate()
    //{
    //    shakeCountdown += Time.deltaTime;
    //}
    void LateUpdate()
    {
        if (numOfCollisions > 0)
            numOfCollisions -= Time.deltaTime * 10;
    }
    private float numOfCollisions;
    void CameraShaker()
    {
        if (numOfCollisions <= 20)
            numOfCollisions++;
        if (CameraManager.instance._cinemachineBasicMultiChannelPerlin.m_AmplitudeGain == 0)
        {
            CameraManager.instance.ShakeCamera(shakeIntensityPerCollision * numOfCollisions, shakeDuration, false);

        }
    }

    bool CanShake()
    {
        return (enableShake);// && (shakeCountdown < shakeDelay));
    }
}
