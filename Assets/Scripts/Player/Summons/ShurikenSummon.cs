using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShurikenSummon : MonoBehaviour
{
    public float orbitSpeed = 100f;
    public float spinSpeed = 200f;
    public float orbitRadius = 20f;
    //public float maxRadius = 45f;

    private Transform target;

    private Vector3 orbitOffset;

    private void Start()
    {
        orbitSpeed = Random.Range(100f,200f); 

        target = Game_Manager.instance.player.transform;
        
        orbitOffset = transform.position - target.position;
        orbitRadius = 50f ;
        //orbitRadius = (orbitRadius > maxRadius) ? maxRadius : orbitRadius;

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
}
