using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GrowFromToPointer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 defaultScale;
    public Vector2 fromScale;
    public Vector2 toScale;
    void Start()
    {
        defaultScale = gameObject.transform.localScale;
        gameObject.transform.localScale = fromScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        LeanTween.scale(gameObject, toScale, 0.1f).setEaseInOutSine().setIgnoreTimeScale(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        LeanTween.scale(gameObject, fromScale, 0.1f).setEaseInOutSine().setIgnoreTimeScale(true);
    }
    private void OnDisable() {
        LeanTween.scale(gameObject, defaultScale, 0.1f).setEaseInOutSine().setIgnoreTimeScale(true);
    }
}
