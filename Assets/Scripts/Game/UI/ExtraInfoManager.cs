using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ExtraInfoManager : MonoBehaviour
{
    public static ExtraInfoManager instance;

    public Color commonTextColor;
    public Color highlightTextColor;
    public TextMeshProUGUI demoText;
    public string demoLimitMessage = "Thank you for playing! The demo version has come to an end. Stay tuned for further updates!";
    public TextMeshProUGUI baseDmgText;
    public TextMeshProUGUI defenseText;
    public TextMeshProUGUI evasionText;
    public TextMeshProUGUI critChanceText;
    public TextMeshProUGUI critDmgText;
    public TextMeshProUGUI swordDmgText;
    public TextMeshProUGUI bleedDmgText;
    public TextMeshProUGUI explosionDmgText;
    public TextMeshProUGUI infWingsDmgText;
    public TextMeshProUGUI laserBeamDmgText;
    public TextMeshProUGUI lightningBoltDmgText;
    public TextMeshProUGUI pentagramDmgText;
    public TextMeshProUGUI quakeDmgText;
    public TextMeshProUGUI spikesDmgText;
    public TextMeshProUGUI soulsText;
    public TextMeshProUGUI timeAliveText;
    public TextMeshProUGUI berserkTimeText;
    public TextMeshProUGUI expMultiplierText;
    public TextMeshProUGUI rageText;
    public TextMeshProUGUI bossSpawnText;
    public TextMeshProUGUI fpsText;

    private int playerBaseDamage = 0;

    private RectTransform rect;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        rect = GetComponent<RectTransform>();

        if (UndestructableGameManager.IsUltraWide())
        {
            if (rect != null)
            {
                // Força o pivot para o topo central
                rect.pivot = new Vector2(0.5f, 1f);

                // Ajusta a posição Y para 350
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -350f);
            }
        }


    }
    private void Start()
    {
        UpdateExpText();
        if (UndestructableGameManager.IsDemoMode)
        {
            demoText.gameObject.SetActive(true);

            bossSpawnText.gameObject.SetActive(false);
        }
    }
    private void LateUpdate()
    {
        if (!Game_Manager.instance.isPaused)
        {
            UpdateBaseDamage();
        }
        UpdateBaseDmgText();
        UpdateDefenseText();
        UpdateEvasionText();
        UpdateCritChanceText();
        UpdateCritDmgText();
        UpdateSwordDmgText();
        UpdateBleedDmgText();
        UpdateExplosionDmgText();
        UpdateInfWingsDmgText();
        UpdateLaserBeamDmgText();
        UpdateLightningBoltDmgText();
        UpdatePentagramDmgText();
        UpdateQuakeDmgText();
        UpdateSpikesDmgText();
        UpdateBerserkTimeText();
        UpdateElapsedTimeText();


        UpdateSoulsText();
        //UpdateRageText();
        UpdateExpText();

        UpdateFpsText();
    }

    public void UpdateBaseDamage()
    {
        playerBaseDamage = Mathf.RoundToInt(PlayerManager.instance.GetPlayerBaseDmg());
    }

    private int GetPlayerBaseDmg()
    {
        return playerBaseDamage;
    }
    public void UpdateBaseDmgText()
    {
        
        baseDmgText.text = Game_Manager.instance.isPaused ? "Current Damage: " + Mathf.RoundToInt(GetPlayerBaseDmg()) : "";
    }
    public void UpdateDefenseText()
    {
        defenseText.text = Game_Manager.instance.isPaused ? "Defense: " + Mathf.RoundToInt(PlayerManager.instance.defense * 100) + "%" : "";
    }
    public void UpdateEvasionText()
    {
        evasionText.text = Game_Manager.instance.isPaused ? "Evasion Chance: " + Mathf.RoundToInt(PlayerManager.instance.evasionChance * 100) + "%" : "";
    }
    public void UpdateCritChanceText()
    {
        critChanceText.text = Game_Manager.instance.isPaused ? "Critical Chance: " + Mathf.RoundToInt(PlayerManager.instance.criticalChance * 100) + "%" : "";
    }
    public void UpdateCritDmgText()
    {
        critDmgText.text = Game_Manager.instance.isPaused ? "Critical Damage: " + Mathf.RoundToInt(PlayerManager.instance.criticalDamage * 100) + "%" : "";
    }
    public void UpdateSwordDmgText()
    {
        swordDmgText.text = Game_Manager.instance.isPaused ? "Sword Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetSwordDmgPercentage() * GetPlayerBaseDmg()) : "";
    }
    public void UpdateBleedDmgText()
    {
        bleedDmgText.text = Game_Manager.instance.isPaused ? "Bleed Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetBleedingDmgPercentage() * GetPlayerBaseDmg()) : "";
    }
    public void UpdateExplosionDmgText()
    {
        explosionDmgText.text = Game_Manager.instance.isPaused ? "Explosion Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetExplosionDmgPercentage() * GetPlayerBaseDmg()) : "";
    }
    public void UpdateInfWingsDmgText()
    {
        infWingsDmgText.text = Game_Manager.instance.isPaused ? "Inferno Wings Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetInfernoWingsDmgPercentage() * GetPlayerBaseDmg()) : "";
    }
    public void UpdateLaserBeamDmgText()
    {
        laserBeamDmgText.text = Game_Manager.instance.isPaused ? "Laser Beam Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetLaserBeamDmgPercentage() * GetPlayerBaseDmg()) : "";
    }
    public void UpdateLightningBoltDmgText()
    {
        lightningBoltDmgText.text = Game_Manager.instance.isPaused ? "Lightning Bolt Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetLightningBoltDmgPercentage() * GetPlayerBaseDmg()): "";
    }
    public void UpdatePentagramDmgText()
    {
        pentagramDmgText.text = Game_Manager.instance.isPaused ? "Pentagram Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetPentagramDmgPercentage() * GetPlayerBaseDmg()): "";
    }
    public void UpdateQuakeDmgText()
    {
        quakeDmgText.text = Game_Manager.instance.isPaused ? "Quake Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetQuakeDmgPercentage() * GetPlayerBaseDmg()): "";
    }
    public void UpdateSpikesDmgText()
    {
        spikesDmgText.text = Game_Manager.instance.isPaused ? "Spikes Damage: " + Mathf.RoundToInt(PlayerManager.instance.GetSpikesDmgPercentage() * GetPlayerBaseDmg()): "";
    }
    public void UpdateBerserkTimeText()
    {
        berserkTimeText.text = Game_Manager.instance.isPaused ? "Berserk Time: " + Mathf.Round(PlayerManager.instance.berserkTime) : "";
    }
    public void UpdateSoulsText()
    {
        soulsText.text = Game_Manager.instance.isPaused ? "Souls: " + Mathf.RoundToInt(PlayerManager.instance.playerAttributes.souls) : "";
    }
    public static string FormatSeconds(float seconds)
    {
        // Converte para inteiro (descarta os decimais)
        int totalSeconds = (int)seconds;

        // Calcula minutos e segundos
        int minutes = totalSeconds / 60;
        int secs = totalSeconds % 60;

        // Formata no estilo 00:00
        return $"{minutes:D2}:{secs:D2}";
    }

    public void UpdateElapsedTimeText()
    {
        timeAliveText.text = Game_Manager.instance.isPaused ? "TIME: " + FormatSeconds(PlayerManager.GetTimeAlive()) : "";
        //timeAliveText.text = "TIME: " + FormatSeconds(PlayerManager.GetTimeAlive());
    }
    public void UpdateExpText()
    {
        float value = PlayerManager.instance.GetXpMultiplier();

        expMultiplierText.text = "Exp Multiplier: " + value + "x";
       // expMultiplierText.color = value > 1 ? highlightTextColor : commonTextColor;
    }
    public void UpdateRageText()
    {
        float time = Game_Manager.instance.gameRageTime - Game_Manager.instance.elapsedTime;
        string timeString = string.Format("{0:m\\:ss}", System.TimeSpan.FromSeconds((time > 0 ? time : 0)));

        if (time > 0)
        {
            rageText.text = "Monster Rage: " + timeString;
        }
        else
        {
            rageText.text = "Monster Rage Active!";
            rageText.color = time <= 0 ? highlightTextColor : commonTextColor;

        }
    }

    //public void UpdateBossSpawnText()
    //{
    //    if (bossSpawnText.gameObject.activeSelf)
    //    {

    //        float time = Game_Manager.instance.bossSpawnTime - Game_Manager.instance.elapsedTime;
    //        string timeString = string.Format("{0:m\\:ss}", System.TimeSpan.FromSeconds((time > 0 ? time : 0)));

    //        bossSpawnText.text = "Boss Spawn: " + timeString;

    //        if (time == 0)
    //            bossSpawnText.gameObject.SetActive(false);

    //    }
    //}

    public void UpdateFpsText()
    {

        fpsText.text = "Fps: " + Game_Manager.instance.GameFps().ToString("0");
    }
}
