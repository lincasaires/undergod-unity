using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrowMenu : MonoBehaviour
{
    private Vector3 defaultScale;
    public float desiredScale = 1f;
    public float delay = 0f;
    public float scaleTransitionTime = 0.5f;
    public float descaleTransitionTime = 0.5f;
    public bool ignoreTimeScale = true;
    public bool optimizeWebGL = false;
    // Start is called before the first frame update
    private void Awake()
    {
        
        if (UndestructableGameManager.instance.isWebGL && optimizeWebGL)
        {
            delay = 0;
            scaleTransitionTime = 0;
        }
    }
    void Start()
    {
        defaultScale = gameObject.transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable() {       
        LeanTween.scale(gameObject, new Vector3(desiredScale,desiredScale,desiredScale), scaleTransitionTime).setEaseInOutSine().setIgnoreTimeScale(ignoreTimeScale).setDelay(delay);
    }


    private void OnDisable() {
        LeanTween.scale(gameObject, defaultScale, descaleTransitionTime).setEaseInOutSine().setIgnoreTimeScale(ignoreTimeScale);
    }
}
