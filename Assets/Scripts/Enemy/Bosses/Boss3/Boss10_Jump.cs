using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss10_Jump : MonoBehaviour
{
    [SerializeField]private Rigidbody2D rb;

    // public void Jump(float jumpForce){
    //     rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
    // }
    private Vector2 jumpForceVector = new Vector2(0, 0);

    public void JumpEvent(float jumpForce){
        jumpForceVector.y = jumpForce;
        float distanceY = Game_Manager.instance.player.transform.position.y - transform.position.y;
        jumpForce *= distanceY > 0 ? (distanceY + 20) : 1;
        rb.AddForce(jumpForceVector, ForceMode2D.Impulse);
        OldSoundManager.PlaySound(OldSoundManager.Sound.PlayerDoubleJump,OldSoundManager.Volume.EffectVolume, 1.2f, transform.position, true);
    }
}
