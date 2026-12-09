using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TesterTogglesManager : MonoBehaviour
{
    public Toggle extraCardsToggle;
    public Toggle rerollToggle;
    public Toggle noEnemiesToggle;

    private void Awake()
    {
        
        if (!UndestructableGameManager.IsTesterMode)
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        extraCardsToggle.isOn = UndestructableGameManager.instance.forceCardSpawn;
        rerollToggle.isOn = UndestructableGameManager.instance.qntRerolls > 800;
        noEnemiesToggle.isOn = UndestructableGameManager.instance.dontSpawnEnemy;
    }

    public void ExtraCardsToggle()
    {
        UndestructableGameManager.instance.qntCardToSpawn = 30;
        UndestructableGameManager.instance.forceCardSpawn = extraCardsToggle.isOn;
    }
    public void NoEnemiesToggle()
    {
        UndestructableGameManager.instance.dontSpawnEnemy = noEnemiesToggle.isOn;
    }
    public void RerollToggle()
    {
        if (rerollToggle.isOn)
        {
            UndestructableGameManager.instance.qntRerolls = 999;

        }
        else
        {
            UndestructableGameManager.instance.qntRerolls = 5;
        }
    }
}
