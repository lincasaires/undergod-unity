using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShurikenStandingActivator : MonoBehaviour
{
    public static int qntEnabled = 0;
    public float spinSpeed = 200f;
    private Vector3 startingPos;


    private void OnEnable()
    {
        qntEnabled++;
        transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject, new Vector2(PlayerManager.instance.deadEnemyPentagramSize,PlayerManager.instance.deadEnemyPentagramSize), 1f)
            .setEase(LeanTweenType.easeOutCubic);

        startingPos = transform.position;
        
        LeanTween.scale(gameObject, Vector2.zero, 1f)
            .setEase(LeanTweenType.easeOutCubic).setDelay(PlayerManager.instance.deadEnemyPentagramDuration -1f).setOnComplete(DisableShuriken);
    }

    private void FixedUpdate()
    {
        transform.rotation = Quaternion.Euler(0, 0, Time.time * spinSpeed);
    }
    private void OnDisable() {
        qntEnabled--;
    }
    void DisableShuriken(){
        gameObject.SetActive(false);
    }
}
