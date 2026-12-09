using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrowFromTo : MonoBehaviour
{
    private Vector3 defaultScale;
    public Vector2 fromScale;
    public Vector2 toScale;
    public float delay = 0f;
    public float scaleTransitionTime = 0.5f;
    public float descaleTransitionTime = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
        defaultScale = gameObject.transform.localScale;
        gameObject.transform.localScale = fromScale;
    }

    private void OnEnable() {       
        LeanTween.scale(gameObject, toScale, scaleTransitionTime).setEaseInOutSine().setIgnoreTimeScale(true).setDelay(delay);
    }


    private void OnDisable() {
        LeanTween.scale(gameObject, defaultScale, descaleTransitionTime).setEaseInOutSine().setIgnoreTimeScale(true);
    }
}
