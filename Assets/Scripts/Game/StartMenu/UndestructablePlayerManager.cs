using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UndestructablePlayerManager : MonoBehaviour
{
    public static UndestructablePlayerManager instance;

    //public PlayerAttributes _playerAttributes = new PlayerAttributes();
    //public float playerXp=0;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }


    
}
