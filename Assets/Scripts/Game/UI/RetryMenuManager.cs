using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RetryMenuManager : MonoBehaviour
{
    public static RetryMenuManager instance;

    public GameObject[] toDisableObjects;
    public float pauseTime;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void OnEnable() {
        StartCoroutine(PauseGameWithDelay(pauseTime));
    }

    public void DisableRetryMenu()
    {
        foreach(GameObject obj in toDisableObjects)
        {
            obj.SetActive(false);
        }
    }
    private IEnumerator PauseGameWithDelay(float delayTime)
    {
        // Esperar pelo tempo especificado
        yield return new WaitForSeconds(delayTime);

        // Realizar a ação desejada aqui
        Game_Manager.instance.PauseGame();
        MouseCursor.instance.SetCursor(MouseCursor.instance.arrowCursor);
    }
}
