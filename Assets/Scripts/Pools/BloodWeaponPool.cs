using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BloodWeaponPool : MonoBehaviour
{
    public static BloodWeaponPool instance;
    public List<GameObject> pooledBloodWeapon = new List<GameObject>();
    public int amountToPool = 20;

    [SerializeField] private GameObject bloodWeaponPrefab;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    private void Start()
    {
        for (int i = 0; i < amountToPool; i++)
        {
            GameObject obj = Instantiate(bloodWeaponPrefab, transform);
            obj.SetActive(false);
            pooledBloodWeapon.Add(obj);
        }
    }

    public GameObject GetPooledBloodWeapon()
    {
        for (int i = 0; i < pooledBloodWeapon.Count; i++)
        {
            if (!pooledBloodWeapon[i].activeInHierarchy)
            {
                return pooledBloodWeapon[i];
            }
        }
        return null;

    }
    public void PoolMore(int amountToPool)
    {
        for (int i = 0; i < amountToPool; i++)
        {
            GameObject obj = Instantiate(bloodWeaponPrefab, transform);
            obj.SetActive(false);
            BloodWeaponModificator(obj,i,amountToPool);
            pooledBloodWeapon.Add(obj);
        }
    }
    private void BloodWeaponModificator(GameObject bloodWeapon, float i, int amountBeingPooled)
    {
        if (i == 0)
            return;

        BloodWeaponActivator bloodWeaponActivator = bloodWeapon.GetComponent<BloodWeaponActivator>();
        //bloodWeaponActivator.followSpeed -= i;
        bloodWeaponActivator.ChangeSpinSpeed(i*4);
        bloodWeaponActivator.orbitSpeed -= i;
        bloodWeaponActivator.orbitDistance -= i;

        float extraScale = i /amountBeingPooled;
        bloodWeaponActivator.maxScale += new Vector3(extraScale, extraScale, extraScale);
        bloodWeaponActivator.unscaleSpeed -= i / 100;


    }

}
