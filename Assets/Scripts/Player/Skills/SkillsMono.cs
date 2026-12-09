using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillsMono : MonoBehaviour
{
    public static SkillsMono instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    #region Dash
    public void CastDashSkill(float startValue, float duration)
    {
        Action<float> updateValue = (float newValue) =>
        {
            PlayerController.instance.acceleration = newValue;
        };

        // Realiza a animação de diminuição do valor usando LeanTween
        LeanTween.value(gameObject, startValue, 1f, duration).setEase(LeanTweenType.easeOutCirc)
            .setOnUpdate(updateValue);//.setOnComplete(TurnOnGravity);
    }
    //void TurnOnGravity()
    //{
    //    PlayerManager.instance.rb.gravityScale = PlayerManager.instance.originalGravityScale;
    //}
    public void TurnIsDashing(float delayTime, bool turnOn)
    {
        //StartCoroutine(TurnIsDashingCoroutine(delayTime, turnOn));
        PlayerManager.instance.isDashing = turnOn;
    }
    private IEnumerator TurnIsDashingCoroutine(float delayTime, bool turnOn)
    {
        yield return new WaitForSeconds(delayTime);
        PlayerManager.instance.isDashing = turnOn;
    }
    #endregion
    #region Blink
    public void TurnIsBlinking(float delayTime, bool turnOn)
    {
        StartCoroutine(TurnIsBlinkingCoroutine(delayTime, turnOn));

    }
    private IEnumerator TurnIsBlinkingCoroutine(float delayTime, bool turnOn)
    {
        float invulnerabilityTime = delayTime / (1 + PlayerManager.instance.receiveDmgCooldown);
        invulnerabilityTime = PlayerManager.instance.receiveDmgCooldown > 2 ? (invulnerabilityTime / 2) : invulnerabilityTime;
        PlayerManager.instance.IncreaseReceiveDamageCooldown(invulnerabilityTime);

        yield return new WaitForSeconds(delayTime);
        PlayerManager.instance.isBlinking = turnOn;
    }
    #endregion
    #region  GrowSpikes
    public void CastSpikeSkill(float time, float desiredScale)
    {


        //PlayerManager.instance.spikesSkill.gameObject.SetActive(desiredScale>0);
        Vector3 newScale = new Vector2(desiredScale, desiredScale);

        GrowSpikeAlternator(desiredScale as object);
        LeanTween.scale(PlayerManager.instance.spikesSkill.gameObject, newScale, time).setEase(LeanTweenType.easeOutQuad)
        .setOnComplete(GrowSpikeAlternator).setOnCompleteParam(desiredScale as object);
    }
    void GrowSpikeAlternator(object _desiredScale)
    {
        float desiredScale = (float)_desiredScale;
        float currentScale = PlayerManager.instance.spikesSkill.localScale.x;
        PlayerManager.instance.spikesSkill.gameObject.SetActive(true);
        if (desiredScale == 0 && currentScale == 0)
        {
            PlayerManager.instance.spikesSkill.gameObject.SetActive(false);
        }
    }


    #endregion
    #region Invulnerable
    public void CastInvulnerableSkill(float time, float desiredScale)
    {

        //PlayerManager.instance.invulnerableAura.gameObject.SetActive(desiredScale>0);
        Vector3 newScale = new Vector2(desiredScale, desiredScale);

        InvulnerableAlternator(desiredScale as object);
        LeanTween.scale(PlayerManager.instance.invulnerableAura.gameObject, newScale, time).setEase(LeanTweenType.easeOutQuad)
        .setOnComplete(InvulnerableAlternator).setOnCompleteParam(desiredScale as object);
    }
    void InvulnerableAlternator(object _desiredScale)
    {
        float desiredScale = (float)_desiredScale;
        float currentScale = PlayerManager.instance.invulnerableAura.transform.localScale.x;
        PlayerManager.instance.invulnerableAura.gameObject.SetActive(true);
        PlayerManager.instance.isVulnerable = false;
        if (desiredScale == 0 && currentScale == 0)
        {
            PlayerManager.instance.invulnerableAura.gameObject.SetActive(false);
            PlayerManager.instance.isVulnerable = true;
        }
    }
    #endregion
    #region  Missile
    public void CastMissile(int qntMissiles, float cooldown)
    {
        float timer = 0;
        for (int i = 0; i <= qntMissiles; i++)
        {
            Invoke(nameof(InvokeMissile), timer);
            timer += cooldown;
        }
    }
    private void InvokeMissile()
    {
        PlayerStaff.instance.CastMissile();

    }

    #endregion
    #region  Web
    public GameObject CastWeb()
    {
        GameObject web = WebPool.instance.GetPooledWeb();
        if (web != null)
        {
            web.SetActive(true);
            return web;
        }
        return null;
    }
    #endregion
    #region Pentagram
    public void CastPentagramSkill(GameObject pentagramPrefab)
    {
        Vector2 pos = PlayerController.instance.mousePos;
        Instantiate(pentagramPrefab, pos, Quaternion.identity);
    }
    #endregion

    #region Cross
    public GameObject CastCrossSkill(GameObject crossPrefab)
    {
        Vector2 pos = PlayerController.instance.mousePos;
        return Instantiate(crossPrefab, pos, Quaternion.identity);
    }
    #endregion
}
