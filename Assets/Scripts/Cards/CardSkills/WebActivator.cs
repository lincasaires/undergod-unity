using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebActivator : MonoBehaviour
{
    private float desiredScale;
    private float minDistanceFromMonsters;
    public WeaponAllCollisionDetector collider;

    private HashSet<int> monstersInWeb;
    private EnemySimulationWorld enemySimulationWorld;
    private void Start()
    {
        enemySimulationWorld = EnemySimulationWorld.Instance;
    }
    private void OnEnable()
    {
        monstersInWeb = new HashSet<int>();
        desiredScale = PlayerManager.instance.webScale;
        minDistanceFromMonsters = desiredScale * 8.75f;
        collider.radius = desiredScale * 8.75f;
        InitializeWeb();
        StartScaleAnimation();
        //Invoke("StartUnscaleAnimation", AllPlayerSkills.instance.cobWeb.GetActiveTime() + 1);
    }
    private void LateUpdate()
    {
        FreezePlayer();
    }
    bool playerIsFree;
    private void FreezePlayer()
    {
        if (!canFreeze)
            return;


        float distance = Vector2.Distance(transform.position, Game_Manager.instance.player.transform.position);
        if (distance <= minDistanceFromMonsters * 0.3f)
        {
            playerIsFree = false;
            PlayerManager.instance.webDmgMultiplier = PlayerManager.instance.webUltimate;
            Game_Manager.instance.player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
            Debug.Log("freezing");
        }
        else
        {
            if (!playerIsFree)
            {
                UnfreezePlayer();
            }
            playerIsFree = true;
        }


    }
    private void UnfreezePlayer()
    {
        PlayerManager.instance.webDmgMultiplier = 0;

        Rigidbody2D rb = Game_Manager.instance.player.GetComponent<Rigidbody2D>();

        // Remove travas de posição, mantendo apenas FreezeRotation
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Debug.Log("unfreezing");

        // Gambiarra: aplica rotação e volta para 0
        Transform playerTransform = rb.gameObject.transform;
        playerTransform.Rotate(0f, 0f, 1f);   // gira 1 grau no eixo Z
        playerTransform.rotation = Quaternion.identity; // volta para rotação original
    }



    private bool canFreeze = false;
    public void FreezeEnemiesAround(int id)
    {
        if (canFreeze)
        {
            enemySimulationWorld.isFrozen[id] = 1;
            monstersInWeb.Add(id);
        }
    }
    private void UnfreezeEnemiesAround()
    {
        foreach (int id in monstersInWeb)
        {

            UnfreezeEnemie(id);


        }
        monstersInWeb.Clear();
    }

    private void UnfreezeEnemie(int id)
    {
        enemySimulationWorld.isFrozen[id] = 0;
    }
    public void UpdatePosition()
    {
        float distanceXFromPlayer;
        distanceXFromPlayer = transform.position.x - Game_Manager.instance.player.transform.position.x;
        if (Mathf.Abs(distanceXFromPlayer) >= 415)
        {
            if (distanceXFromPlayer >= 0)
            {
                transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + 280f, transform.position.y);
            }
            else
            {
                transform.position = new Vector2(Game_Manager.instance.player.transform.position.x + -280f, transform.position.y);
            }

        }
    }


    private void InitializeWeb()
    {
        //canFreezeEnemies = true;
        monstersInWeb = new HashSet<int>();
        transform.localScale = Vector2.zero;
        transform.position = PlayerController.instance.mousePos;
        // Gera um valor aleatório entre 0 e 360
        float randomRotation = Random.Range(0f, 360f);

        // Rotaciona o objeto ao redor do eixo Z
        transform.rotation = Quaternion.Euler(0f, 0f, randomRotation);
    }
    private void StartScaleAnimation()
    {
        // Define o alvo final da escala (o dobro da escala inicial)
        Vector3 targetScale = new Vector2(desiredScale, desiredScale);

        // Inicia a animação de escala com o LeanTween
        LeanTween.scale(transform.gameObject, targetScale, .8f)
            .setEase(LeanTweenType.easeOutQuad).setOnComplete(OnScaleComplete); // Chama o método OnScaleComplete quando a animação terminar
    }
    void OnScaleComplete()
    {
        canFreeze = true;
    }
    public void StartUnscaleAnimation()
    {
        canFreeze = false;
        UnfreezeEnemiesAround();
        UnfreezePlayer();
        // Define o alvo final da escala (o dobro da escala inicial)
        Vector3 targetScale = new Vector2(0f, 0f);

        // Inicia a animação de escala com o LeanTween
        LeanTween.scale(transform.gameObject, targetScale, .4f)
            .setEase(LeanTweenType.easeOutQuad) // Define a curva de easing para a animação
            .setOnComplete(DisableWeb); // Chama o método OnScaleComplete quando a animação terminar
    }

    private void DisableWeb()
    {
        gameObject.SetActive(false);
    }
}
