using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordScript : MonoBehaviour
{
    public static SwordScript instance;
    public float rotationSpeed = 5f;
    public Animator anim;
    public Vector2 swordUpPos = new Vector2(-0.11f, 1.78f);
    public float swordUpRotation = 30;
    public Vector2 swordBackPos = new Vector2(-0.11f, 1.78f);
    public float swordBackRotation = 30;
    public Vector2 swordFrontPos = new Vector2(-0.11f, 1.78f);
    public float swordFrontRotation = 30;
    public Vector2 swordDownPos = new Vector2(-0.11f, 1.78f);
    public float swordDownRotation = 30;

    private void Awake()
    {
        if (instance==null)
        {
            instance = this;
        }
    }
    void Update()
    {
        //attackCountdown -= Time.deltaTime;
        //if (IsTryingToAttack() && CanAttack())
        //{
        //   // Attack();
        //}
        //else 
        if(!isAttacking)
        {
            IdleSwordAnimation();

        }
        //RotateAgainstMouse();
    }

    private void IdleSwordAnimation()
    {
        if (PlayerManager.instance.isBorning)
        {
            PutSwordDown();
        }
        else if (PlayerManager.instance.IsMovingBack() && PlayerManager.instance.isDashing)
        {
            PutSwordFront();
        }
        else if (PlayerManager.instance.isDashing)
        {
            PutSwordBack();
        }
        else
        {
            PutSwordUp();
        }
    }

    private void PutSwordBack()
    {
        float angle = swordBackRotation;
        Vector2 targetPos = swordBackPos;
        ChangeSwordRotation(angle, 2f);
        ChangeSwordPosision(targetPos, 2f);
               
    }

    private void PutSwordFront()
    {
        float angle = swordFrontRotation;
        Vector2 targetPos = swordFrontPos;
        ChangeSwordRotation(angle, 1f);
        ChangeSwordPosision(targetPos,1);
    }

    private void PutSwordUp()
    {
        float angle = swordUpRotation;
        Vector2 targetPos = swordUpPos;
        ChangeSwordRotation(angle, 1);
        ChangeSwordPosision(targetPos,1);
    }
    private void PutSwordDown()
    {
        float angle = swordDownRotation;
        Vector2 targetPos = swordDownPos;
        ChangeSwordRotation(angle, 1);
        ChangeSwordPosision(targetPos, 1);
    }
    private void ChangeSwordPosision(Vector2 targetPos, float velocityMultiplier)
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, rotationSpeed * velocityMultiplier * Time.deltaTime);
    }
    private void ChangeSwordRotation(float angle, float velocityMultiplier)
    {
        if (!PlayerManager.instance.isFacingRight)
        {
            angle *= -1;
        }


        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed*  velocityMultiplier * Time.deltaTime);
    }

    private void RotateAgainstMouse()
    {
        
        Vector2 directionToMouse = (PlayerController.instance.mousePos - transform.position).normalized;

        // Calcula a direção oposta ao mouse.
        Vector2 directionAwayFromMouse = -directionToMouse;

        // Calcula o ângulo entre o eixo Y do objeto e a direção oposta ao mouse.
        float angle = Mathf.Atan2(directionAwayFromMouse.y, directionAwayFromMouse.x) * Mathf.Rad2Deg;

        // Subtrai 90 graus para alinhar o objeto ao eixo Y inicial (virado para cima).
        angle -= 90;

        // Suaviza a rotação do objeto para a direção calculada.
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
        transform.rotation = targetRotation;//Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    private void RotateToMouse()
    {
        Vector2 directionToMouse = (PlayerController.instance.mousePos - transform.position).normalized;

        Vector2 directionAwayFromMouse = directionToMouse;

        float angle = Mathf.Atan2(directionAwayFromMouse.y, directionAwayFromMouse.x) * Mathf.Rad2Deg;

        angle -= 90;

        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
    //private float attackCountdown = 0f;
    public bool isAttacking = false;
    public void Attack()
    {
            isAttacking = true;
            //attackCountdown = PlayerManager.instance.basicAttackCooldown;
            ExecuteAttack();
        
    }

    private bool IsTryingToAttack()
    {
        return Input.GetAxis("Fire1") != 0;
    }
    //private bool CanAttack()
    //{
    //    return attackCountdown <= 0;
    //}

    private void ExecuteAttack()
    {
        RotateAgainstMouse();
        anim.SetTrigger("Attack");
        //Invoke("RotateToMouse", attackCooldown / 3);
    }

    
   
}
