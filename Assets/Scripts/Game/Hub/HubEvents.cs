using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HubEvents : MonoBehaviour
{
    //public Animator invadeAnim;
    public void GoToGameScene()
    {
        //invadeAnim.StopPlayback();
        //UndestructableGameManager.instance.ChangeScene("GameScene");
        LoadingScreenManager.instance.LoadScene("GameScene");
    }
}
