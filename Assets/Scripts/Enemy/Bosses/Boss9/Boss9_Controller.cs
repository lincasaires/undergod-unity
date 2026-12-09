using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss9_Controller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    //[SerializeField] private GameObject staff;
    [SerializeField] private GameObject missileShooter;
    [SerializeField] private GameObject missilePrefab;
    
    [SerializeField] private ParticleSystem puffEffect;
    private Transform player;

    private float missileCooldownCountdown = 5f;
    public float missileCooldown = 3f;
    public float minMissileCooldown = .5f;
    //public float currentHp = .5f;
    private float inicialHp = 0;
    private bool isRaged = false;
    //private float inicialHp = 0;
    // private float changeAnchorCountdown =5f;


    void Start()
    {
        player = Game_Manager.instance.player.transform;

        //inicialHp = enemyManager._attributes.health;
        missileCooldownCountdown = missileCooldown;
        inicialHp = enemyManager.GetCurrentHP();

    }

    void Update()
    {

        MissileSkillCountdown();

       // currentHp = EnemySimulationWorld.Instance;

        //ChangeAnchor();
        
    }
    private void LateUpdate()
    {
        if (!isRaged && enemyManager.GetCurrentHP() <= inicialHp / 2)
        {
            isRaged = true;
            Debug.Log("Boss9 rage activated!");
            missileCooldown /= 2;
        }
    }
    void MissileSkillCountdown()
    {
        if (missileCooldownCountdown <= 0)
        {
            CastMissile();
            missileCooldownCountdown = missileCooldown;// * (enemyManager._attributes.health / (inicialHp*2)) + minMissileCooldown;
        }

        missileCooldownCountdown -= Time.deltaTime;
    }
    
    //void ChangeAnchor()
    //{
    //    changeAnchorCountdown += Time.deltaTime;
    //    if(changeAnchorCountdown >= 5)
    //    {
    //       // enemyManager.anchorFromTarget = Random.insideUnitCircle * Random.Range(300, 500);
    //        changeAnchorCountdown = 0f;

    //    }
    //}
  
    
    void CastMissile(){
        puffEffect.Play();
        float speed = 150f;
        GameObject missile = Instantiate(missilePrefab, missileShooter.transform.position, Quaternion.identity);
        if(missile != null){
                //PlayerController.instance.ThrowPlayerUp();
                missile.SetActive(true);
            //OldSoundManager.PlaySound(OldSoundManager.Sound.BulletLaunch, OldSoundManager.Volume.EffectVolume, missile.transform.position);
            SoundManager.Play(SoundId.BossCastMissile, Utils.GetPositionBetween(player.transform.position, transform.position,0.1f));
            Rigidbody2D missileRb = missile.GetComponent<Rigidbody2D>();
                        
                Vector2 direction = (player.position - missile.transform.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                

                missileRb.velocity = direction * speed;
                missile.transform.rotation = Quaternion.Euler(0, 0, angle -180);
                
        }
        
    }
   
}
