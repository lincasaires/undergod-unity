using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserEyeSummon : MonoBehaviour
{
    public float orbitSpeed = 100f;
    public float spinSpeed = 120f;
    public float orbitRadius = 20f;
    public bool repeat = true; // se deve repetir o processo continuamente ou não
    public GameObject laserBeam;
    public GameObject laserBeam2;
    private Transform target;

    private Vector3 orbitOffset;

    private void Start()
    {
        //spinSpeed += Random.Range(-10,100);
        //orbitRadius = Random.Range(5,20) * (Random.Range(0, 2) * 2 - 1);
        orbitSpeed = Random.Range(2f,10f);
        target = Game_Manager.instance.player.transform;
        orbitOffset = transform.position - target.position;




        StartCoroutine(ManageLaser());
    }

    private void Update()
    {
        Vector3 orbitPos = target.position + orbitOffset;
        transform.position = orbitPos + (Quaternion.Euler(0, 0, Time.time * orbitSpeed) * Vector3.right * orbitRadius);
        transform.rotation = Quaternion.Euler(0, 0, Time.time * spinSpeed);
        if(!target.gameObject.activeSelf){
            Destroy(this.gameObject);
        }
    }

    private IEnumerator ManageLaser()
    {
        while (repeat)
        {
            yield return new WaitForSeconds(PlayerManager.instance.laserSummonCooldown);

            laserBeam.SetActive(true);
            laserBeam2.SetActive(PlayerManager.instance.quazarEnabled);
            PlayerManager.instance.isLaserBeamActive = true;
            //GameObject soundObj = SoundManager.PlaySound(SoundManager.Sound.LaserBeam,SoundManager.Volume.EffectVolume, transform.position, false);

            yield return new WaitForSeconds(PlayerManager.instance.laserSummonDuration);
            //if(soundObj != null){
            //    soundObj.GetComponent<AudioSource>().Stop();
            //    soundObj.SetActive(false);

            //}
            laserBeam.SetActive(false);
            laserBeam2.SetActive(false);
            PlayerManager.instance.isLaserBeamActive = false;
        }
    }

    public void LookAtMouse()
    {
        Vector3 mousePosition = PlayerController.instance.mousePos;
        Vector2 direction = new Vector2(
            mousePosition.x - transform.position.x,
            mousePosition.y - transform.position.y
        );
        // Calcula o ângulo necessário para a rotação do objeto
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Calcula a rotação desejada como um quaternion
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0, 0, angle));

        // Suaviza a rotação do objeto para a rotação desejada
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, spinSpeed * Time.deltaTime);
    }
}

