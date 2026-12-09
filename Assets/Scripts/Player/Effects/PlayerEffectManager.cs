using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerEffectManager : MonoBehaviour
{
    public static PlayerEffectManager instance;
    [SerializeField] private ParticleSystem[] blinkDustPs;
    [HideInInspector]public static ParticleSystem[] blinkDustPsStatic;


    [SerializeField] private ParticleSystem doubleJumpDustPs;
    [HideInInspector]public static ParticleSystem doubleJumpDustPsStatic;

    public GameObject barrierPrefab;
    public Transform barrierParent;
    public float increaseBarrierFactor = 0.1f;
    public Stack<GameObject> barrierStack = new Stack<GameObject>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    void Start(){

        InitEffects();    
}

    void InitEffects()
    {
        foreach(ParticleSystem blinkPs in blinkDustPs)
        {
            blinkPs.Stop();
        }
        blinkDustPsStatic = blinkDustPs;

        doubleJumpDustPs.Stop();
        doubleJumpDustPsStatic = doubleJumpDustPs;
    }

    public void AddBarrier()
    {
        barrierStack.Push( Instantiate(barrierPrefab, barrierParent) );
        barrierStack.Peek().transform.localScale *= (1 + (barrierStack.Count * increaseBarrierFactor));
        DecreaseBarrierAlphaColor(barrierStack.Count * 10);
    }
    private void DecreaseBarrierAlphaColor(float percentageToDecrease)
    {
        SpriteRenderer spriteRenderer = barrierStack.Peek().GetComponent<SpriteRenderer>();
        Color currentColor = spriteRenderer.color;
        float newAlpha = currentColor.a - (currentColor.a * (percentageToDecrease/100));
        spriteRenderer.color = new Color(currentColor.r, currentColor.g, currentColor.b, newAlpha);
    }
    Material currentBarrierMaterial;
    public void RemoveBarrier()
    {
        GameObject barrier = barrierStack.Peek();
        currentBarrierMaterial = barrier.GetComponent<SpriteRenderer>().material;
        LeanTween.value(barrier, BarrierLeanUpdate, .5f, 1, .7f).setOnComplete(DisableBarrier);
    }
    private void BarrierLeanUpdate(float value)
    {
        int dissolveAmountID = Shader.PropertyToID("_DissolveAmount");
        currentBarrierMaterial.SetFloat(dissolveAmountID, value);
        //transform.localScale /= 1.01f;
    }

    private void DisableBarrier()
    {
        Destroy(barrierStack.Pop());
    }
    
}
