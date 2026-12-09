using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss2_Controlller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    private Animator anim;
    private Transform player; 
    private IEnumerator coroutine;
    public ParticleSystem dustPs;

    private float teleportCooldownCountdown = 5f;
    private float teleportCooldown = 10f;
    private float initialHp = 10f;
    
    private void Awake() {
        
        enemyManager._attributes = new EnemyAttributes(-5f,15f,15000f);
    }
    void Start()
    {
        player = Game_Manager.instance.player.transform;
        anim = GetComponent<Animator>();
        //enemyManager.xp = enemyManager._attributes.health;
        initialHp = enemyManager._attributes.health;

        coroutine = WaitForLand();
    }

    void Update()
    {
        if (teleportCooldownCountdown <= 0)
        {   
            anim.SetTrigger("Blink");
            teleportCooldownCountdown = teleportCooldown;
        }

        if (enemyManager._attributes.health<=initialHp/2){
            teleportCooldown = 1f;
        }

        if (transform.position.y > 80 && coroutine != null)
        {
            StartCoroutine(coroutine);
            coroutine = null;
        }

        if (enemyManager._attributes.health<=0){
            Die();
        }
    }
    void FixedUpdate(){
        teleportCooldownCountdown -= Time.deltaTime;
    }
    void Die(){
        DataManager.instance.deadBosses[1] = true;
        //Game_Manager.instance.skillBars[1].SetActive(true);

        enemyManager.PlayBossDieEffect();
        BossMenuManager.instance.Activate(1);
        //Destroy(this.gameObject);
        Destroy(gameObject, 2);
    }

     private IEnumerator WaitForLand()
    {
        while (transform.position.y > 0)
        {
            yield return null;
        }
        coroutine = WaitForLand();
        GetComponent<Rigidbody2D>().gravityScale = 20;
        OldSoundManager.PlaySound(OldSoundManager.Sound.HardLand, OldSoundManager.Volume.EffectVolume, transform.position);
        dustPs.Play();
       // CameraManager.instance.ShakeCamera(5f, 0.8f, false);
    }

    
}
