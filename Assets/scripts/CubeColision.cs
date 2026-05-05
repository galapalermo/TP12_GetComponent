using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeColision : MonoBehaviour
{
    CubeScript cubeData; 

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("hubo colision");
        cubeData = collision.gameObject.GetComponent<CubeScript>();
        Debug.Log("Nombre del otro objeto: " + cubeData.objectName);
    }
}