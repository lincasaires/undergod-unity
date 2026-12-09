using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileActivator : MonoBehaviour
{
    [SerializeField] private ParticleSystem bodyPs;
    [SerializeField] private ParticleSystem blackBodyPs;
    [SerializeField] private ParticleSystem smokePs;
    [SerializeField] private ParticleSystem explodePs;
    [SerializeField] private GameObject lightObj;
    //private readonly int reachRadius = 10;

    public bool isTeleGuided = true;
    //public float maxTimeOutScreen = 5f;
    //private float maxTimeOutScreenCountdown = 5f;
    public float orbitStrength = 1.0f;   // controla intensidade da órbita
    public float followStrength = 1.0f;  // controla intensidade do "seguir"

    public float missileVelocity = 5f;
    public float radiusFromTarget = 3f;
    private Vector2 anchorFromTarget;
    public GameObject collider;

    private Rigidbody2D rb;
    private float inicialVelocity = 0;

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        missileVelocity *= Random.Range(1f, 1.5f);
        inicialVelocity = missileVelocity;
    }
    private void Start()
    {
        anchorFromTarget = radiusFromTarget * Random.insideUnitCircle;
    }
    private void Update()
    {
        if (isTeleGuided)
        {
            //MoveToEnemy();
            // MoveToMousePos();
            //MoveToPlayerPos();
            //MoveToClosestEnemy();
            //MoveToNearestEnemy();
            ShootToMousePos();
        }


    }

    private void ShootToMousePos()
    {
        float distSq =
    ((Vector2)transform.position - startPosition).sqrMagnitude;

        if (distSq >= 2000f * 2000f)
        {
            Explode();
        }
    }

    private int nearestEnemyID = -1;
    private Vector2 moveDirection;
    private Vector2 startPosition;
    private void OnEnable()
    {
        collider.SetActive(true);
        lightObj.SetActive(true);
        //GetNearestEnemy();
        missileVelocity = inicialVelocity;
        SoundManager.Play(SoundId.MissileShoot, transform.position);
        SetShootDirection();

    }

    private void SetShootDirection()
    {
        startPosition = transform.position;

        Vector3 mouseWorld = PlayerController.instance.mousePos;


        mouseWorld.z = 0f;

        moveDirection =
            ((Vector2)mouseWorld - (Vector2)transform.position).normalized;

        rb.velocity = moveDirection * missileVelocity;
    }

    private void GetNearestEnemy()
    {
        nearestEnemyID = EnemySimulationWorld.Instance.GetNearestEnemy(
            new Unity.Mathematics.float2(transform.position.x, transform.position.y),
            1500f);
    }

    private void MoveToNearestEnemy()
    {



        GetNearestEnemy();
        Vector2 direction;
        Unity.Mathematics.float2 targetPos = EnemySimulationWorld.Instance.positions[nearestEnemyID];
        missileVelocity += Time.deltaTime * 200;
        direction = new Vector3(targetPos.x, targetPos.y) - transform.position;
        //direction.x = 0;
        direction.Normalize();
        rb.velocity = direction * missileVelocity;



    }
    private void MoveToClosestEnemy()
    {
        Vector2 objPosition = transform.position;
        GetNearestEnemy();




        Unity.Mathematics.float2 targetPos = EnemySimulationWorld.Instance.positions[nearestEnemyID];

        // Direção principal em direção ao alvo
        Vector2 direction = new Vector2(targetPos.x, targetPos.y) - objPosition;
        //float distanceFromTarget = direction.magnitude;
        direction.Normalize();

        // Criar vetor perpendicular para gerar rotação
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);

        // Ajustar pesos: quanto seguir o alvo e quanto orbitar


        // Combinar movimento de seguir + orbitar
        Vector2 finalDirection = (direction * followStrength + perpendicular * orbitStrength).normalized;

        // Aplicar velocidade
        rb.velocity = finalDirection * (missileVelocity);// * distanceFromTarget);
    }
    public void MoveToMousePos()
    {
        Vector2 objPosition = transform.position;

        // Posição alvo (mouse + offset)
        Vector2 targetPos = new Vector2(
            PlayerController.instance.mousePos.x + anchorFromTarget.x,
            PlayerController.instance.mousePos.y + anchorFromTarget.y
        );

        // Direção principal em direção ao alvo
        Vector2 direction = targetPos - objPosition;
        float distanceFromTarget = direction.magnitude;
        direction.Normalize();

        // Criar vetor perpendicular para gerar rotação
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);

        // Ajustar pesos: quanto seguir o alvo e quanto orbitar


        // Combinar movimento de seguir + orbitar
        Vector2 finalDirection = (direction * followStrength + perpendicular * orbitStrength).normalized;

        // Aplicar velocidade
        rb.velocity = finalDirection * (missileVelocity * distanceFromTarget);
    }
    public void MoveToPlayerPos()
    {
        Vector2 objPosition = transform.position;

        // Posição alvo (mouse + offset)
        Vector2 targetPos = new Vector2(
            PlayerManager.instance.transform.position.x + anchorFromTarget.x,
            PlayerManager.instance.transform.position.y + anchorFromTarget.y
        );

        // Direção principal em direção ao alvo
        Vector2 direction = targetPos - objPosition;
        float distanceFromTarget = direction.magnitude;
        direction.Normalize();

        // Criar vetor perpendicular para gerar rotação
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);

        // Ajustar pesos: quanto seguir o alvo e quanto orbitar


        // Combinar movimento de seguir + orbitar
        Vector2 finalDirection = (direction * followStrength + perpendicular * orbitStrength).normalized;

        // Aplicar velocidade
        rb.velocity = finalDirection * (missileVelocity * distanceFromTarget);
    }



    public void Explode()
    {
        if (collider.activeSelf && MissilePool.instance.CanExplode())
        {
            collider.SetActive(false);
            lightObj.SetActive(false);
            smokePs.Stop();
            bodyPs.Stop();
            bodyPs.Clear();
            blackBodyPs.Stop();
            blackBodyPs.Clear();
            explodePs.Play();
            //OldSoundManager.PlaySound(OldSoundManager.Sound.EnemyExplode, OldSoundManager.Volume.EffectVolume, transform.position);
            SoundManager.Play(SoundId.Explosion, transform.position);
            GameObject explosion = MissileExplosionPool.instance.GetPooledExplosion();
            if (explosion != null)
            {
                explosion.transform.position = transform.position;
                explosion.SetActive(true);

            }

            StartCoroutine(WaitForParticleSystemStop());

        }
    }

    private IEnumerator WaitForParticleSystemStop()
    {
        while (explodePs.isPlaying)
        {
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
