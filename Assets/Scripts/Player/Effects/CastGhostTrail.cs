using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastGhostTrail : MonoBehaviour
{
    //public static CastGhostTrail instance;
    public GameObject ghostTrailObj;
    public GameObject parentObj;
    public List<GameObject> pool = new List<GameObject>();
    private float timer;
    //private static float speed = 40;
    public Color color;

    //private void Awake()
    //{
    //    parentObj = PlayerManager.instance.ghostTrailEffectPool;
    //    parentObj.transform.localScale = PlayerManager.instance.transform.localScale;

    //}
    private void Start()
    {
        parentObj = PlayerManager.instance.ghostTrailEffectPool;
        parentObj.transform.localScale = PlayerManager.instance.transform.localScale;
    }
    private void Update()
    {
       if(PlayerManager.instance.ghostTrailEffectEnabled)
            CastShadowTrail();
    }

    public GameObject GetShadows()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeInHierarchy)
            {
                pool[i].SetActive(true);
                pool[i].transform.position = transform.position;
                pool[i].transform.rotation = transform.rotation;
                pool[i].transform.localScale = transform.localScale;
                pool[i].GetComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
                pool[i].GetComponent<GhostTrailEffect>().color = color;

                return pool[i];
            }
        }
        GameObject obj = Instantiate(ghostTrailObj, transform.position, transform.rotation, parentObj.transform) as GameObject;
        obj.GetComponent<SpriteRenderer>().sprite = GetComponent<SpriteRenderer>().sprite;
        obj.GetComponent<SpriteRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder-10;
        obj.GetComponent<GhostTrailEffect>().color = color;
        obj.transform.localScale = transform.localScale;
        pool.Add(obj);
        return obj;
    }

    public void CastShadowTrail()
    {
        //timer += speed * Time.deltaTime;
        timer += PlayerManager.instance.rb.velocity.magnitude/5 * Time.deltaTime;
        if (timer > 1)
        {
            GetShadows();
            timer = 0;
        }
    }
}
