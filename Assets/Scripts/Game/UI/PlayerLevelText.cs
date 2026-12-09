using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerLevelText : MonoBehaviour
{
    public TextMeshProUGUI playerLevelText;

    private void Start() {
        playerLevelText.text = "Level: " + (PlayerManager.instance.playerAttributes.playerLvl >= PlayerAttributes.MaxLevel ? "MÁX" : PlayerManager.instance.playerAttributes.playerLvl);
    }
}
