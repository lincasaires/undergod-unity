using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObliterateExplosionActivator : MonoBehaviour
{
    private float duration;
    private float inicialDuration;
    //public GameObject colliderObj;
    public WeaponCirclePercentual collider;
    private void Awake()
    {
        transform.localScale *= PlayerManager.instance.obliterateExtraSize;
        collider.radius *= PlayerManager.instance.obliterateExtraSize;
    }
    private void Start()
    {
        duration = AllPlayerSkills.instance.obliterateSkill.GetActiveTime();
        inicialDuration = duration;
    }
    private void LateUpdate()
    {
        duration -= Time.deltaTime;
        if (duration <= inicialDuration/2)
        {
            collider.enabled = false; 
        }
    }

}
