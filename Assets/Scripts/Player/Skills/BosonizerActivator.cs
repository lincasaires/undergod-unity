using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

public class BosonizerActivator : MonoBehaviour
{
    //public Animator bosonBoxAnimator;
    //public GameObject light;
    [Header("Configurações de Movimento")]
    public Transform targetToFollow;
    public float baseSpeed = 3f;
    public float rotationSpeed = 180f;

    private bool isActive = false;

    private Vector3 initialScale;

    private LTDescr currentTween;

    // Inimigos atualmente bosonizados por este objeto
    private readonly List<int> bosonizedEnemies = new List<int>();

    // Resultado reutilizável da consulta ao SpatialGrid
    private NativeList<int> enemiesInside;


    private void Awake()
    {
        initialScale = transform.localScale;

        enemiesInside = new NativeList<int>(
            128,
            Allocator.Persistent
        );
        //bosonBoxAnimator.enabled = false;
        //light.SetActive(false);
    }


    private void Update()
    {
        if (!isActive)
        {
            FollowPlayer();
            RotateObject();
            return;
        }

        UpdateBosonizedEnemies();
    }


    // =========================================================
    // MOVIMENTO
    // =========================================================

    private void FollowPlayer()
    {
        if (targetToFollow == null)
            return;

        float distance =
            Vector3.Distance(
                transform.position,
                targetToFollow.position
            );

        float speed = baseSpeed + distance;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetToFollow.position,
            speed * Time.deltaTime
        );
    }


    private void RotateObject()
    {
        transform.Rotate(
            Vector3.forward,
            rotationSpeed * Time.deltaTime
        );
    }


    // =========================================================
    // BOSONIZAÇÃO
    // =========================================================

    private void UpdateBosonizedEnemies()
    {
        EnemySimulationWorld world =
        EnemySimulationWorld.Instance;

        if (world == null || world.enemyCount == 0)
            return;

        // =====================================================
        // CONFIGURAÇÃO EXATA DO QUADRADO
        // =====================================================

        float2 center = new float2(
            transform.position.x,
            transform.position.y
        );

        // O tamanho real da área de bosonificação é definido
        // diretamente pelo bosonizerScale.
        float size = PlayerManager.instance.bosonizerScale * 2;

        float2 halfSize = new float2(
            size * 0.5f,
            size * 0.5f
        );

        float rotation = transform.eulerAngles.z;
        if (PlayerManager.instance.bosonJailBox)
        {
            world.SetBosonizerBounds(
        center,
        halfSize,
        rotation);

        }



        // =====================================================
        // BUSCA AMPLA
        // =====================================================
        // Usamos o círculo circunscrito ao quadrado apenas
        // para encontrar candidatos.
        //
        // O teste exato do quadrado será feito posteriormente.
        // =====================================================

        float searchRadius =
            math.sqrt(2f) * size * 0.5f;

        world.GetEnemiesInRadius(
            center,
            searchRadius,
            enemiesInside
        );


        // =====================================================
        // ADICIONA NOVOS INIMIGOS
        // =====================================================

        for (int i = 0; i < enemiesInside.Length; i++)
        {
            int enemyId = enemiesInside[i];

            if (enemyId < 0 || enemyId >= world.enemyCount)
                continue;

            // Teste EXATO contra os limites do quadrado.
            bool inside =
                EnemySimulationWorld.IsPointInsideBox(
                    world.positions[enemyId],
                    center,
                    halfSize,
                    rotation
                );

            if (!inside)
                continue;

            if (world.isBosonized[enemyId] == 1)
                continue;

            world.isBosonized[enemyId] = 1;

            bosonizedEnemies.Add(enemyId);
        }


        // =====================================================
        // REMOVE OS QUE SAÍRAM
        // =====================================================

        for (int i = bosonizedEnemies.Count - 1; i >= 0; i--)
        {
            int enemyId = bosonizedEnemies[i];

            // O inimigo pode ter sido recriado.
            if (enemyId < 0 || enemyId >= world.enemyCount)
            {
                bosonizedEnemies.RemoveAt(i);
                continue;
            }

            // Teste EXATO contra o quadrado atual.
            bool inside =
                EnemySimulationWorld.IsPointInsideBox(
                    world.positions[enemyId],
                    center,
                    halfSize,
                    rotation
                );

            if (!inside)
            {
                world.isBosonized[enemyId] = 0;

                bosonizedEnemies.RemoveAt(i);
            }
        }

    }



    // =========================================================
    // ACTIVATE
    // =========================================================

    public void Activate()
    {
        if (isActive)
            return;

        isActive = true;
        // bosonBoxAnimator.enabled = true;
        // light.SetActive(true);

        Vector3 mouseWorld =
            PlayerController.instance.mousePos;

        mouseWorld.z = 0f;

        StartCoroutine(
            MoveToMouse(mouseWorld)
        );


        currentTween = LeanTween.scale(
            gameObject,
            Vector3.one *
            PlayerManager.instance.bosonizerScale,
            1f
        );


        float currentZ =
            transform.eulerAngles.z;

        float targetZ =
            Mathf.Round(currentZ / 360f) * 360f;

        LeanTween.rotateZ(
            gameObject,
            targetZ,
            1f
        );
    }


    private IEnumerator MoveToMouse(
        Vector3 targetPos)
    {
        float speed = baseSpeed / 8f;

        while (
            Vector3.Distance(
                transform.position,
                targetPos
            ) > 0.05f)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    targetPos
                );

            transform.position =
                Vector3.MoveTowards(
                    transform.position,
                    targetPos,
                    speed *
                    Time.deltaTime *
                    distance
                );

            yield return null;
        }

        transform.position = targetPos;
    }


    // =========================================================
    // DEACTIVATE
    // =========================================================

    public void Deactivate()
    {
        if (!isActive)
            return;

        isActive = false;

        EnemySimulationWorld world =
            EnemySimulationWorld.Instance;

        if (world != null)
            world.DisableBosonizer();

        RemoveAllBosonizedEnemies();


        if (currentTween != null)
        {
            LeanTween.cancel(gameObject);
            currentTween = null;
        }

        LeanTween.scale(
            gameObject,
            initialScale,
            1f
        );
    }


    private void RemoveAllBosonizedEnemies()
    {
        EnemySimulationWorld world =
            EnemySimulationWorld.Instance;

        if (world != null)
        {
            for (int i = 0;
                 i < bosonizedEnemies.Count;
                 i++)
            {
                int enemyId =
                    bosonizedEnemies[i];

                if (enemyId >= 0 &&
                    enemyId < world.enemyCount)
                {
                    world.isBosonized[enemyId] = 0;
                }
            }
        }

        bosonizedEnemies.Clear();
    }


    // =========================================================
    // CLEANUP
    // =========================================================

    private void OnDisable()
    {
        if (isActive)
        {
            isActive = false;

            EnemySimulationWorld world =
                EnemySimulationWorld.Instance;

            if (world != null)
                world.DisableBosonizer();

            RemoveAllBosonizedEnemies();
        }
    }


    private void OnDestroy()
    {
        if (enemiesInside.IsCreated)
            enemiesInside.Dispose();
    }
}
