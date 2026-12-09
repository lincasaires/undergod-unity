using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EvadedPopup : MonoBehaviour
{
    public Vector3 moveVector;

    private Vector3 originalScale;

    public float disappearTime = 1f;
    public float disappearSpeed = 5f;
    private float disappearTimeCountdown = 1f;

    //private float defaultFontSize;
    //private static int sortingOrder;

    private TextMeshPro textMeshPro;
    private Color defaultTextColor;
    private Color textMeshProColor;
    private void Awake()
    {
        //int randomValue = Random.Range(0, 2);
        originalScale = transform.localScale;
        textMeshPro = transform.GetComponent<TextMeshPro>();
        defaultTextColor = textMeshPro.color;
        //defaultFontSize = textMeshPro.fontSize;
        moveVector = new Vector3(0f, 2f) * 60f;

    }
    private void OnEnable()
    {

        //SoundManager.Play2DSound(SoundManager.Sound.LevelUp, SoundManager.Volume.EffectVolume, LevelUpPool.instance.levelUpPitch, true);
        textMeshPro.sortingOrder = 150;
        //textMeshPro.fontSize += Game_Manager.instance.player.transform.position.y/60;
        moveVector = new Vector3(0f, 2f) * 60f;
        float newScale = originalScale.x + (CameraManager.instance._currentCamera.m_Lens.OrthographicSize - CameraManager.instance.GetMidOrthoSize()) / 80;
        transform.localScale *= newScale;

    }
    //private void OnDisable()
    //{
    //    ResetValues();
    //}
    private void Update()
    {
        //Vector2 playerPos = Game_Manager.instance.player.transform.position;
        transform.localPosition += moveVector * Time.deltaTime;
        moveVector -= moveVector * 8f * Time.deltaTime;
        //GetComponent<RectTransform>().localRotation = Game_Manager.instance.player.transform.rotation;

        IncreaSeDecreaseScale();
        MakeTextDisappear();

    }


    //void ResetValues()
    //{
    //    textMeshPro.color = defaultTextColor;
    //    textMeshProColor = defaultTextColor;
    //    disappearTimeCountdown = disappearTime;
    //    textMeshPro.fontSize = defaultFontSize;
    //    transform.localScale = originalScale;
    //}
    void IncreaSeDecreaseScale()
    {
        if (disappearTimeCountdown > disappearTime * .5f)
        {
            transform.localScale += originalScale * 1f * Time.deltaTime;
            textMeshPro.sortingOrder += 1;
        }
        else
        {
            transform.localScale -= originalScale * 1f * Time.deltaTime;
            textMeshPro.sortingOrder -= 1;
        }
    }
    void MakeTextDisappear()
    {
        disappearTimeCountdown -= Time.deltaTime;
        if (disappearTimeCountdown <= 0)
        {
            textMeshProColor.a -= disappearSpeed * Time.deltaTime;
            textMeshPro.color = new Color(textMeshPro.color.r, textMeshPro.color.g, textMeshPro.color.b, textMeshProColor.a);
        }
        if (textMeshPro.color.a <= 0)
        {
            Destroy(gameObject);
        }
    }
}
