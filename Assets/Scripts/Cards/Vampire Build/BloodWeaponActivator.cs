using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodWeaponActivator : MonoBehaviour
{
    public ParticleSystem ps;
    public ParticleSystem consumableBloodPs;
    public Transform BloodWeaponSpritesParent;
    public float followSpeed = 2;
    public float unscaleSpeed = 5f;
    public Transform objToOrbit;       
    public float orbitDistance = 5f;    
    public float orbitSpeed = 50f;
    private Vector3 orbitAxis = Vector3.up;
    //public float extraUnscaleSpeed = 0f;

    public Vector3 inicialScale = Vector2.zero;
    public Vector3 maxScale = Vector2.one*15;
    //public float scaleTime = 2;

    private void Start()
    {
        if (objToOrbit == null)
        {
            objToOrbit = GetComponentInParent<Transform>();

        }
        if (objToOrbit != null)
        {
            // Posiciona o objeto inicialmente a "distance" unidades do pai
            transform.position = objToOrbit.position + Vector3.right * orbitDistance;
        }
    }

    private void OnEnable()
    {
        transform.position = Game_Manager.instance.player.transform.position;
        transform.localScale = inicialScale;
        TurnOnBloodParticleEmission();
    }
    private void FixedUpdate()
    {
        UnscaleObj(Time.deltaTime * (unscaleSpeed * transform.localScale.x));
    }
    //private void Update()
    //{
    //    transform.position = Vector2.Lerp(transform.position, TargetToFollow(), Speed() * Time.deltaTime);
    //    if (objToOrbit != null)
    //    {
    //        // Faz o objeto orbitar em torno do pai
    //        transform.RotateAround(objToOrbit.position, orbitAxis, orbitSpeed * Time.deltaTime);

    //        // Mantém a distância constante (normaliza a posição relativa e multiplica pela distância)
    //        Vector3 offset = (transform.position - objToOrbit.position).normalized * orbitDistance;
    //        transform.position = objToOrbit.position + offset;
    //    }
    //}
    private void Update()
    {
        // Segue suavemente o alvo (se houver)
        transform.position = Vector2.Lerp(transform.position, TargetToFollow(), Speed() * Time.deltaTime);

        if (objToOrbit != null)
        {
            // Calcula a posição relativa inicial
            Vector3 offset = transform.position - objToOrbit.position;

            // Aplica rotação em torno do eixo desejado
            offset = Quaternion.AngleAxis(orbitSpeed * Time.deltaTime, orbitAxis) * offset;

            // Atualiza a posição mantendo a distância constante
            transform.position = objToOrbit.position + offset;
        }
    }

    private void LateUpdate()
    {
        if(transform.localScale.x < 0)
        {
            DisableObj();
        }
        else if(transform.localScale.x < 4)
        {
            TurnOffBloodParticleEmission();
        }
    }

    public void ScaleObj(float valueToIncrease)
    {
        if(transform.localScale.x < maxScale.x + CameraManager.instance._currentCamera.m_Lens.OrthographicSize - CameraManager.instance.GetMidOrthoSize())
        {
            transform.localScale+= new Vector3(valueToIncrease, valueToIncrease); ;

        }
    }
    void UnscaleObj(float valueToDecrease)
    {
        transform.localScale -= new Vector3(valueToDecrease, valueToDecrease);
        if (transform.localScale.x > 4)
        {
            BurstConsumableParticles();
            //PlayerManager.instance.HealPlayer(PlayerManager.instance.bloodBathEffectivity);

        }
        
    }
    void DisableObj()
    {
        gameObject.SetActive(false);
    }
    void BurstConsumableParticles()
    {
        // Define o n�mero de part�culas a serem emitidas no burst
        var emission = consumableBloodPs.emission;
        emission.burstCount = 1;

        // Aciona o burst
        consumableBloodPs.Emit(1);
    }

    void TurnOnBloodParticleEmission()
    {
        ps.Play();
    }
    void TurnOffBloodParticleEmission()
    {
        ps.Stop();
    }


    float Speed()
    {
        return (followSpeed);
        //return (followSpeed / transform.localScale.x);
    }

    Vector2 TargetToFollow()
    {
        return Game_Manager.instance.player.transform.position;
    }


    public void ChangeSpinSpeed(float value)
    {
        foreach (Transform child in BloodWeaponSpritesParent)
        {
            GameObject spriteObj = child.gameObject;
            SpinObj spinObjComponent = spriteObj.GetComponent<SpinObj>();

            if (spinObjComponent != null)
            {
                spinObjComponent.spinSpeed += value;
            }
            else
            {
                Debug.LogWarning("SpinObj component not found on " + spriteObj.name);
            }
        }
    }


}
