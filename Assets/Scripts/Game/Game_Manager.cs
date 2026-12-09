using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Game_Manager : MonoBehaviour
{
    public static Game_Manager instance;

    [HideInInspector] public bool isTutorial = false;
    [HideInInspector] public bool gameHasBeenLoaded = false;
    [HideInInspector] public bool bossInArea = false;
    [HideInInspector] public bool deadBossMenuIsActive = false;
    [HideInInspector] public bool isPaused = false;
    public int enemiesAlive = 0;
    public string enemyTag = "Default";
    public bool swordAutoAttack = false;
    public bool isFirstPlay = true;


    [Header("PlayerStuff")]

    public GameObject player;
    public float2 playerPos;
    public float playerCurrentHp;
    public SkillsHandler[] skillsHandlers;
    public Slash slashScript;

    [Header("UI stuff")]
    public Camera mainCamera;
    public GameObject tryAgainCanvas;
    public GameObject buildMenu;
    public GameObject skillBarPanel;
    public GameObject skillBarLayout;
    public GameObject[] skillBars;
    public GameObject evadedPopupObj;
    public LayerMask whatIsGround;
    public LayerMask enemyLayer;
    public LayerMask enemyShockWaveColliderLayer;

    [Header("Cards Stuff")]
    [HideInInspector] public bool canOpenCardsMenu = true;
    [HideInInspector] public bool canInstantiateCards = true;
    public GameObject cardsGameObject;
    public GameObject cardsPanelGameObject;
    public GameObject cardPrefab;
    public GameObject blackCardPrefab;
    [HideInInspector] public OverWhelmingCardsRarity overWhelmingCardsRarity = new OverWhelmingCardsRarity();
    [HideInInspector] public int totalCards = 0;
    [HideInInspector] public int maxCardsToInstantiate = 999;
    [HideInInspector] public int currentInstantiatedCards = 0;
    public float cardsCooldown = 15f;
    public float cardsCooldownIcrement = 1f;
    public float cardsTimer = 15f;
    public bool cardsMenuIsActive = false;

    private IDataService DataService = new JsonDataService();
    private DataToSave GameData;

    [Header("Game Stuff")]
    //public GameObject enemyPool;
    public GameObject rageVolumeObj;
    public GameObject rain;
    [HideInInspector] public int gameLevel = 1;
    [HideInInspector] public int inicialPlayerLevel = 1;
    public int maxGameLevel = 10;
    public const int MaxDemoLevel = 4;
    [HideInInspector] public float gameRageTime = 9999f;
    //[HideInInspector] public float bossSpawnTime = 0f;
   // [HideInInspector] public bool isMonsterRage = false;
    [HideInInspector] public bool isLeavingToMainMenu = false;
    [HideInInspector] public bool enemiesWhereObliterated = false;
    [HideInInspector] public int rageLevel = 0;
    [HideInInspector] public float enemyKilled = 0;
    [HideInInspector] public int cardPoints = 0;
    private float startTime;
    [HideInInspector] public float elapsedTime = 0;

    void Awake()
    {
        gameLevel = 1;
        if (instance == null)
        {
            instance = this;
        }
        AllPlayerSkills.instance.CheckSkillIntegrity();
        OldSoundManager.Initialize();
        OldSoundManager.PauseOrPlayListener(false);
        gameHasBeenLoaded = LoadGameData();
        UndestructableGameManager.instance.SetCursorVisibility(true);
        swordAutoAttack = PlayerPrefs.GetInt(nameof(swordAutoAttack), 0) == 1;
        isFirstPlay = IsFirstPlay();
    }
    private void Start()
    {
        skillsHandlers = player.GetComponents<SkillsHandler>();
        isPaused = true;

        UnPauseGame();
        if (UndestructableGameManager.instance.forceCardSpawn)
        {
            InstantiateXCardPrefab(UndestructableGameManager.instance.qntCardToSpawn, 0.1f);
        }

        startTime = Time.time;
        InstantiateXBlackCardPrefab(1, (200 / UndestructableGameManager.instance.matchSpeed));
       // InstantiateXBlackCardPrefab(1, (400 / PlayerManager.instance.matchSpeed));
        //InstantiateXBlackCardPrefab(1, (1000 / UndestructableGameManager.instance.matchSpeed));

        ForceSkill();

        inicialPlayerLevel = PlayerManager.instance.playerAttributes.playerLvl;

    }
    void LateUpdate()
    {
        playerPos = new float2(player.transform.position.x, player.transform.position.y);
        elapsedTime = Time.time - startTime;
        if (!isFirstPlay)
        {
            EnableCardsMenu();
            InstantiateCardPrefabWhenXEnemiesDie();

        }

    }

    private static int GetPressionValue()
    {
        int newPression = 0;

        //POSITIVES
        newPression += PlayerManager.instance.isBerserkMode ? 100 : 0;
        newPression += PlayerManager.instance.barrier;
        newPression += (PlayerManager.GetTimeAlive() / 60 >= 30) ? 1 : 0;
        newPression += (PlayerManager.GetTimeAlive() / 60 >= 60) ? 1 : 0;
        newPression += (PlayerManager.GetTimeAlive() / 60 >= 90) ? 1 : 0;
        newPression += (PlayerManager.instance.secondChancePercentage >= 150) ? 1 : 0;
        newPression += PlayerManager.instance.PercentageOfHealthLeft() >= 0.8f ? 1 : 0;

        //NEGATIVES
        newPression += PlayerManager.instance.PercentageOfHealthLeft() <= 0.5f ? -1 : 0;
        newPression += PlayerManager.instance.PercentageOfHealthLeft() <= 0.2f ? -1 : 0;
        newPression += Game_Manager.instance.bossInArea ? -2 : 0;
        return newPression;
    }
    public static bool HardPression()
    {
        return GetPressionValue() > 2;
    }
    public static bool MediumPression()
    {
        int pressionValue = GetPressionValue();
        return pressionValue <= 2 && pressionValue > 0;
    }
    public static bool EasyPression()
    {
        return GetPressionValue() <= 0;
    }

    public static bool IsFirstPlay() {
        return DataManager.instance._playerAttributes.playerLvl <= 5;
    }

    #region Persistent Data

    public bool LoadGameData()
    {
        GameData = DataManager.instance.GameData;
        PlayerManager.instance.playerAttributes = GameData.playerAttributes;
        PlayerManager.instance.playerXp = 0;// GameData.playerXp;
        PlayerManager.instance.UpdateSwordSpriteRenderer();
        //deadBosses = GameData.deadBosses;

        BossGifts();
        if (IsFirstPlay())
        {
            gameLevel = -1;
            cardsTimer = 9999f;
            //UndestructableGameManager.instance.isRecordingMode = true;
            isTutorial = true;
            TutorialManager.instance.DisableObjectsToDisableOnAwake();
            return false;
        }
        else
        {
            Destroy(TutorialManager.instance.gameObject);
        }

        return true;
    }


    #endregion

    #region  Canvas and menus 
    public void LoadTryAgainCanvas()
    {
        tryAgainCanvas.SetActive(true);

    }

    public void TryAgainFunctionButton()
    {
        RetryMenuManager.instance.DisableRetryMenu();
        buildMenu.SetActive(false);

        UndestructableGameManager.instance.ChangeScene("HubScene");
    }




    public void EnableCardsMenu()
    {
        cardsTimer -= Time.deltaTime * UndestructableGameManager.instance.matchSpeed;
        CardUIAnimation.instance.timerText.text = string.Format("{0:m\\:ss}", TimeSpan.FromSeconds(cardsTimer));
        if (cardsTimer <= 0 && !PlayerManager.instance.isDead && !PlayerManager.instance.isBerserkMode && Game_Manager.instance.canOpenCardsMenu && !cardsMenuIsActive && UndestructableGameManager.instance.canEnableCardsMenu)
        {
            cardsMenuIsActive = true;
            try
            {

            cardsGameObject.SetActive(true);
            }
            catch (Exception)
            {

                throw;
            }

            cardsTimer = cardsCooldown;
            if (cardsCooldown < 300)
                cardsCooldown += cardsCooldownIcrement;

            PauseGame();
            MouseCursor.instance.SetCursor(MouseCursor.instance.arrowCursor);
        }
    }


    #endregion

    #region Updates
    public void BossGifts()
    {

        AllPlayerSkills playerSkills = AllPlayerSkills.instance;
        playerSkills.EnableAllSkillBars();

        if (DataManager.instance.deadBosses[0])
        {
            // playerSkills.EnableSkillBar(playerSkills.dash);
            //skillBars[0].SetActive(true);
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[1])
        {
            // playerSkills.EnableSkillBar(playerSkills.blink);
            //skillBars[1].SetActive(true);
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[2])
        {
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[3])
        {
            if (playerSkills.growSpikes.GetIsEnabled())
            {
                //playerSkills.EnableSkillBar(playerSkills.growSpikes);
                //skillBars[2].SetActive(true);
                playerSkills.growSpikes.ActivateEquipment();

            }
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[4])
        {
            if (playerSkills.shockWave.GetIsEnabled())
            {
                //playerSkills.EnableSkillBar(playerSkills.shockWave);
                //skillBars[3].SetActive(true);
                playerSkills.shockWave.ActivateEquipment();

            }

            gameLevel++;
        }
        if (DataManager.instance.deadBosses[5])
        {
            if (playerSkills.invulnerable.GetIsEnabled())
            {
                //playerSkills.EnableSkillBar(playerSkills.invulnerable);
                //skillBars[4].SetActive(true);
                playerSkills.invulnerable.ActivateEquipment();

            }
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[6])
        {
            if (playerSkills.laserBeam.GetIsEnabled())
            {
                //playerSkills.EnableSkillBar(playerSkills.laserBeam);
                //skillBars[5].SetActive(true);
                playerSkills.laserBeam.ActivateEquipment();

            }
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[7])
        {
            if (playerSkills.lightningBolt.GetIsEnabled())
            {
                // playerSkills.EnableSkillBar(playerSkills.lightningBolt);
                //skillBars[6].SetActive(true);
                playerSkills.lightningBolt.ActivateEquipment();

            }
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[8])
        {
            if (playerSkills.missile.GetIsEnabled())
            {
                //playerSkills.EnableSkillBar(playerSkills.missile);
                playerSkills.missile.ActivateEquipment();
                //skillBars[7].SetActive(true);
                //MissilePool.instance.PoolMore(5);

            }
            gameLevel++;
        }
        if (DataManager.instance.deadBosses[9])
        {
            if (playerSkills.cobWeb.GetIsEnabled())
            {
                //playerSkills.EnableSkillBar(playerSkills.cobWeb);
                playerSkills.cobWeb.ActivateEquipment();
                //skillBars[8].SetActive(true);

            }
            gameLevel++;
        }

    }

    public void UpdateSliders()
    {

    }

    //public bool RageAction()
    //{
    //    if (elapsedTime >= gameRageTime)
    //    {
    //        rageLevel++;
    //        if (!isMonsterRage)
    //        {
    //            isMonsterRage = true;
    //            rageVolumeObj.SetActive(true);
    //            PlayerManager.instance.IncreaseXpMultiplier(5);
    //            ExtraInfoManager.instance.UpdateExpText();
    //        }
    //        return true;
    //    }
    //    return false;
    //}
    #endregion
    #region Utils    

    public void DestroyBossBar()
    {
        BossInfoPanel.instance.gameObject.SetActive(false);
    }
    public bool PauseGame()
    {
        if (!isPaused)
        {

            player.GetComponent<PlayerController>().enabled = false;
            foreach (SkillsHandler skillHandler in skillsHandlers)
            {
                skillHandler.enabled = false;
            }
            slashScript.enabled = false;
            Time.timeScale = 0;
            MouseCursor.instance.SetCursor(MouseCursor.instance.arrowCursor);
            isPaused = true;
            return true;
        }
        return false;
    }
    public bool UnPauseGame()
    {
        if (!deadBossMenuIsActive && isPaused)
        {

            player.GetComponent<PlayerController>().enabled = true;
            foreach (SkillsHandler skillHandler in skillsHandlers)
            {
                skillHandler.enabled = true;
            }
            slashScript.enabled = true;
            Time.timeScale = 1;
            MouseCursor.instance.SetCursor(MouseCursor.instance.blackCrossCursor);
            isPaused = false;
            return true;
        }
        return false;
    }
    #endregion
    #region Others

    private float requiredCardPoints = 150f;
    public void InstantiateCardPrefabWhenXEnemiesDie()
    {
        SpawnCardBarManager.instance.UpdateSpawnCardBar(cardPoints / requiredCardPoints);

        if (requiredCardPoints <= cardPoints && canInstantiateCards)
        {
            //Debug.Log(requiredCardPoints + "+ enemies killed");
            cardPoints = 0;
            requiredCardPoints *= 1.5f;
            requiredCardPoints = requiredCardPoints > 1000000 ? 1000000 : requiredCardPoints;
            requiredCardPoints = currentInstantiatedCards > 50 ? 2000 * Mathf.Pow( currentInstantiatedCards,2)  : requiredCardPoints;
            //requiredCardPoints += 400f; ;

            StartCoroutine(InstantiateCardPrefabCoroutine(0));
        }
    }
    public void ToggleSwordAutoAttack()
    {
        swordAutoAttack = !swordAutoAttack;
        PlayerPrefs.SetInt(nameof(swordAutoAttack), swordAutoAttack ? 1 : 0);

    }

    public void InstantiateXCardPrefab(int qnt, float delay)
    {
        for (int i = 0; i < qnt; i++)
        {
            StartCoroutine(InstantiateCardPrefabCoroutine(i + delay));
        }
    }
    private IEnumerator InstantiateCardPrefabCoroutine(float delayTime)
    {
        
            yield return new WaitForSeconds(delayTime);

            Vector3 instancePosition = GetRandomPositionAbovePlayer(2000, 3000);//new Vector3(x, y, 0);
            Instantiate(cardPrefab, instancePosition, Quaternion.identity);

            currentInstantiatedCards++;
            SpawnCardBarManager.instance.UpdateCardBarText();
            canInstantiateCards = currentInstantiatedCards < CardBuildManager.instance.GetMaxCardsToInstantiate();

        
    }
    public Vector2 GetRandomPositionAbovePlayer(float minXDistance, float minY)
    {
        float randomX;

        // Decide se vai ser muito à esquerda ou muito à direita
        if (UnityEngine.Random.value > 0.5f)
        {
            randomX = UnityEngine.Random.Range(minXDistance, minXDistance + 500f); // direita
        }
        else
        {
            randomX = UnityEngine.Random.Range(-minXDistance - 500f, -minXDistance); // esquerda
        }

        // Y sempre acima de 1000 em relação ao jogador
        float randomY = PlayerManager.instance.transform.position.y + UnityEngine.Random.Range(minY, minY + 500f);

        return new Vector2(randomX, randomY);
    }


    public void InstantiateXBlackCardPrefab(int qnt, float delay)
    {
        for (int i = 0; i < qnt; i++)
        {
            float delayTime = (i + 1) * delay;
            StartCoroutine(InstantiateBlackCardPrefabCoroutine(delayTime));
        }
    }
    private IEnumerator InstantiateBlackCardPrefabCoroutine(float delayTime)
    {
        if (true)
        {
            yield return new WaitForSeconds(delayTime);

            Vector3 instancePosition = GetRandomPositionAbovePlayer(2000, 2000);
            Instantiate(blackCardPrefab, instancePosition, Quaternion.identity);


        }
    }

    public float GameFps()
    {
        float currentFPS = 1f / Time.deltaTime;

        return currentFPS < 999 ? currentFPS : 999;
    }

    private void ForceSkill()
    {
        if (UndestructableGameManager.instance.forceSkill != null)
        {
            foreach (Skill skillToForce in UndestructableGameManager.instance.forceSkill)
            {

                AllPlayerSkills.instance.EnableSkillOnce(skillToForce);
            }
        }
    }



    #endregion
    private void OnApplicationQuit()
    {
        EnemySimulationWorld.Instance.DisposeAll();
    }
}
