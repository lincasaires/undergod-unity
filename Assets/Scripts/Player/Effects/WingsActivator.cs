using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WingsActivator : MonoBehaviour
{
    public float wingGrowSpeed = .2f;
    public float wingUnGrowSpeed = .5f;
    public static bool wingIsEnabled = false;

    private void Update()
    {
        float jumpInput = Input.GetAxis("Jump");
        transform.localScale = new Vector2(jumpInput, jumpInput);
        if (jumpInput > 0)
        {
            if (!wingIsEnabled)
            {
                EnableWings();

            }
        }
        else
        {
            //UnGrowWings();
            DisableWings();
        }
    }
    

    void EnableWings()
    {
        //PlayerManager.instance.playerWings.SetActive(true);
        wingIsEnabled = true;

        //GrowWings();

    }


    void DisableWings()
    {
        PlayerManager.instance.playerWings.SetActive(false);
        wingIsEnabled = false;
    }
    void GrowWings()
    {
        LeanTween.scale(gameObject, Vector2.one, wingGrowSpeed).setEase(LeanTweenType.easeOutQuad);
    }
    void UnGrowWings()
    {
        LeanTween.scale(gameObject, Vector2.zero, wingUnGrowSpeed).setEase(LeanTweenType.easeOutQuad).setOnComplete(DisableWings);
    }
}
