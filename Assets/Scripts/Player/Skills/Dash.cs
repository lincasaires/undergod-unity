using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Dash")]
public class Dash : Skill
{
    public float dashSpeed;

    public override bool HoldActivate(GameObject player)
    {
        if (!PlayerManager.instance.isBorning)
        {
            //CardSkillFunctions.instance.CastShurikenOnChance(player.transform.position, PlayerManager.instance.dashStartCastShurikenChance);
            CardSkillFunctions.instance.ShockWaveOnChance(PlayerManager.instance.shockWaveStartingDashChance);
            PlayerManager.instance.ghostTrailEffectEnabled = true;
            return CastDashSkill(player);

        }
        return false;
    }
    public override void WhileIsActive(GameObject player)
    {         
        if(PlayerManager.instance.isDashing){
            if(PlayerManager.instance.isFacingRight){
                if(PlayerController.instance.moveInputHorizontal > 0){
                    PlayerManager.instance.anim.SetTrigger("Dash");
                }
                else{
                    PlayerManager.instance.anim.SetTrigger("DashBack");
                }
            }
            else{
                if(PlayerController.instance.moveInputHorizontal > 0){
                    PlayerManager.instance.anim.SetTrigger("DashBack");
                }
                else{
                    PlayerManager.instance.anim.SetTrigger("Dash");
                }
            }

        }
    }

    public override void BeginCooldown(GameObject player)
    {
        PlayerManager.instance.rb.gravityScale = PlayerManager.instance.originalGravityScale;
        PlayerManager.instance.ghostTrailEffectEnabled = false;
        //PlayerManager.instance.rb.gravityScale = PlayerManager.instance.originalGravityScale;
        SkillsMono.instance.TurnIsDashing(.5f, false);

        PlayerManager.instance.anim.SetBool("isDashing", false);
        PlayerManager.instance.anim.ResetTrigger("Dash");
        PlayerManager.instance.anim.ResetTrigger("DashBack");

        CardSkillFunctions.instance.ShockWaveOnChance(PlayerManager.instance.shockWaveDashChance);
        CardSkillFunctions.instance.CastShurikenOnChance(player.transform.position, PlayerManager.instance.dashCastPentagramChance);
        player.GetComponent<PlayerController>().acceleration = 1;
    }


    bool CastDashSkill(GameObject player)
    {
        PlayerManager.instance.anim.SetBool("isDashing", true);
        float invulnerabilityTime = (GetActiveTime() + .1f) / (1 + PlayerManager.instance.receiveDmgCooldown);
        invulnerabilityTime = PlayerManager.instance.receiveDmgCooldown > 2 ? (invulnerabilityTime/2):invulnerabilityTime;

        PlayerManager.instance.IncreaseReceiveDamageCooldown(invulnerabilityTime);
       // PlayerManager.instance.rb.gravityScale = 0;

        if (player.GetComponent<Rigidbody2D>().velocity.x > 0)
        {
            if (player.transform.rotation.y == 0)
                PlayerManager.instance.anim.SetTrigger("Dash");
            else
                PlayerManager.instance.anim.SetTrigger("DashBack");
        }
        else
        {
            if (player.transform.rotation.y == 0)
                PlayerManager.instance.anim.SetTrigger("DashBack");
            else
                PlayerManager.instance.anim.SetTrigger("Dash");
        }


        PlayerManager.instance.isDashing = true;
        SkillsMono.instance.CastDashSkill(dashSpeed, GetActiveTime());

        if (PlayerController.instance.moveInputVertical != 0)
        {
            AddYVelocity(player);
        }
        else if (!PlayerManager.instance.playerWings.activeSelf)
        {
            PlayerManager.instance.rb.gravityScale = 0;
        }
        OldSoundManager.PlaySound(OldSoundManager.Sound.PlayerDash, OldSoundManager.Volume.EffectVolume, Game_Manager.instance.player.transform.position);
        return true;
    }
    void AddYVelocity(GameObject player){
        Vector2 velocityDirection = new Vector2(0f, PlayerController.instance.moveInputVertical);
        velocityDirection.Normalize();
        if (PlayerManager.instance.rb.velocity.y > 0) // se o player esta subindo
        {
            if(velocityDirection.y > 0)
            {
                PlayerManager.instance.rb.AddForce(velocityDirection* (PlayerManager.instance.playerAttributes.MoveSpeed * 50 / (1+PlayerManager.instance.rb.velocity.y/20)));
            }
            else
            {
                PlayerManager.instance.rb.velocity = new Vector2(PlayerManager.instance.rb.velocity.x, velocityDirection.y * PlayerController.instance.acceleration * (80 + PlayerManager.instance.playerAttributes.MoveSpeed * .1f));
            }

        }
        else //se player esta caindo
        {
            if(velocityDirection.y < 0)
            {
                PlayerManager.instance.rb.AddForce(velocityDirection* PlayerManager.instance.playerAttributes.MoveSpeed * .05f);
                if (!PlayerManager.instance.playerWings.activeSelf)
                {
                    PlayerManager.instance.rb.gravityScale = 0;
                }
            }
            else
            {
                PlayerManager.instance.rb.velocity = new Vector2(PlayerManager.instance.rb.velocity.x, velocityDirection.y * PlayerController.instance.acceleration * (80 + PlayerManager.instance.playerAttributes.MoveSpeed * .1f));
            }

        }

    }

    //void RotateToMousePos(GameObject player){
    //    Vector3 direction = PlayerController.instance.mousePos - player.transform.position;
    //    // Calcula o ângulo da rotação em graus
    //    float angle = Mathf.Atan2(direction.y, player.transform.rotation.y >= 0? direction.x : -direction.x) * Mathf.Rad2Deg;

    //    // Calcula a rotação desejada
    //    Quaternion targetRotation = Quaternion.AngleAxis(angle, Vector3.forward);
    //    targetRotation = Quaternion.Euler(targetRotation.x, player.transform.rotation.eulerAngles.y, targetRotation.eulerAngles.z);

    //    // Aplica a rotação suavemente usando Lerp
    //    //player.transform.rotation = Quaternion.Lerp(player.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    //    player.transform.rotation = targetRotation; //Quaternion.Lerp(player.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);   
    //}
    //void ResetPlayerRotation(GameObject player){
    //    player.transform.rotation = Quaternion.Euler(0f, player.transform.rotation.eulerAngles.y, 0f);
    //}
}
