using System.IO;
using UnityEngine;

public class spin : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;
    void Start()
    {
        
    }
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }
}
