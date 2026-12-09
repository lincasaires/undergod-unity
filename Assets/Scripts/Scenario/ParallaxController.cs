using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField]
    private float parallaxStrength = 0.05f;

    private ParallaxLayer[] layers;

    private Vector3 lastTargetPosition;

    private void Awake()
    {
        layers = GetComponentsInChildren<ParallaxLayer>(true);

        foreach (var layer in layers)
        {
            layer.material =
                layer.GetComponent<Renderer>().material;
        }
    }

    private void Start()
    {
        lastTargetPosition = target.position;
    }

    private void LateUpdate()
    {
        Vector3 delta = target.position - lastTargetPosition;

        if (delta.sqrMagnitude < 0.000001f)
            return;

        Vector2 deltaOffset = new Vector2(delta.x, delta.y);

        foreach (var layer in layers)
        {
            float factor = parallaxStrength / layer.depth;

            Vector2 offset =
                layer.material.mainTextureOffset +
                deltaOffset * factor;

            layer.material.SetTextureOffset("_MainTex", offset);
        }

        lastTargetPosition = target.position;
    }
}