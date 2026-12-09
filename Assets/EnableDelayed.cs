using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableDelayed : MonoBehaviour
{
    [Header("Objetos a serem ativados")]
    public GameObject[] gameObjects;

    [Header("Delay entre ativações (segundos)")]
    public float delayToEnable = 1f;

    void Start()
    {
        Invoke(nameof(EnableAll), delayToEnable);
    }


    private void EnableAll()
    {
        foreach (GameObject obj in gameObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }

        }
    }
}
