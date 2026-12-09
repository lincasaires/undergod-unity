using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1_Controller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;

    private Animator anim;
    private float xDistanceThreshold = 28f; // Distância de detecção do jogador
    private float yDistanceThreshold = 5f; // Distância de detecção do jogador
    
    private Transform player; // Transform do jogador

    private float dashCooldownCountdown = 15f;
    private float dashCooldown = 15f;
    float xDistance = 0f;
    float yDistance = 0f;
    

    // Start is called before the first frame update
    private void Awake() {
        enemyManager._attributes = new EnemyAttributes(5f,10f,10000f);
        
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
        yDistance = Mathf.Abs(player.position.y - transform.position.y);

        // Verifica se a distância horizontal está abaixo do threshold
        if (xDistance < xDistanceThreshold && yDistance < yDistanceThreshold && dashCooldownCountdown <= 0)
        {   
            anim.SetTrigger("Dash");
            dashCooldownCountdown = dashCooldown;
        }

        if (enemyManager._attributes.health<=0){
            Die();
        }
    }
    void FixedUpdate(){
        dashCooldownCountdown -= Time.deltaTime;
    }
    void Die(){
        DataManager.instance.deadBosses[0] = true;
        //Game_Manager.instance.skillBars[0].SetActive(true);
        enemyManager.PlayBossDieEffect();
        BossMenuManager.instance.Activate(0);
        //Destroy(this.gameObject);
        Destroy(gameObject, 2);
    }

    
}
