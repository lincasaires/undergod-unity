using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ES_ArmoredActivator : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private GameObject aura;
    [SerializeField] private float auraScale = 2.62f;
    private float skill1Duration = 10f;
    private float skill1DurationCountdown = 0f;
    private float skill1Cooldown = 20f;
    private float skill1CooldownCountdown = 0f;

    private void Awake()
    {
        InitSkill1();
    }
    void Update()
    {
        Skill1();
  
    }
    void InitSkill1()
    {
        skill1CooldownCountdown = skill1Cooldown;
        skill1DurationCountdown = skill1Duration;
    }
    void Skill1()
    {
        skill1CooldownCountdown -= Time.deltaTime;
        skill1DurationCountdown -= Time.deltaTime;


        if (skill1CooldownCountdown <= 0 && enemyManager.isVulnerable)
        {
            skill1DurationCountdown = skill1Duration;
            enemyManager.isVulnerable = false;
            CastAura(1, auraScale);
            //enemyColliderStuff.collisionTimer = skill1Duration;
        }

        if (skill1DurationCountdown <= 0 && !enemyManager.isVulnerable)
        {
            skill1CooldownCountdown = skill1Cooldown;
            enemyManager.isVulnerable = true;
            CastAura(1, 0);
        }
    }
    public void CastAura(float time, float desiredScale)
    {

        Vector3 newScale = new Vector2(desiredScale, desiredScale);

        AuraAlternator(desiredScale as object);
        LeanTween.scale(aura, newScale, time).setEase(LeanTweenType.easeOutQuad)
        .setOnComplete(AuraAlternator).setOnCompleteParam(desiredScale as object);
    }
    void AuraAlternator(object _desiredScale)
    {
        float desiredScale = (float)_desiredScale;
        float currentScale = aura.transform.localScale.x;
        aura.SetActive(true);
        if (desiredScale == 0 && currentScale == 0)
        {
            aura.SetActive(false);
            //PlayerManager.instance.isVulnerable = true;
        }
    }
}
