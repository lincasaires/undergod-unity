using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PentagramSkillActivator : MonoBehaviour
{
    public float spinSpeed = 200f;
    public float toSize = 5f;
    private float duration = 15f;
    

    private void OnEnable()
    {
        duration = AllPlayerSkills.instance.pentagramSkill.GetActiveTime() + 0.5f;
        transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject, new Vector2(toSize, toSize), 1f)
            .setEase(LeanTweenType.easeOutCubic);


        LeanTween.scale(gameObject, Vector2.zero, 1f)
            .setEase(LeanTweenType.easeOutCubic).setDelay(duration).setOnComplete(DisableShuriken);
    }

    private void FixedUpdate()
    {
        transform.rotation = Quaternion.Euler(0, 0, Time.time * spinSpeed);
    }

    void DisableShuriken()
    {
        Destroy(gameObject);
    }
}
