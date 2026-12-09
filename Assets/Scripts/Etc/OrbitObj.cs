using UnityEngine;

public class OrbitObj : MonoBehaviour
{
    public Transform objToOrbit;       // Objeto pai
    public float orbitDistance = 5f;    // Distância X do centro do pai
    public float orbitSpeed = 50f;      // Velocidade da órbita (graus por segundo)

    private Vector3 orbitAxis = Vector3.up; // Eixo de rotação (padrão: Y)

    void Start()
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

    void Update()
    {
        if (objToOrbit != null)
        {
            // Faz o objeto orbitar em torno do pai
            transform.RotateAround(objToOrbit.position, orbitAxis, orbitSpeed * Time.deltaTime);

            // Mantém a distância constante (normaliza a posição relativa e multiplica pela distância)
            Vector3 offset = (transform.position - objToOrbit.position).normalized * orbitDistance;
            transform.position = objToOrbit.position + offset;
        }
    }
}