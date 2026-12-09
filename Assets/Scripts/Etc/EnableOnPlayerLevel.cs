using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnableOnPlayerLevel : MonoBehaviour
{
    public int minPlayerLevel = 0;
    void Start()
    {
        if (DataManager.instance._playerAttributes.playerLvl < minPlayerLevel)
        {
            gameObject.SetActive(false);
        }
    }

    
}
