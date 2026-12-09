using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/DoubleJump")]

public class DoubleJump : Skill
{
    //float fallFlyForce = 80f;
    public override bool Activate(GameObject player)
    {
        if (player.GetComponent<Rigidbody2D>().velocity.y < 0 && PlayerController.instance.moveInputVertical >= 0)
        {
            player.GetComponent<Rigidbody2D>().velocity = new Vector2(player.GetComponent<Rigidbody2D>().velocity.x, 0f);

        }
        return base.Activate(player);
    }
    public override bool HoldActivate(GameObject player)
    {
        if (!PlayerManager.instance.isDashing || PlayerManager.instance.rb.velocity.y < 150)
        {
            PlayerManager.instance.isFlying = true;
            PlayerManager.instance.playerWings.SetActive(true);
            float inputVertical = PlayerController.instance.moveInputVertical;
            if (inputVertical >= 0) inputVertical = 1;
            PlayerManager.instance.rb.AddForce(Vector2.up * inputVertical * 2500);
            float maxFlySpeed = 10 + PlayerManager.instance.flyForce;
            // Limita a velocidade máxima (apenas no eixo Y)
            if (Mathf.Abs(PlayerManager.instance.rb.velocity.y) > 2 * maxFlySpeed)
            {
                PlayerManager.instance.rb.velocity = new Vector2(PlayerManager.instance.rb.velocity.x, Mathf.Sign(PlayerManager.instance.rb.velocity.y) * (2 * maxFlySpeed));
            }
            if (PlayerManager.instance.rb.velocity.y > maxFlySpeed)
            {
                PlayerManager.instance.rb.velocity = new Vector2(PlayerManager.instance.rb.velocity.x, Mathf.Sign(PlayerManager.instance.rb.velocity.y) * maxFlySpeed);
            }

        }
        return true;

    }
    //public override bool HoldActivate(GameObject player)
    //{
    //    PlayerManager.instance.isFlying = true;
    //    //PlayerEffectManager.doubleJumpDustPsStatic.Play();
    //    PlayerManager.instance.playerWings.SetActive(true);
    //    if (PlayerController.instance.moveInputVertical >= 0)
    //    {
    //        if (player.GetComponent<Rigidbody2D>().velocity.y < 0)
    //        {
    //            player.GetComponent<Rigidbody2D>().velocity = new Vector2(player.GetComponent<Rigidbody2D>().velocity.x, 0f);
    //        }


    //        player.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, PlayerManager.instance.flyForce), ForceMode2D.Impulse);
    //        //PlayerManager.instance.anim.SetBool("isFlyingUp", true);
    //    }
    //    else
    //    {
    //        if (player.GetComponent<Rigidbody2D>().velocity.y > 0)
    //        {
    //            player.GetComponent<Rigidbody2D>().velocity = new Vector2(player.GetComponent<Rigidbody2D>().velocity.x, 0f);
    //        }

    //        player.GetComponent<Rigidbody2D>().AddForce(new Vector2(0, -PlayerManager.instance.flyForce / 2), ForceMode2D.Impulse);
    //        //PlayerManager.instance.anim.SetBool("isFlyingUp", false);

    //    }
    //    //SoundManager.PlaySound(SoundManager.Sound.PlayerDoubleJump,SoundManager.Volume.EffectVolume, Game_Manager.instance.player.transform.position, true);
    //    return true;

    //}


    public override void BeginCooldown(GameObject player)
    {
        PlayerManager.instance.isFlying = false;
        //PlayerManager.instance.playerWings.SetActive(false);
        PlayerEffectManager.doubleJumpDustPsStatic.Stop();
    }

}
