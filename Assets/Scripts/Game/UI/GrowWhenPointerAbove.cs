using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class GrowWhenPointerAbove : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 defaultScale;
    public float increaseScaleFactor = 1f;
    // Start is called before the first frame update
    void Start()
    {
        defaultScale = gameObject.transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        LeanTween.scale(gameObject, defaultScale*increaseScaleFactor, 0.1f).setEase(LeanTweenType.easeOutBack).setIgnoreTimeScale(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        LeanTween.scale(gameObject, defaultScale, 0.1f).setEaseInOutSine().setIgnoreTimeScale(true);
    }
    private void OnDisable() {
        LeanTween.scale(gameObject, defaultScale, 0.1f).setEaseInOutSine().setIgnoreTimeScale(true);
    }
}
