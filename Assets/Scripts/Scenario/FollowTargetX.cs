using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowTargetX : MonoBehaviour
{
    [SerializeField] Transform targetToFollow;
    Vector2 newPosition;
    public Vector3 offSet = Vector2.zero;
    public float smoothing = 5.0f;

    private void LateUpdate()
    {
        Vector2 newPosition = new Vector2(targetToFollow.position.x + offSet.x, transform.position.y);

        transform.position = Vector2.Lerp(transform.position, newPosition, smoothing * Time.deltaTime);
    }
}