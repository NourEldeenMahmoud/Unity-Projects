using UnityEngine;

public class FallOnPlayer : MonoBehaviour
{
    private Rigidbody CubeRb;

    void Start()
    {

            CubeRb = GetComponent<Rigidbody>();
            if (CubeRb != null)
            {
                CubeRb.useGravity = false; // في البداية لا تسقط
            }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) 
        {
            if(CubeRb != null)
            {
                CubeRb.useGravity = true; // في البداية لا تسقط
            }
        }
    }
}