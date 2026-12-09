using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    public string sceneToLoad; // nome da cena a ser carregada
    public AudioSource openingMusic;
    public GameObject[] objectsToDisable;

    public void LoadScene()
    {
        StartMenuManager.instance.bgAnim.SetTrigger("StartButtonPressed");
        DisableMenus();

        openingMusic.Stop();
    }

    void DisableMenus()
    {
        foreach(GameObject obj in objectsToDisable)
        {
            if (obj!=null)
            {
                obj.SetActive(false);

            }
        }
        UndestructableGameManager.instance.SetCursorVisibility(false);
    }
}
