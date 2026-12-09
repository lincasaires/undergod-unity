using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager instance;
    [SerializeField] private TMP_Dropdown languageDropdown;
    public enum Languages { English, PortugueseBr};


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;

        }
    }
    private void Start()
    {
        InitLanguage();
    }

    private void InitLanguage()
    {
        UndestructableGameManager.instance.currentLanguage = (Languages)System.Enum.Parse(typeof(Languages), PlayerPrefs.GetString("CurrentLanguage", Languages.English.ToString()));
        switch (UndestructableGameManager.instance.currentLanguage)
        {
            case Languages.English: languageDropdown.value = 0;
                break;
            case Languages.PortugueseBr: languageDropdown.value = 1;
                break;
            default:
                break;
        }
    }

    public void SetLanguage(int languageIndex)
    {
        languageIndex = languageDropdown.value;
        Languages choosenLanguage = Languages.English;
        switch (languageIndex)
        {
            case 0: choosenLanguage = Languages.English; break;
            case 1: choosenLanguage = Languages.PortugueseBr; break;
            default:
                break;
        }
        UndestructableGameManager.instance.currentLanguage = choosenLanguage;
        PlayerPrefs.SetString("CurrentLanguage", UndestructableGameManager.instance.currentLanguage.ToString());
    }
    public Languages GetCurrentLanguage()
    {
        return UndestructableGameManager.instance.currentLanguage;
    }



}
