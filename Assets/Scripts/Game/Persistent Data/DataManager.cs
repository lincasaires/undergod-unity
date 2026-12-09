using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager instance;

    public DataToSave GameData;
    private IDataService DataService = new JsonDataService();

    public PlayerAttributes _playerAttributes = new PlayerAttributes();
    [HideInInspector] public float playerXp = 0;
     public bool[] deadBosses = new bool[100];
    public int[] srStoreCurrentCards = new int[3] { 19,20,21};

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        LoadGame();
    }
    private void LateUpdate()
    {
        if(PlayerManager.instance != null)
        {
            if (PlayerManager.instance.playerAttributes.playerLvl < PlayerManager.instance.tempPlayerLevel)
            {
                PlayerManager.instance.playerAttributes.playerLvl = PlayerManager.instance.tempPlayerLevel;
            }
            _playerAttributes.playerLvl = PlayerManager.instance.playerAttributes.playerLvl;

            playerXp = PlayerManager.instance.playerXp;
        }
    }

    #region Persistent Data
    public void SaveGame()
    {
        GameData = new DataToSave(_playerAttributes, deadBosses, instance.playerXp, srStoreCurrentCards);
        SerializeJson();
    }

    public bool LoadGame()
    {
        try
        {
            GameData = DataService.LoadData<DataToSave>(UndestructableGameManager.saveDataArchiveName, false);
            _playerAttributes = GameData.playerAttributes;
            //playerXp = GameData.playerXp;

            deadBosses = GameData.deadBosses;
            srStoreCurrentCards = GameData.srStoreCurrentCards;

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Could not read the file! {e}");
            FirstSaveInitializer();

            return false;
        }
    }

    void FirstSaveInitializer()
    {
        for (int i = 0; i < deadBosses.Length; i++)
        {
            deadBosses[i] = false;
        }
        deadBosses[0] = true;
        deadBosses[1] = true;
        deadBosses[2] = true;
        Debug.Log("FirstSaveInitializer");


        SaveGame();
    }

    private void SerializeJson()
    {
        if (DataService.SaveData(UndestructableGameManager.saveDataArchiveName, GameData, false))
        {

        }
        else
        {
            Debug.LogError("Fails to save data");
        }
    }

    #endregion
}
