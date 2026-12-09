using Unity.Mathematics;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    public GameObject tagObject;
    public Transform customKnockBackOrigin;
    public float2 customKnockBackOriginOffset;
    private string damageTag;
    [HideInInspector]public float damage = 0;

    public float damageMultiplier = 1f;
    public float cooldown = 0.3f;
    public float radius = 1;

    [HideInInspector] public float timer;


    private void Start()
    {
        damageTag = tagObject.tag;
        
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (PlayerManager.instance.tagAndDamage == null)
        {
            return;
        }
        damage = PlayerManager.instance.tagAndDamage[damageTag] * damageMultiplier;
        if (timer <= 0f)
        {
            Fire();
            timer = cooldown;
        }
    }

    protected abstract void Fire();
}