using UnityEngine;

public class SphereFalling : MonoBehaviour
{
    [SerializeField] GameObject sphere;
    [SerializeField] float gravityScale = 3f; // 1 = عادي، 3 = ثلاث أضعاف السرعة
    private Rigidbody sphereRb;

    void Start()
    {
        if (sphere != null)
        {
            sphereRb = sphere.GetComponent<Rigidbody>();
            if (sphereRb != null)
            {
                sphereRb.useGravity = false;
                sphereRb.isKinematic = true;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (sphereRb != null)
            {
                sphereRb.isKinematic = false;
                sphereRb.useGravity = true;
            }
        }
    }

    void FixedUpdate()
    {
        // تطبيق جاذبية مضاعفة
        if (sphereRb != null && !sphereRb.isKinematic && sphereRb.useGravity)
        {
            sphereRb.AddForce(Physics.gravity * (gravityScale - 1) * sphereRb.mass);
        }
    }
}