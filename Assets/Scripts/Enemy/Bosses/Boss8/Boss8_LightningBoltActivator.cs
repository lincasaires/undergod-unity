using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss8_LightningBoltActivator : MonoBehaviour
{
    //public ParticleSystem sparksPs;
    public GameObject enemyShockWavePrefab;
    public float activeTime = .3f;
    
    //private GameObject _shockWaveEffect;
    private void Start() {
        //transform.position = new Vector2(transform.position.x,0);
        transform.GetChild(1).gameObject.SetActive(false);
        transform.GetChild(2).gameObject.SetActive(false);
        transform.GetChild(3).gameObject.SetActive(false);
        transform.GetComponent<Collider2D>().enabled = true;
        transform.GetChild(0).gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(true);
        transform.GetChild(2).gameObject.SetActive(true);
        transform.GetChild(3).gameObject.SetActive(true);

        //_shockWaveEffect = Instantiate(enemyShockWavePrefab, transform.position, transform.rotation);
        Vector3 playSoundPos =  new Vector2(transform.position.x, Game_Manager.instance.player.transform.position.y);
        int randomIndex = Random.Range(0, 2); // gera 0 ou 1

        if (randomIndex == 0)
        {
            SoundManager.Play(SoundId.LightningBolt, playSoundPos);
        }
        else
        {
            SoundManager.Play(SoundId.LightningBolt2, playSoundPos);
        }


        Invoke("Disable", activeTime);
    }

    private void Disable(){
        transform.GetComponent<Collider2D>().enabled = false;
        transform.GetChild(0).gameObject.SetActive(false);

        Destroy(gameObject);     
    }

    
}
