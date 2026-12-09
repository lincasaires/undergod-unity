using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillBarLayout : MonoBehaviour
{
    public Skill skill;
    public HabilityKeysConfig habilityKeyConfig;
    public Image skillBar;
    public Image activeSkillBar;
    public Image loadingSkillBar;

    public Vector3 leanTo;
    public float leanTime = .3f;
    private Vector3 inicialScale;

    private void Start()
    {
        inicialScale = transform.localScale;
    }

    private void OnEnable()
    {
        GrowEffect();
    }

    public void GrowEffect()
    {
        LeanTween.scale(gameObject, leanTo, leanTime).setOnComplete(Unlean);
    }

    private void Unlean()
    {
        LeanTween.scale(gameObject, inicialScale, leanTime);
    }
}
