using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlashEvent : MonoBehaviour
{
    [SerializeField]private GameObject myCollider;
    [SerializeField]private GameObject commonCollider;
    private void Start() {
        myCollider.SetActive(false);
        commonCollider.SetActive(false);
    }
    public void EnableDisableCollider(){
        myCollider.SetActive(myCollider.activeSelf);
    }
    public void EnableCollider(){
        myCollider.SetActive(true);
        commonCollider.SetActive(true);
    }
    public void DisableCollider(){
        myCollider.SetActive(false);
        commonCollider.SetActive(false);
    }
    
    
}
