using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class ChangeColorPointAbove : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image image;
    private Color fromColor;
    public Color toColor;
    // Start is called before the first frame update
    void Start()
    {
        fromColor = image.color;
    }

  
    public void OnPointerEnter(PointerEventData eventData)
    {
        image.color = toColor;

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.color = fromColor;
    }

}
