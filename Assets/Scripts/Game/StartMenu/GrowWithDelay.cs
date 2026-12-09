using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrowWithDelay : MonoBehaviour
{
    public AudioSource openingMusic;
     public Vector3 initialScale;
     public float increaseScaleFactor = 1.2f;
     public float growTransitionTime = 0.1f;
     public float decreaseTransitionTime = 0.1f;
    public float[] timersToGrow;

    public bool ignoreTimeScale = true;

    
    private void Start() {
            //openingMusic.Play();
            foreach(float timer in timersToGrow){
                StartCoroutine(GrowCoroutine(timer + .53f));
            }
    }

    private IEnumerator GrowCoroutine(float delay)
    {
        
        
        while (openingMusic.time < delay) 
        {
            

            yield return null; 
        }

        GrowFunction();
    }


    private void GrowFunction(){
        LeanTween.scale(gameObject, initialScale*increaseScaleFactor, growTransitionTime).setEaseInOutSine().setIgnoreTimeScale(ignoreTimeScale).setOnComplete(Decrease);
        increaseScaleFactor -= (increaseScaleFactor -1)/timersToGrow.Length;
    }
    
    private void Decrease(){

        LeanTween.scale(gameObject, initialScale, decreaseTransitionTime).setEaseInOutSine().setIgnoreTimeScale(ignoreTimeScale);
    }
}
