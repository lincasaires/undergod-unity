using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss5_Skill : MonoBehaviour
{
    [SerializeField] private float _shockWaveTime = .7f;
    [SerializeField] private float maxObjScale = 800f;
    private float inicialObjScale;
    public Material _material;

    private static int _waveDistanceFromCenter = Shader.PropertyToID("_WaveDistanceFromCenter");

    private void Awake()
    {
        _material = GetComponent<SpriteRenderer>().material;
        inicialObjScale = transform.localScale.x;

    }
    void OnEnable()
    {
        CallShockWave();
        //GetComponent<TurnOnOffCollider>().enabled = PlayerManager.instance.shockWaveMultiDamageEnabled;
        GetComponent<CircleCollider2D>().enabled = true;
    }
    private void CalculateScale()
    {
        // Calcula a proporção de quanto tempo passou em relação ao tempo total necessário
        float proporcaoTempo = Mathf.Clamp01(Game_Manager.instance.elapsedTime / (CameraManager.instance.finalOrthoSizeTime/ UndestructableGameManager.instance.matchSpeed));

        // Interpola linearmente entre o tamanho inicial e o tamanho final com base na proporção de tempo
        float tamanhoAtual = Mathf.Lerp(inicialObjScale, maxObjScale, proporcaoTempo);

        transform.localScale = new Vector2(tamanhoAtual, tamanhoAtual);

    }


    public void CallShockWave()
    {
        StartCoroutine(ShockWaveAction(-.1f, 1f));
    }

    private IEnumerator ShockWaveAction(float startPos, float endPos)
    {
        _material.SetFloat(_waveDistanceFromCenter, startPos);
        float lerpedAmount = 0f;
        float elapsedTime = 0f;
        while (elapsedTime < _shockWaveTime)
        {
            elapsedTime += Time.deltaTime;
            lerpedAmount = Mathf.Lerp(startPos, endPos, (elapsedTime / _shockWaveTime));
            _material.SetFloat(_waveDistanceFromCenter, lerpedAmount);
            yield return null;
        }
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
