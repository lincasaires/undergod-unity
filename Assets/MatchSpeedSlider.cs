using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MatchSpeedSlider : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI sliderValueText;

    private void Awake()
    {
        slider.value = PlayerPrefs.GetFloat("MatchSpeed", 1f);
        sliderValueText.text = slider.value.ToString("0.#");
        UndestructableGameManager.instance.matchSpeed = slider.value;

    }
    public void SetMatchSpeedValue(float value)
    {
        UndestructableGameManager.instance.matchSpeed = slider.value;
        sliderValueText.text = value.ToString("0.#");
        PlayerPrefs.SetFloat("MatchSpeed", value);

    }
}
