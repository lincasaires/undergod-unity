using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WingShooterActivator : MonoBehaviour
{
    public int maxBullets = 10;
    private float shootCountdown;
    private void Start()
    {
        BulletPool.instance.PoolMore(maxBullets);
        SetShootCountdown();
    }
    
    

    private void Update()
    {
        shootCountdown -= Time.deltaTime;
        if(shootCountdown <= 0)
        {
            SetShootCountdown();
            Shoot();
        }

    }
    void Shoot()
    {
        GameObject projectile = BulletPool.instance.GetPooledBullet();

        if(projectile != null)
        {
            projectile.transform.position = transform.position;
            projectile.SetActive(true);

            // Obtém o componente Rigidbody2D do objeto projetil
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

            // Aplica uma força para disparar o objeto para a direita
            rb.AddForce(transform.right * 100f, ForceMode2D.Impulse);

        }
    }
    void SetShootCountdown()
    {
        shootCountdown = Random.Range(PlayerManager.instance.bulletMinCoolDown, PlayerManager.instance.bulletMaxCoolDown);
    }

    

    

   
}
