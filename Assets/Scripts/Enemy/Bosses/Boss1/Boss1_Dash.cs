using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1_Dash : MonoBehaviour
{
    private float dashSpeed = 500f;
    private Rigidbody2D rb;

    
    private float dashDuration = 0.15f;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
       
    }

    public void Dash(){
        if(transform.rotation.y == 0){
            rb.velocity = Vector2.right * dashSpeed;
        }
        else{
            rb.velocity = Vector2.left * dashSpeed;
        }
        OldSoundManager.PlaySound(OldSoundManager.Sound.PlayerDash, OldSoundManager.Volume.EffectVolume, transform.position);
        Invoke("StopDashing", dashDuration);
    }

    void StopDashing(){
        rb.velocity = new Vector2(0f,0f);
    }
}
