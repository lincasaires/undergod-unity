using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss9_Missile : MonoBehaviour
{
    [SerializeField] private ParticleSystem bodyPs;
    [SerializeField] private ParticleSystem blackBodyPs;
    [SerializeField] private ParticleSystem smokePs;
    [SerializeField] private ParticleSystem explodePs;
    [SerializeField] private GameObject lightObj;
    [SerializeField] private GameObject explosionPrefab;
    public float missileVelocity = 100f;
    public float missileAcceleration = 20f;
    private float inicialMissileVelocity;
    private bool exploded = false;
    private Rigidbody2D rb;
    private void Start() {
        inicialMissileVelocity = missileVelocity;
        rb = gameObject.GetComponent<Rigidbody2D>();
    }
    private void Update() {
        MoveToPlayer();
        if (Vector2.Distance(transform.position, PlayerManager.instance.transform.position) <= 2 )
        {
            Explode();
        }
    }
    public void MoveToPlayer(){
        if (!exploded)
        {

        Vector2 direction;
        missileVelocity += Time.deltaTime*missileAcceleration;
        direction = Game_Manager.instance.player.transform.position - transform.position;
        //direction.x = 0;
        direction.Normalize();
        rb.velocity = direction*missileVelocity;
        }
        else
        {
            rb.velocity = Vector2.zero;
        }
        //rb.AddForce(direction);
    }

    private void OnEnable() {
        GetComponent<CircleCollider2D>().enabled = true;
        lightObj.SetActive(true);
        missileVelocity = inicialMissileVelocity;
        SoundManager.Play(SoundId.MissileShoot, transform.position);
        //Destroy(gameObject,5f);

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Explode();
    }

    private void Explode()
    {
        if (GetComponent<CircleCollider2D>().enabled)
        {
            GetComponent<CircleCollider2D>().enabled = false;
            exploded = true;
            lightObj.SetActive(false);
            smokePs.Stop();
            bodyPs.Stop();
            blackBodyPs.Stop();
            bodyPs.Clear();
            explodePs.Play();
            //OldSoundManager.PlaySound(OldSoundManager.Sound.EnemyExplode, OldSoundManager.Volume.EffectVolume, transform.position);
            SoundManager.Play(SoundId.Explosion, transform.position);
            //Instantiate(explosionPrefab, transform.position,Quaternion.identity);
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.SetActive(true);
            //Destroy(explosion, 7f);

            //Destroy(gameObject);
            StartCoroutine(WaitForParticleSystemStop());

        }
    }

    private IEnumerator WaitForParticleSystemStop()
    {
        while (explodePs.isPlaying)
        {
            yield return null;
        }
        Destroy(gameObject);
    }
}
