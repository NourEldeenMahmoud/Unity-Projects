using UnityEngine;

public class spinV : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate( 0, 0, rotationSpeed * Time.deltaTime);
    }
}
