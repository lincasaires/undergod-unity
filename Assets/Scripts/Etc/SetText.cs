using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SetText : MonoBehaviour
{

    public TextMeshProUGUI textMesh;
    [TextArea]
    public string text;
    [TextArea]
    public string textPtBr;
    // Start is called before the first frame update
    void Start()
    {
        if (textMesh == null)
        {
           textMesh = gameObject.GetComponent<TextMeshProUGUI>();
        }

        SetTextField(GetTranslatedText());
    }

    private void SetTextField(string text)  
    {
        if (textMesh != null)
        {
            textMesh.text = text;
        }
    }
    private string GetTranslatedText()
    {
        LanguageManager.Languages currentLanguage = UndestructableGameManager.instance.GetCurrentLanguage();

        switch (currentLanguage)
        {
            case LanguageManager.Languages.English:
                return text;
            case LanguageManager.Languages.PortugueseBr:
                return textPtBr;
            default:
                return text;
        }

    }
}
