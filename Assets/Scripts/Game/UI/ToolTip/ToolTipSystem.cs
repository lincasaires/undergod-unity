using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolTipSystem : MonoBehaviour
{
    public static ToolTipSystem instance;
    public ToolTip toolTip;

    private void Awake() {
        if(instance == null){
            instance = this;
        }
    }
    private void Start() {
        Hide();
    }
    private void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Hide();
        }
    }
    public void Show(string content, string header){
        instance.gameObject.SetActive(true);
        instance.toolTip.SetText(content,header);
    }
    public void Hide(){
        instance.gameObject.SetActive(false);

    }
}
