using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataToSave
{
    public PlayerAttributes playerAttributes;
    //public float playerXp;
    public bool[] deadBosses;
    public int[] srStoreCurrentCards;
    public DataToSave()
    {
        if (PlayerManager.instance != null)
        {
            playerAttributes = PlayerManager.instance.playerAttributes;
            //playerXp = PlayerManager.instance.playerXp;
        }
        else
        {
            playerAttributes = DataManager.instance._playerAttributes;
            //playerXp = DataManager.instance.playerXp;

        }


            deadBosses = DataManager.instance.deadBosses;

    }
    public DataToSave(PlayerAttributes attributes, bool[] deadBosses)
    {
        playerAttributes = attributes;
        deadBosses = this.deadBosses;
        //playerXp = PlayerManager.instance.playerXp;
        
    }
    public DataToSave(PlayerAttributes attributes)
    {
        playerAttributes = attributes;     
    }
    public DataToSave(PlayerAttributes attributes, bool[] _deadBosses, float _playerXp, int[] _srStoreCurrentCards)
    {
        playerAttributes = attributes;
        deadBosses = _deadBosses;
       // playerXp = _playerXp;
        srStoreCurrentCards = _srStoreCurrentCards;
        
    }
  


}
