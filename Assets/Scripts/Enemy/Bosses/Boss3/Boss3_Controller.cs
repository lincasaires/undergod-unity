using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss3_Controller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;

    private Animator anim;
    private float distanceThreshold = 38f; // Distância de detecção do jogador
    private float xDistance = 0f;
    private Transform player; // Transform do jogador

    private float jumpCooldownCountdown = 5f;
    private float jumpCooldown = 5f;
    

    // Start is called before the first frame update
    private void Awake() {
        
        enemyManager._attributes = new EnemyAttributes(10f,10f,15000f);
    }
    void Start()
    {
        player = Game_Manager.instance.player.transform;
        anim = GetComponent<Animator>();
        //enemyManager.xp = enemyManager._attributes.health;
    }

    // Update is called once per frame
    void Update()
    {
        // Calcula a distância horizontal entre o inimigo e o player
        xDistance = Mathf.Abs(player.position.x - transform.position.x);

        // Verifica se a distância horizontal está abaixo do threshold
        if (xDistance < distanceThreshold && jumpCooldownCountdown <= 0)
        {   
            anim.SetTrigger("Jump");
            
            jumpCooldownCountdown = jumpCooldown;
        }

        if (enemyManager._attributes.health<=0){
            Die();
        }
    }
    void FixedUpdate(){
        jumpCooldownCountdown -= Time.deltaTime;
    }
    void Die(){
        DataManager.instance.deadBosses[2] = true;
        enemyManager.PlayBossDieEffect();
        BossMenuManager.instance.Activate(2);
        //Destroy(this.gameObject);
        Destroy(gameObject, 2);
    }
}
