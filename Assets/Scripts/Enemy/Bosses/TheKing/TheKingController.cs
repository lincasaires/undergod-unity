using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheKingController : MonoBehaviour
{
    [SerializeField] private EnemyManager enemyManager;
    private float inicialRotateToPlayerDistance;

    private void Awake() {

        enemyManager._attributes.health = float.MaxValue;// = new EnemyAttributes(.2f,200f,float.MaxValue);
    }
    private void Start()
    {
        inicialRotateToPlayerDistance = enemyManager.rotateToPlayerDistance;
    }
    private void LateUpdate()
    {
        enemyManager.rotateToPlayerDistance = inicialRotateToPlayerDistance + CameraManager.instance._currentCamera.m_Lens.OrthographicSize - CameraManager.instance.GetMidOrthoSize();
    }
    
}
