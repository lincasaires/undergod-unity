using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rain : MonoBehaviour
{

    private void LateUpdate()
    {
        FollowPlayer();
    }
    public void FollowPlayer()
    {
        Transform target = Game_Manager.instance.player.transform;
        Vector3 newPos = new Vector3(target.position.x, target.position.y + Game_Manager.instance.mainCamera.orthographicSize, target.position.z);
        transform.position = newPos;
    }
}
