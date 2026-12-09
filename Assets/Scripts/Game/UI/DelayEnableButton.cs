using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DelayEnableButton : MonoBehaviour
{
    public Button btn;
    public float delay = 4;
    float timer = 0;
    private void Awake()
    {
        btn.enabled = false;
        Invoke(nameof(EnableButton), delay);
    }
    void EnableButton()
    {
        btn.enabled = true;
    }

}
