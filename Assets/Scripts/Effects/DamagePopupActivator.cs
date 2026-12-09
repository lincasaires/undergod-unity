using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DamagePopupActivator : MonoBehaviour
{
    //public float moveXSpeed = 0f;
    //public float moveYSpeed = 1f;
    public Vector3 moveVector;

    public float disappearTime = 1f;
    public float disappearSpeed = 5f;
    private float disappearTimeCountdown = 1f;

    private float defaultFontSize;
    private float inicialScale;
    private int xFactor;
    //private static int sortingOrder;

    private TextMeshPro textMeshPro;
    private Color defaultTextColor;
    private Color textMeshProColor;
    private void Awake() {
        int randomValue = Random.Range(0, 2);
        xFactor = (randomValue == 0) ? -1 : 1;
        textMeshPro = transform.GetComponent<TextMeshPro>();
        defaultTextColor = textMeshPro.color;
        defaultFontSize = textMeshPro.fontSize;
        moveVector = new Vector3(.7f * xFactor,2f) * 60f;
        
        inicialScale = transform.localScale.x;
    }
    private void OnEnable() {
        DamagePopupPool.instance.activeChilds++;
        textMeshPro.sortingOrder = 50;
        moveVector = new Vector3(.7f * xFactor,2f) * 60f;
        float newScale = inicialScale + ((CameraManager.instance._currentCamera.m_Lens.OrthographicSize - CameraManager.instance.GetMidOrthoSize()) / 100);
        transform.localScale = new Vector2(newScale, newScale);

    }
    private void OnDisable() {
        DamagePopupPool.instance.activeChilds--;
        ResetValues();
    }
    private void Update() {
        transform.position += moveVector*Time.deltaTime;
        moveVector -= moveVector * 8f * Time.deltaTime;
        
        IncreaSeDecreaseScale();
        MakeTextDisappear();
        
    }

    void ResetValues(){
        textMeshPro.color = defaultTextColor;
        textMeshProColor = defaultTextColor;
        disappearTimeCountdown = disappearTime;
        textMeshPro.fontSize = defaultFontSize;
        transform.localScale = Vector3.one;
    }
    void IncreaSeDecreaseScale(){
        if(disappearTimeCountdown > disappearTime * .5f){
            //float increaseScaleAmount = 1f;
            transform.localScale += Vector3.one * 1f * Time.deltaTime;
        }
        else{
            transform.localScale -= Vector3.one * 1f * Time.deltaTime;
        }
    }
    void MakeTextDisappear(){
        disappearTimeCountdown -= Time.deltaTime;
        if(disappearTimeCountdown <=0){
            textMeshProColor.a -= disappearSpeed*Time.deltaTime;
            textMeshPro.color = new Color(textMeshPro.color.r, textMeshPro.color.g, textMeshPro.color.b, textMeshProColor.a);
        }
        if(textMeshPro.color.a <=0){
            gameObject.SetActive(false);
        }
    }

    
}
