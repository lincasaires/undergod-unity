using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToolTip : MonoBehaviour
{
    public static ToolTip instance;
    public GameObject pivotObject;
    public TextMeshProUGUI headerField;
    public TextMeshProUGUI contentField;
    public LayoutElement layoutElement;
    private RectTransform rectTransform;
    private Camera canvasCamera;
    public int characterWrapLimit;

    // private void OnEnable() {
    //     UpdateToolTipPosition();
    // }
    private void Awake() {
        if(instance == null){
            instance = this;
        }
        rectTransform = GetComponent<RectTransform>();
        canvasCamera = GetComponentInParent<Canvas>().worldCamera;
    }

    private void Update(){
        if(Application.isEditor){
            UpdateLayoutElement();
        }
        UpdateToolTipPosition();
        
    }
    
    public void UpdateToolTipPosition(){
        Vector2 position = canvasCamera.ScreenToWorldPoint(Input.mousePosition);

       
        //bool mouseIsLeft = pivotObject.transform.position.x > Game_Manager.instance.mainCamera.ScreenToWorldPoint(Input.mousePosition).x;
        //bool mouseIsDown = pivotObject.transform.position.y > Game_Manager.instance.mainCamera.ScreenToWorldPoint(Input.mousePosition).y;
        bool mouseIsLeft = pivotObject.transform.position.x > canvasCamera.ScreenToWorldPoint(Input.mousePosition).x;
        bool mouseIsDown = pivotObject.transform.position.y > canvasCamera.ScreenToWorldPoint(Input.mousePosition).y;
        float x = 0f;
        float y = 0f;
        
        if (mouseIsLeft) //If mouse on left of screen move tooltip to right of cursor and vice vera
            {
                x = -0.5f;//-0.05f; 
            }
       
        else
                {
                    x = 1.2f; 
                }

       

        if (mouseIsDown) //If mouse on lower half of screen move tooltip above cursor and vice versa
                {
                    y = -0.25f; 
                }
            
        else
                {
                    y = 2.2f; 
                }

        rectTransform.pivot = new Vector2(x, y);
        transform.position = position;
    }

    public void SetText(string content, string header="")
    {
        if (string.IsNullOrEmpty(header))
        {
            headerField.gameObject.SetActive(false);
        }
        else
        {
            headerField.gameObject.SetActive(true);
            headerField.text = header;
        }
        contentField.text = content;
        UpdateLayoutElement();

    }

    private void UpdateLayoutElement()
    {
        int headerLength = headerField.text.Length;
        int contentLength = contentField.text.Length;

        layoutElement.enabled = (headerLength > characterWrapLimit || contentLength > characterWrapLimit);
    }
}
