using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartMenuBgManager : MonoBehaviour
{
    public void ChangeSceneEvent()
    {
        UndestructableGameManager.instance.ChangeScene("HubScene");
        //LoadingScreenManager.instance.LoadScene("HubScene");
    }
}
