using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Skills/LightningBolt")]


public class LightningBolt : Skill
{
    public override bool HoldActivate(GameObject player)
    {
        if (CanCast())
        {
            CastLightningBolt(player);
            //CastShockWave();
            PlayerManager.instance.isLightningBoltActive = true;
            return true;
        }
        return false;
    }

    public override void BeginCooldown(GameObject player)
    {

        PlayerManager.instance.isLightningBoltActive = false;

    }

    private void CastLightningBolt(GameObject player)
    {
        Vector2 position = PlayerController.instance.mousePos;
        GameObject lightningBolt = LightningBoltPool.instance.GetPooledLightningBolt(LightningBoltPool.instance.GetLightningSide(position.x),false);
        if (lightningBolt == null)
        {
            lightningBolt = LightningBoltPool.instance.NewLightningBolt();
        }
        lightningBolt.transform.position = new Vector2(position.x, 0);
        lightningBolt.SetActive(true);

        CardSkillFunctions.instance.CastExtraLightningBolt(player);
    }
    private void ForceCastLightningBolt(GameObject player)
    {
        Vector2 position = PlayerController.instance.mousePos;
        GameObject lightningBolt = LightningBoltPool.instance.GetPooledLightningBolt(LightningBoltPool.instance.GetLightningSide(position.x), false);
        if (lightningBolt != null)
        {
            lightningBolt.transform.position = new Vector2(position.x, 0);
            lightningBolt.SetActive(true);
        }
        CardSkillFunctions.instance.CastExtraLightningBolt(player);
    }

    public override void ActivateEquipment()
    {
        PlayerManager.instance.swordCableSpriteRenderer.material = PlayerManager.instance.thunderSwordMaterial;
        PlayerManager.instance.swordBladeSpriteRenderer.material = PlayerManager.instance.thunderSwordMaterial;
    }



}
