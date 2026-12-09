using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
//using UnityEngine.EventSystems;
//using UnityEngine.UI;

public class HabilityKeysConfig : MonoBehaviour
{
    private Event keyEvent;
    private KeyCode newKey;

    private Button skillKeyButton;
    private Image skillKeyButtonImg;
    private Color skillKeyButtonImgActiveColor = Color.black;
    private Color skillKeyButtonImgInactiveColor = Color.clear;
    //public Transform 

    public Skill skill;
    public TextMeshProUGUI buttonText;
    public Image gearImg;
    public GameObject toolTipObj;

    private string defaultText;


    private bool waitingForKey = false;

    private void Start()
    {
        skillKeyButton = gameObject.GetComponent<Button>();
        skillKeyButtonImg = gameObject.GetComponent<Image>();
        defaultText = buttonText.text;
        SetSkillButtonText();
    }
    private void LateUpdate()
    {
        EnableButtonOnPause();
    }
    private void EnableButtonOnPause()
    {
        if (Game_Manager.instance.isPaused)
        {
            skillKeyButton.enabled = true;
            gearImg.enabled = true;
            skillKeyButtonImg.color = skillKeyButtonImgActiveColor;
            toolTipObj.SetActive(true);
        }
        else
        {
            skillKeyButton.enabled = false;
            gearImg.enabled = false;
            skillKeyButtonImg.color = skillKeyButtonImgInactiveColor;
            toolTipObj.SetActive(false);
        }
    }

    private void SetSkillButtonText()
    {

        buttonText.text = AllPlayerSkills.instance.skillKeys[skill.controlIndex].ToString();
        if (buttonText.text == "A")
        {
            buttonText.text = "Auto";
        }
    }
    private void OnGUI()
    {
        keyEvent = Event.current;

        if (keyEvent.isKey && waitingForKey)
        {
            // Se a tecla for Escape, cancelamos a mudança em vez de atribuí-la
            if (keyEvent.keyCode == KeyCode.Escape)
            {
                waitingForKey = false;
                StartMenuManager.instance.isChangingKeys = false;
                // Opcional: restaurar o texto original ou apenas sair
                SetSkillButtonText();
                StopAllCoroutines(); // Para a execução do AssignKey
            }
            else
            {
                newKey = keyEvent.keyCode;
                waitingForKey = false;
                StartMenuManager.instance.isChangingKeys = false;
            }
        }
        else if ((keyEvent.isMouse && keyEvent.type == EventType.MouseDown) && waitingForKey)
        {
            //Debug.Log("ismouse");
            newKey = (KeyCode)System.Enum.Parse(typeof(KeyCode), "Mouse" + keyEvent.button);
            waitingForKey = false;
            StartMenuManager.instance.isChangingKeys = false;
        }
        else if (waitingForKey)
        {
            CheckExtraMouseButtons();

        }
    }

    public void StartAssignment()
    {
        if (!waitingForKey)
        {
            StartCoroutine(AssignKey());
        }
    }

    public void SendText()
    {//TextMeshProUGUI text){
        if (!StartMenuManager.instance.isChangingKeys)
        {
            StartMenuManager.instance.isChangingKeys = true;
            buttonText.text = "...";
            StartAssignment();
            //StartCoroutine(AssignKey());
        }
    }

    IEnumerator WaitForKey()
    {
        while (!keyEvent.isKey && !(keyEvent.isMouse && keyEvent.type == EventType.MouseDown && !Input.GetKey(KeyCode.Escape)) && !Input.GetKey(KeyCode.Mouse3) && !Input.GetKey(KeyCode.Mouse4) && !Input.GetKey(KeyCode.Mouse5) && !Input.GetKey(KeyCode.Mouse6))
        {
            //Debug.Log("waitingkey");
            yield return null;
        }
        //Debug.Log("Keyed.....");

    }

    public IEnumerator AssignKey()
    {
        waitingForKey = true;
        yield return WaitForKey();
        yield return new WaitForSecondsRealtime(0.1f);

        //Debug.Log("Assigning key = " + newKey.ToString());
        AllPlayerSkills.instance.skillKeys[skill.controlIndex] = newKey;
        SetSkillButtonText();
        PlayerPrefs.SetString("skillKey" + skill.controlIndex.ToString(), newKey.ToString());
        //PlayerPrefs.SetString(defaultText, newKey.ToString());

        yield return null;
    }

    void CheckExtraMouseButtons()
    {
        if (Input.GetKey(KeyCode.Mouse3))
        {
            newKey = KeyCode.Mouse3;
            // Debug.Log("isMouse3 " + newKey);
            waitingForKey = false;
            StartMenuManager.instance.isChangingKeys = false;
        }
        if (Input.GetKey(KeyCode.Mouse4))
        {
            newKey = KeyCode.Mouse4;
            //Debug.Log("isMouse4 " + newKey);
            waitingForKey = false;
            StartMenuManager.instance.isChangingKeys = false;
        }
        if (Input.GetKey(KeyCode.Mouse5))
        {
            newKey = KeyCode.Mouse5;
            waitingForKey = false;
            StartMenuManager.instance.isChangingKeys = false;
        }
        if (Input.GetKey(KeyCode.Mouse6))
        {
            newKey = KeyCode.Mouse6;
            waitingForKey = false;
            StartMenuManager.instance.isChangingKeys = false;
        }
    }

}
