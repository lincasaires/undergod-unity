using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AttributeSliderScript : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private TextMeshProUGUI _sliderValueText;
    [SerializeField] private int sliderCostFacility = 20;
    [SerializeField] private TextMeshProUGUI attributeSliderValueText;

    private int lastSliderValue;
    void Start()
    {
        lastSliderValue = (int)_slider.value;

        //int pointCost = GetTotalPointCost(lastSliderValue) - GetTotalPointCost((int)_slider.value);
        //pointCost = pointCost == 0 ? 1 : pointCost;
        //_sliderValueText.text = "x" + Mathf.Abs(pointCost).ToString("0") + " pts";
        _sliderValueText.text = "x" + GetSinglePointCost((int)_slider.value).ToString("0") + " pts";




        //WHEN VALUE CHANGE
        _slider.onValueChanged.AddListener((currentSliderValue) =>
        {
            int pointCost = GetTotalPointCost(lastSliderValue) - GetTotalPointCost((int)_slider.value);
            //pointCost = pointCost > GetMaxPointCost() ? GetMaxPointCost() : pointCost;
            LeanTweenEffect();
            if (currentSliderValue > lastSliderValue && (HubSliderManager.instance.remainingPoints < Mathf.Abs(pointCost)))
            { //FIX IF SLIDER TRESPASS LIMIT
                _slider.value = lastSliderValue;
               // _sliderValueText.text = "x" + GetMaxPointCost()+ " pts";
            }
            else
            {
                HubSliderManager.instance.remainingPoints += pointCost; //UPDATE REMAINING POINTS
                //int pointCostToPrint = -pointCost > 5 ? 5: Mathf.Abs(pointCost);
                //pointCostToPrint = pointCost >= 0 ? 1 : pointCostToPrint; //se < 0 = 1
                _sliderValueText.text = "x" + GetSinglePointCost((int)_slider.value).ToString("0") + " pts";
                // _sliderValueText.text = currentSliderValue.ToString("0") + "%";

                lastSliderValue = (int)currentSliderValue;
            }
            if (HubSliderManager.instance.remainingPoints < 0)
            {
                _slider.value += HubSliderManager.instance.remainingPoints;
            }
            HubSliderManager.instance.PrintRemainingPoints();
        });
    }
    public  int GetTotalPointCost(int sliderValue)
    {
        int result = 0;
        for (int i = 0; i < sliderValue; i++)
        {
            result += GetSinglePointCost(i);
        }

        return result;
    }

     int GetSinglePointCost(int value)
    {
        return Mathf.FloorToInt(1 + Mathf.Abs(value / sliderCostFacility));
    }
     int GetMaxPointCost()
    {
        return 100 / GetSinglePointCost(100);
    }

    public void SetAttributeValueText(string text)
    {
        attributeSliderValueText.text = text;
    }

    void LeanTweenEffect()
    {
        LeanTween.scale(_sliderValueText.gameObject, new Vector3(1.5f, 1.5f, 1f), 0.005f).setOnComplete(LeanTweenEffect2).setIgnoreTimeScale(true);


    }
    void LeanTweenEffect2()
    {
        LeanTween.scale(_sliderValueText.gameObject, new Vector3(1f, 1f, 1f), 0.005f).setIgnoreTimeScale(true);

    }

}
