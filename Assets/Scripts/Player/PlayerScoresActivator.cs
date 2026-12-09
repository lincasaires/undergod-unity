using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;


public class PlayerScoresActivator : MonoBehaviour
{
    public TextMeshProUGUI levelReachedText;
    public TextMeshProUGUI soulsText;
    public TextMeshProUGUI maxDpsText;
    public TextMeshProUGUI timeAliveText;
    public TextMeshProUGUI damageDealtText;
    public TextMeshProUGUI damageToBoss;
    public TextMeshProUGUI enemiesDefeated;
    // Start is called before the first frame update
    private void OnEnable()
    {
        ShowScores();
       // CallSteamAchievements();
    }

    private void ShowScores()
    {
        int attributePointsEarned = PlayerManager.instance.tempPlayerLevel - Game_Manager.instance.inicialPlayerLevel;
        //attributePointsEarned = attributePointsEarned < 0 ? 0 : attributePointsEarned;
        levelReachedText.text = "Level Reached: " + PlayerManager.instance.tempPlayerLevel + (attributePointsEarned > 0 ? " (New Record)" : "");
        soulsText.text = "Souls: +" + PlayerManager.instance.GetSoulReward();
        maxDpsText.text = "Máx DPS: " + PlayerManager.instance.maxDpsScore.ToString("N0", new CultureInfo("de-DE"));
        timeAliveText.text = "Time Alive: " + Mathf.RoundToInt(PlayerManager.GetTimeAlive()/60) + " minutes";
        damageDealtText.text = "Damage Dealt: " + PlayerManager.instance.damageDealtScore.ToString("N0", new CultureInfo("de-DE")) + "M";
       // damageToBoss.text = "Damage to Boss: " + PlayerManager.instance.damageToBossScore.ToString("N0", new CultureInfo("de-DE")) + "M";
        enemiesDefeated.text = "Enemies Defeated: " + (Game_Manager.instance.enemyKilled/1000).ToString("N0", new CultureInfo("de-DE")) + "K";

    }

    private void CallSteamAchievements()
    {
        AchievementsManager.instance.TimeAlive(System.TimeSpan.FromSeconds(PlayerManager.instance.timeAliveScore).Minutes);
        float totalDmgDealt = ((float)(PlayerManager.instance.damageDealtScore / 1000000));
        AchievementsManager.instance.TotalDamageDealt(totalDmgDealt);
        //float dmgToBoss = ((float)(PlayerManager.instance.damageToBossScore / 1000000));
       // AchievementsManager.instance.TotalDamageDealtToBoss(dmgToBoss);
        float qntEnemiesKilled = Game_Manager.instance.enemyKilled / 1000;
        AchievementsManager.instance.QntEnemiesDefeated((int)qntEnemiesKilled);
    }
}
