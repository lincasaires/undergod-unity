using UnityEngine;

public class Boss7_RotateToPlayer : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;

    public Transform parentTransform;
    public float rotationSpeed = 2f;

    private float inicialHp = 0;
    private bool isRaged = false;

    private void Awake()
    {
        if (parentTransform == null)
            parentTransform = transform.parent;
    }
    private void Start()
    {
        inicialHp = enemyManager.GetCurrentHP();

    }

    private void LateUpdate()
    {
        Vector3 directionToPlayer =
            PlayerManager.instance.transform.position - parentTransform.position;

        float angle =
            Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;

        // Corrige quando algum pai/avô está espelhado
        if (parentTransform.lossyScale.x < 0f)
            angle += 180f;

        float smoothedAngle = Mathf.LerpAngle(
            transform.eulerAngles.z,
            angle,
            rotationSpeed * Time.deltaTime);

        transform.rotation = Quaternion.Euler(0f, 0f, smoothedAngle);

        if (!isRaged && enemyManager.GetCurrentHP() <= inicialHp / 2)
        {
            isRaged = true;
            Debug.Log("Boss7 rage activated!");
            rotationSpeed *= 2;
        }
    }
}