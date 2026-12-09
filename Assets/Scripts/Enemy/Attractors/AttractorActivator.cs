using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttractorActivator : MonoBehaviour
{
    [HideInInspector]public Dictionary<Transform,int> points = new Dictionary<Transform,int>();
    [HideInInspector]public List<Transform> pointList = new List<Transform>();
    private Rigidbody2D rb;
    public float moveSpeed = 50;
    public float qntEnemiesPerPoint = 3;
    public float cooldownToAttract = .5f;
    private float attractCooldownCountdown = 0.5f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Obtém todos os filhos do objeto pai e adiciona-os à lista
        transform.position = Game_Manager.instance.player.transform.position;
        attractCooldownCountdown = cooldownToAttract;
        InitializePoints();
        Debug.Log("Attractor");
        
        
    }
    private void FixedUpdate() {
        
        Move(Game_Manager.instance.player.transform);
    }
    private void Update() {
        attractCooldownCountdown -= Time.deltaTime;
        
    }
    private void LateUpdate() {
        if(attractCooldownCountdown <= 0){
            AttractEnemies();
            Debug.Log("attr");
            attractCooldownCountdown = cooldownToAttract;
        }
        
        // // Obtém a altura da câmera (tamanho ortográfico)
        // float cameraHeight = Game_Manager.instance.mainCamera.orthographicSize * 2f;

        // // Obtém a largura da câmera (com base na proporção de tela)
        // float cameraWidth = cameraHeight * Game_Manager.instance.mainCamera.aspect;

        // // Exibe as dimensões no console
        // Debug.Log("Altura da Câmera: " + cameraHeight);
        // Debug.Log("Largura da Câmera: " + cameraWidth);
    }
    void InitializePoints(){
        foreach (Transform child in transform)
        {
            points.Add(child,0);
            pointList.Add(child);
        }
    }
    void AttractEnemies(){
        foreach(Transform point in pointList){
                ChangeEnemyFollowTargetTo(point);
                points[point] = 0; 
        }
    }

    void ChangeEnemyFollowTargetTo(Transform point){
        //foreach(Transform enemy in EnemyPoolManager.currentPool.transform){
        //    if(enemy.gameObject.activeSelf){
                
        //        if(enemy.GetComponent<EnemyManager>()!= null && enemy.GetComponent<EnemyManager>().GetTargetToFollow() == Game_Manager.instance.player.transform){
        //            if(points[point] >= qntEnemiesPerPoint){
        //                return;
        //            }
        //            points[point]++;
        //            enemy.GetComponent<EnemyManager>().targetToFollow = point;
        //        }
        //    }
        //}
        //foreach (EnemyManager enemyManager in EnemyPoolManager.instance.allEnemiesList)
        //{
        //    if (enemyManager.gameObject.activeSelf)
        //    {
        //        if (enemyManager != null && enemyManager.GetTargetToFollow() == Game_Manager.instance.player.transform)
        //        {
        //            if (points[point] >= qntEnemiesPerPoint)
        //            {
        //                return;
        //            }
        //            points[point]++;
        //            enemyManager.targetToFollow = point;
        //        }
        //    }
        //}
    }

    public void Move(Transform targetToFollow){
        Vector2 direction = targetToFollow.position - transform.position;

        direction.Normalize();
        Vector2 smoothDirection = Vector2.Lerp(rb.velocity, direction * moveSpeed, 10 * Time.deltaTime);
        rb.velocity = smoothDirection;
    }
}

