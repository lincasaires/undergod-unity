using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ToolTipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string en_content;
    public string ptbr_content = "";
    public string header;
    public void OnPointerEnter(PointerEventData eventData)
    {
        ToolTipSystem.instance.Show(GetTextContent(), header);
        ToolTip.instance.UpdateToolTipPosition();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ToolTipSystem.instance.Hide();
    }
    private string GetTextContent()
    {
        if (ptbr_content != "" && UndestructableGameManager.instance.currentLanguage == LanguageManager.Languages.PortugueseBr)
        {
            return ptbr_content;
        }
        if (en_content != null)
        {
            return en_content;
        }
        Debug.LogError("The object (" + gameObject.ToString() + ") have no content in the tooltip");
        return "";
    }


}
