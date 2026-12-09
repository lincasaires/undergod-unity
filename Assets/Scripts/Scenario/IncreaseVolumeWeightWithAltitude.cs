using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class IncreaseVolumeWeightWithAltitude : MonoBehaviour
{
    // Start is called before the first frame update
    public UnityEngine.Rendering.Volume volume;
    public float transitionSoftness = 0.5f;
    //public bool isNegative = false;
    
    //private void LateUpdate()
    //{
    //    //if (isNegative)
    //    //{
    //    //    ChangeLowWeight();
    //    //}
    //    //else
    //    //{
    //        ChangeWeight();

    //    //}
    //    //volume.weight = Mathf.Abs(Game_Manager.instance.player.transform.position.y *0.5f) / PlayerManager.instance.maxAltitude;
    //}

    //void ChangeWeight()
    //{
    //    float targetWeight = Mathf.Abs(Game_Manager.instance.player.transform.position.y * 0.7f) / PlayerManager.instance.maxAltitude;

    //    // Use Lerp para transição suave
    //    volume.weight = Mathf.Lerp(volume.weight, targetWeight, transitionSoftness * Time.deltaTime);


    //}
    //void ChangeLowWeight()
    //{
    //    float targetWeight = Mathf.Abs(Game_Manager.instance.player.transform.position.y * 1.3f) / PlayerManager.instance.maxAltitude;

    //    // Use Lerp para transição suave
    //    volume.weight = Mathf.Lerp(volume.weight, 1-targetWeight, transitionSoftness * Time.deltaTime);

    //}
}
