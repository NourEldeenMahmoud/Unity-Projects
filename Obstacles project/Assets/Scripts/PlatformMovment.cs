using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 direction = new Vector3(1, 0, 0);
    public float distance = 5f;
    public float speed = 2f;

    private Vector3 startPos;
    private Rigidbody rb;

    void Start()
    {
        startPos = transform.position;
        
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        
        // تأكد من وجود Collider
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
        }
    }

    void FixedUpdate()
    {
        float movement = Mathf.Sin(Time.time * speed) * distance;
        Vector3 targetPos = startPos + (direction.normalized * movement);
        
        rb.MovePosition(targetPos);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Player"))
        {
            
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                playerRb.interpolation = RigidbodyInterpolation.Interpolate;
            }
            collision.transform.SetParent(transform, true);
        }
        
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null, true);
        }
    }
}

