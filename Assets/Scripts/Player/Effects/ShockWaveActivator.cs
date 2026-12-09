using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Mathematics;

public class ShockWaveActivator : MonoBehaviour
{
    [SerializeField] private float _shockWaveTime = .7f;
    [SerializeField] private float maxObjScale = 800f;
    private float inicialObjScale;
    public float shakeCameraIntensity = 2;
    public float shakeCameraDuration = 0.05f;
    public WeaponCircle bigColliderScript;
    public WeaponCircle smallColliderScript;
    private Material _material;

    private static int _waveDistanceFromCenter = Shader.PropertyToID("_WaveDistanceFromCenter");
    private void Awake()
    {
        _material = GetComponent<SpriteRenderer>().material;
        inicialObjScale = transform.localScale.x;

    }
    void OnEnable()
    {
        float2 pos = new float2(PlayerManager.instance.transform.position.x, PlayerManager.instance.transform.position.y);
        float knockForce = PlayerManager.instance.shockWaveKnockBackMultiplier + EnemySpawner.Instance.biggerEnemyIndexSelected;

        bigColliderScript.radius = PlayerManager.instance.shockWaveRadius * 2;
        smallColliderScript.radius = PlayerManager.instance.shockWaveRadius;
        EnemySimulationWorld.Instance.RegisterCircle(pos, PlayerManager.instance.shockWaveRadius, 0, knockForce);
        EnemySimulationWorld.Instance.RegisterCircle(pos, PlayerManager.instance.shockWaveRadius * 2, 0, knockForce / 2);
        bigColliderScript.gameObject.SetActive(true);
        smallColliderScript.gameObject.SetActive(true);

        CallShockWave();
        CalculateScale();
    }



    public void CallShockWave()
    {
        StartCoroutine(ShockWaveAction(-.1f, 1f));
    }
    private void CalculateScale()
    {
        // Calcula a proporção de quanto tempo passou em relação ao tempo total necessário
        float proporcaoTempo = Mathf.Clamp01(Game_Manager.instance.elapsedTime / (CameraManager.instance.finalOrthoSizeTime / UndestructableGameManager.instance.matchSpeed));

        // Interpola linearmente entre o tamanho inicial e o tamanho final com base na proporção de tempo
        float tamanhoAtual = Mathf.Lerp(inicialObjScale, maxObjScale, proporcaoTempo);

        transform.localScale = new Vector2(tamanhoAtual, tamanhoAtual);

    }

    public void IncreaseRadius()
    {

    }

    private IEnumerator ShockWaveAction(float startPos, float endPos)
    {
        _material.SetFloat(_waveDistanceFromCenter, startPos);
        float lerpedAmount = 0f;
        float elapsedTime = 0f;
        //if (CameraManager.instance._cinemachineBasicMultiChannelPerlin.m_AmplitudeGain == 0)
        //{
        CameraManager.instance.ShakeCamera(shakeCameraIntensity, shakeCameraDuration, false);

        //}
        while (elapsedTime < _shockWaveTime)
        {
            elapsedTime += Time.deltaTime;
            lerpedAmount = Mathf.Lerp(startPos, endPos, (elapsedTime / _shockWaveTime));
            _material.SetFloat(_waveDistanceFromCenter, lerpedAmount);
            //colliderScript.radius = lerpedAmount * 142;
            if (elapsedTime > _shockWaveTime / 3)
            {
                bigColliderScript.gameObject.SetActive(false);
                smallColliderScript.gameObject.SetActive(false);
            }
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
