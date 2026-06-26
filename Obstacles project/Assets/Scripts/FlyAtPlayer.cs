using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    Vector3 PlayerPosition;
    [SerializeField] Transform playerTransform;
    void Start()
    {
        PlayerPosition = playerTransform.transform.position;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, PlayerPosition, speed * Time.deltaTime);
    }
}
