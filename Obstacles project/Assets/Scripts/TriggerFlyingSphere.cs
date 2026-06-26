using NUnit.Framework;
using UnityEngine;

public class TriggerFlyingSphere : MonoBehaviour
{
    [SerializeField] GameObject[] spheres;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (GameObject sphere in spheres)
            {
                sphere.SetActive(true);
            }
        }
    }

}
