using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UndestructableGameManager : MonoBehaviour
{
    public static UndestructableGameManager instance;

    //[Header("Debug")]
    //public bool isDemoMode { get; private set; }
    public const string saveDataArchiveName = "/game_persistent_data2.json";
    public const bool IsDemoMode = false;
    public const bool IsTesterMode = false;
    // public bool isDemoMode = false;
    public int maxEnemies = 3000;
    public bool isWebGL = false;
    public bool isRecordingMode = false;
    public bool forcePlayerDie = false;
    public bool forceEnemySpawn = false;
    public bool forceCardSpawn = false;
    public int qntCardToSpawn = 100;
    public int qntExtraCardsAtTheStart = 0;
    public int qntRerolls = 0;
    public int qntTries = 0;
    public bool dontSpawnEnemy = false;
    public bool forceSpawnBoss = false;
    public bool resetPlayerPrefs = false;
    public bool immortalPlayer = false;
    public bool canEnableCardsMenu = true;
    public float matchSpeed = 1;
    public Skill[] forceSkill;
    public LanguageManager.Languages currentLanguage;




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
        Application.targetFrameRate = -1;
        InitLanguage();
    }

    public void ResetPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
    }


    public void ChangeScene(string sceneToLoad)
    {
        SetCursorVisibility(false);
        // desativa a cena atual
        SceneManager.SetActiveScene(SceneManager.GetSceneAt(0));

        // carrega a nova cena
        SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);
    }

    public void MouseCursorSetActive(bool active) {
        Cursor.visible = active;
    }
    public void ChangeScene(string sceneToLoad, float delay)
    {
        StartCoroutine(ChangeSceneDelayed(sceneToLoad, delay));
    }
    public void SetCursorVisibility(bool setVisible)
    {
        if (!Application.isEditor)
        {
            Cursor.visible = setVisible;

        }
    }
    private void InitLanguage()
    {
        currentLanguage = (LanguageManager.Languages)System.Enum.Parse(typeof(LanguageManager.Languages), PlayerPrefs.GetString("CurrentLanguage", LanguageManager.Languages.English.ToString()));
        
    }
    private IEnumerator ChangeSceneDelayed(string scene, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        ChangeScene(scene);
    }
    public int GetPlayerLevel()
    {
        return DataManager.instance._playerAttributes.playerLvl;
    }

    public int GetPlayerSouls()
    {
        return DataManager.instance._playerAttributes.souls;
    }
    public void AddPlayerSouls(int value)
    {
        DataManager.instance._playerAttributes.souls += value;
    }
    public int GetQntUnlockedSkillSlots()
    {
        return DataManager.instance._playerAttributes.unlockedSkillSlots;
    }
    public void AddUnlockedSkillSlots()
    {
        DataManager.instance._playerAttributes.unlockedSkillSlots += 1;
    }
    public static bool IsUltraWide()
    {
        float aspectRatio = (float)Screen.width / Screen.height;
        return aspectRatio >= 2.33f; // 21:9 ou maior
    }


    public LanguageManager.Languages GetCurrentLanguage()
    {
        //Debug.Log("GetCurrentLanguage = " + GetCurrentLanguage());
        return currentLanguage;
    }










}
