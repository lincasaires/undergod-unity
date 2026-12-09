using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObliteratorActivator : MonoBehaviour
{
    public Collider2D _collider;
    public float duration = 1.5f;
    private void Awake()
    {
        if (_collider == null)
        {
            _collider = GetComponent<CircleCollider2D>();

        }
    }
    private void Start()
    {
        Destroy(gameObject, duration);
    }
    //private void OnTriggerEnter2D(Collider2D collider)
    //{
    //    try
    //    {
    //        EnemyManager enemyManager = collider.gameObject.GetComponent<EnemyManager>();
    //        if (enemyManager != null)
    //        {
    //            enemyManager.ReceiveHitKill();
    //        }
    //    }
    //    catch (System.Exception)
    //    {

    //        throw;
    //    }
    //}

 
 
}
