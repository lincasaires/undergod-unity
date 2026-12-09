using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class VampireGiftActivator : MonoBehaviour
{
    public static VampireGiftActivator instance;
    public GameObject _collider;
    public GameObject animationObj;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        //if (_collider == null)
        //{
        //    _collider = GetComponent<CircleCollider2D>();

        //}
        animationObj.SetActive(false);
    }

   
    public void CustomOnTriggerEnemy(int id)
    {
        
        DealHit(id);
    }
    public void DealHit(int id)
    {
        EnemySimulationWorld world = EnemySimulationWorld.Instance;
        float2 pos = world.positions[id];

        world.enemyManagers[id].SneezeBlood(pos);
        world.RegisterCirclePercent(
            pos,
            0.1f, // raio mínimo só pra acertar ele
            0.1f, //10% da vida
            1
        );
    }
    public void CastSkill()
    {
        _collider.SetActive(true);
        OldSoundManager.PlaySound(OldSoundManager.Sound.VampireSkill, OldSoundManager.Volume.EffectVolume, transform.position);
        PlayAnimation();
    }
    public void FinishSkill()
    {
        _collider.SetActive(false);
        //StopAnimation();

    }
  

    public void PlayAnimation()
    {
        animationObj.SetActive(true);
        animationObj.GetComponent<Animator>().Play("bloodSkill");
    }

    public void StopAnimation()
    {
        animationObj.SetActive(false);
    }




}
