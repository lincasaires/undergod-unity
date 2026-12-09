using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayEffect : MonoBehaviour
{
    private ParticleSystem particles;
    public ParticleSystem longestParticles;


    private void Start()
    {
        particles = GetComponent<ParticleSystem>();
        if(longestParticles == null){
            longestParticles = particles;
        }
    }

    private void OnEnable()
    {
        if(particles != null)
            particles.Play(); // garante que o sistema de partículas começará a ser executado
        else{
            particles = GetComponent<ParticleSystem>();
            particles.Play();
        }
            
    }

    private void Update()
    {
        if (!longestParticles.IsAlive())
        {
            gameObject.SetActive(false);
        }
    }
}
