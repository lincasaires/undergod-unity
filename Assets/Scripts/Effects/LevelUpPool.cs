using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelUpPool : MonoBehaviour
{
    public static LevelUpPool instance;
    private List<GameObject> pooledLevelUpPopup = new List<GameObject>(); 
    public int amountToPool = 20;
    public float pitchTimer = 0f;
    public float levelUpPitch = 1f;
    public float levelUpPopupCooldown = 0.6f;
    private float levelUpPopupTimer = 0;
    private int qntLevelUpPopupSpawned = 1;

    [SerializeField] private GameObject levelUpPopupPrefab;
    private void Awake() {
        if(instance ==null){
            instance = this;
        }
    }

    private void Start() {
        for (int i = 0; i < amountToPool; i++){
            GameObject obj = Instantiate(levelUpPopupPrefab, transform);
            obj.SetActive(false);
            pooledLevelUpPopup.Add(obj);
        }

        qntLevelUpPopupSpawned = PlayerManager.instance.tempPlayerLevel;
    }

    private void Update() {
        pitchTimer -= Time.deltaTime;
        CheckLevelUp();
    }

    private void CheckLevelUp()
    {
        levelUpPopupTimer += Time.deltaTime;
        if (qntLevelUpPopupSpawned < PlayerManager.instance.tempPlayerLevel)
        {
            int difference = PlayerManager.instance.tempPlayerLevel - qntLevelUpPopupSpawned;
            difference = difference > 10 ? 10 : difference;
            if (levelUpPopupTimer >= levelUpPopupCooldown/difference)
            {
                levelUpPopupTimer = 0;
                CastLevelUpPopup();
            }

        }

    }

    private void CastLevelUpPopup()
    {
        GameObject levelUpPopupObj = GetPooledLevelUpPopup();
        if (levelUpPopupObj != null)
        {
            qntLevelUpPopupSpawned++;
            levelUpPopupObj.transform.position = Game_Manager.instance.player.transform.position;
            levelUpPopupObj.SetActive(true);
        }
    }

    public GameObject GetPooledLevelUpPopup(){
        for (int i = 0; i < pooledLevelUpPopup.Count; i++)
        {
            if(pooledLevelUpPopup[i] != null && !pooledLevelUpPopup[i].activeInHierarchy ){
                levelUpPitch = pitchTimer > 0 ? levelUpPitch + .02f : 1f;
                levelUpPitch = levelUpPitch < 1.8f ? levelUpPitch : 1f;
                pitchTimer = 5f;
                return pooledLevelUpPopup[i];
            }
        }
        return null;
    }

    public void BurstPlayerLevelPopup(){
        for(int i = 0; i <= 20; i++){
            StartCoroutine(BurstWithDelay(i/6f));
        }
    }

    private IEnumerator BurstWithDelay(float delay){
        yield return new WaitForSeconds(delay);
        GameObject levelUpPopupObj = GetPooledLevelUpPopup();
            if(levelUpPopupObj != null){
                levelUpPopupObj.transform.position = Game_Manager.instance.player.transform.position;
                levelUpPopupObj.SetActive(true);
            }
    }
}
