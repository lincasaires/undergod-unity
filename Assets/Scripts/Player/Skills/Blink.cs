using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Blink")]

public class Blink : Skill
{
    public float teleportDistance = 1.0f;
     public float stopTimeSpeed = 1.0f;
     public float stopTimeCoolDown = 1.0f;
    private Vector3 playerInicialScale;
    
    public override bool HoldActivate(GameObject player)
    {
        //PlayBlinkSparks(0);
        if (!PlayerManager.instance.isBorning)
        {
            return CastBlink(player);

        }
            return false;
    }

    bool CastBlink(GameObject player){
        if(DataManager.instance.deadBosses[1] && !PlayerManager.instance.isDead){
            playerInicialScale = player.transform.localScale;
            //PlayerEffectManager.blinkDustEmissor.enabled = true;
            OldSoundManager.PlaySound(OldSoundManager.Sound.PlayerBlink, OldSoundManager.Volume.EffectVolume, Game_Manager.instance.player.transform.position);
            PlayerManager.instance.isBlinking = true;
            LeanTween.scale(player, Vector2.zero, GetActiveTime()).setEase(LeanTweenType.easeOutQuad).setOnComplete(ReScale);
            LeanTween.move(player, PlayerController.instance.mousePos, GetActiveTime()).setEase(LeanTweenType.easeInOutBack);
            PlayerManager.instance.rb.velocity = new Vector2(PlayerManager.instance.rb.velocity.x, 20f);
        return true;
        }
        return false;
    }
    
    public override void BeginCooldown(GameObject player)
    {
        //PlayBlinkSparks(1);
        SkillsMono.instance.TurnIsBlinking(1f, false);
        CardSkillFunctions.instance.ShockWaveOnChance(PlayerManager.instance.shockWaveBlinkChance);
        CardSkillFunctions.instance.CastLightningBoltOnChance(new Vector2(player.transform.position.x, 0f), PlayerManager.instance.blinkCastLightningChance, false);

    }
    private void ReScale()
    {
        LeanTween.scale(Game_Manager.instance.player, playerInicialScale, GetActiveTime() * 3).setEase(LeanTweenType.easeOutQuad);
    }


    private void PlayBlinkSparks(int index)
    {
        PlayerEffectManager.blinkDustPsStatic[index].Play();
    }

    
}
