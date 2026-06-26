using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField] float speed = 12f;
    Rigidbody rb;
    private Transform platformParent; // لتتبع المنصة

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 moveInput = new Vector3(h, 0, v).normalized;
        Vector3 targetVelocity = moveInput * speed;

        // لو الكورة على منصة متحركة، نضيف سرعة المنصة
        if (transform.parent != null)
        {
            Rigidbody platformRb = transform.parent.GetComponent<Rigidbody>();
            if (platformRb != null)
            {
                // حركة اللاعب + حركة المنصة
                rb.linearVelocity = new Vector3(
                    targetVelocity.x + platformRb.linearVelocity.x, 
                    rb.linearVelocity.y, 
                    targetVelocity.z + platformRb.linearVelocity.z
                );
                return;
            }
        }

        // الحركة العادية
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
    }
}