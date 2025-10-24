using UnityEngine;

public class Seguiresfera : MonoBehaviour
{
    public Transform esfera;
     public Vector3 distancia;
    void Update()
    {
        transform.position = esfera.position+distancia;
    }
}
