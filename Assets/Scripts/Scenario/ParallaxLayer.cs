using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Min(0.01f)]
    public float depth = 1f;

    [HideInInspector]
    public Material material;
}