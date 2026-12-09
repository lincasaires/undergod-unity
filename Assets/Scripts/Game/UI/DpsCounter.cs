using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DpsCounter : MonoBehaviour
{
    // Start is called before the first frame update
    public TextMeshProUGUI dpsText;
    private void LateUpdate()
    {
        if(Time.timeScale >= 1)
        {
            dpsText.text = "DPS: " + PlayerManager.instance.mDps.ToString("F0");
            if(PlayerManager.instance.mDps > PlayerManager.instance.maxDpsScore)
            {
                PlayerManager.instance.maxDpsScore = PlayerManager.instance.mDps;
            }

        }
    }
}
