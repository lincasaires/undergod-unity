using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowPlayerUp : MonoBehaviour
{
    private LayerMask enemyLayer;
    private float throwCountdown = 0;
    public float throwCooolDown = 1f;
    public float throwForce = 20f;

    void Start()
    {
        enemyLayer = Game_Manager.instance.enemyLayer;
    }
    private void FixedUpdate()
    {
        throwCountdown -= Time.deltaTime;

    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
        bool isAvailableCollider = ((enemyLayer.value & (1 << collider.gameObject.layer)) != 0) || collider.CompareTag("Cross");
        bool colliderIsAbovePlayer = collider.transform.position.y - Game_Manager.instance.player.transform.position.y > 30;
        if (isAvailableCollider && !colliderIsAbovePlayer && PlayerController.instance.moveInputVertical >= 0)
        {
            if (!collider.gameObject.CompareTag("EnemyWeaponCollider") && throwCountdown <= 0)
            {
                throwCountdown = throwCooolDown;
                AddForcePlayerUp(throwForce);
              //  AddForcePlayerBack(throwForce, (PlayerManager.instance.transform.position - transform.position).normalized);
            }


        }

    }
    public void AddForcePlayerUp(float throwForce)
    {

        //if (!PlayerManager.instance.isDashing)
        //{
        if (Input.GetAxis("Vertical") >= 0 && PlayerManager.instance.rb.velocity.y <= 0 && PlayerController.instance._attack.currentAttackType != BasicAttack.AttackType.Up)
        {
            PlayerManager.instance.rb.velocity = new Vector2(PlayerManager.instance.rb.velocity.x, throwForce);

        }
        //PlayerManager.instance.rb.AddForce(new Vector2(0, throwForce));
        //}

    }
    public void AddForcePlayerBack(float throwForce, Vector2 direction)
    {



        PlayerManager.instance.rb.velocity += direction * throwForce;




    }

}
