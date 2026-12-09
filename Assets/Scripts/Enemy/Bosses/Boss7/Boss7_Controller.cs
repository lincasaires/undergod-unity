using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss7_Controller : MonoBehaviour
{    
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private GameObject laserEye;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite laserSprite;
    private Animator anim;
    private string skill1AnimName = "Skill1";


    //private float laserBeamCooldownCountdown = 15f;
    [SerializeField]private float laserBeamCooldown = 20f;
    //[SerializeField]private float laserBeamDuration;

    [SerializeField]private float rotationSpeed = 5f;



    void Start()
    {
        anim = GetComponent<Animator>();
        
        Invoke("EnableLaserEyes",laserBeamCooldown);
    }
  

   

    void EnableLaserEyes(){
        anim.SetTrigger(skill1AnimName);
        Invoke("EnableLaserEyes", laserBeamCooldown);
    }

    void DisableLaserEyes(){
        laserEye.SetActive(false);
        Invoke("EnableLaserEyes",laserBeamCooldown);
    }

  

    private void RotateToPlayer(){
        // Calcule a direção do jogador em relação ao objeto
        Vector3 directionToPlayer = Game_Manager.instance.player.transform.position - transform.position;

        // Calcule o ângulo de rotação em graus
        float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;

        // Interpole suavemente a rotação atual do objeto para o novo ângulo
        float smoothedAngle = Mathf.LerpAngle(transform.eulerAngles.z, angle, rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, smoothedAngle);

    }
  
    
}
