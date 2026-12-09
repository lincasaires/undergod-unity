using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss10_Controller : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private GameObject[] websPrefabs;

    private Transform player; // Transform do jogador

    private float changeAnchorCountdown = 5f;
    [SerializeField] private float webCooldown = 30f;
    private float webCooldownCountdown = 30f;

    private float inicialHp = 0;
    private bool isRaged = false;



    void Start()
    {
        webCooldownCountdown = webCooldown;
        player = Game_Manager.instance.player.transform;
        inicialHp = enemyManager.GetCurrentHP();

    }

    void Update()
    {

        ShootWeb();
        ChangeAnchor();
    }
    private void LateUpdate()
    {
        if (!isRaged && enemyManager.GetCurrentHP() <= inicialHp / 2)
        {
            isRaged = true;
            Debug.Log("Boss10 rage activated!");
            webCooldown /= 2;
        }
    }


    void ChangeAnchor()
    {
        changeAnchorCountdown += Time.deltaTime;
        if (changeAnchorCountdown >= 5)
        {
            //enemyManager.anchorFromTarget = Random.insideUnitCircle * Random.Range(300, 600);
            changeAnchorCountdown = 0f;

        }
    }
    void ShootWeb()
    {
        webCooldownCountdown -= Time.deltaTime;
        if (webCooldownCountdown <= 0)
        {
            GameObject web = Instantiate(websPrefabs[Random.Range(0, websPrefabs.Length)], player.transform.position, Quaternion.identity);
            web.SetActive(true);
            SoundManager.Play(SoundId.BossCastCobweb, web.transform.position);
            webCooldownCountdown = webCooldown;
        }
    }


}
