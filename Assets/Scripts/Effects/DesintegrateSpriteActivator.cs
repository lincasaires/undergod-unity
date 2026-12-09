using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesintegrateSpriteActivator : MonoBehaviour
{
    private Material material;
    private int dissolveAmountID = Shader.PropertyToID("_DissolveAmount");
    public float inicialDissolveAmount = .5f;
    public float dissolveTime = .7f;
    private float maxActiveTime = 1.5f;
    private float activeTime = 0;
    private void Awake()
    {
        material = GetComponent<SpriteRenderer>().material;
        maxActiveTime = dissolveTime + 0.1f;
        //inicialDissolveAmount = material.GetFloat(dissolveAmountID);
    }
    private void LateUpdate()
    {
        activeTime += Time.deltaTime;
        if (activeTime > maxActiveTime)
        {
            DisableThis();
        }
    }
    private void OnEnable()
    {
        LeanTween.cancel(gameObject);
        material = GetComponent<SpriteRenderer>().material;
        LeanTween.value(gameObject, OnLeanUpdate, inicialDissolveAmount, 1, dissolveTime).setOnComplete(DisableThis);
    }

    void OnLeanUpdate(float value)
    {
        material.SetFloat(dissolveAmountID, value);
        transform.localScale /= 1.01f;
    }
    void DisableThis()
    {

        material.SetFloat(dissolveAmountID, inicialDissolveAmount);
        activeTime = 0;
        gameObject.SetActive(false);

    }


}
