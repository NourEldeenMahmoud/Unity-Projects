using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovment : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] float ClampXRange = 20;
    [SerializeField] float ClampYRange = 30;
    [SerializeField] float RotationFactor = 15f;
    [SerializeField] float rotationSpeed = 5f;

    [SerializeField] float pitchFactor = 15f;
    Vector2 movement;

    void Start()
    {

    }

    void Update()
    {
        ProcessMovement();
        ProcessRotation();
    }
    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();

    }
    
    void ProcessMovement()
    {
        float yOffset = movement.y * speed * Time.deltaTime;
        float zOffset = movement.x * speed * Time.deltaTime;

        float yRaw = transform.localPosition.y + yOffset;
        float zRaw = transform.localPosition.z + zOffset;

        float yClamped = Mathf.Clamp(yRaw, -ClampXRange, ClampXRange);
        float zClamped = Mathf.Clamp(zRaw, -ClampYRange, ClampYRange);

        transform.localPosition = new Vector3(transform.localPosition.x, yClamped, zClamped);
    }
    void ProcessRotation()
    {
        float roll= movement.x * RotationFactor;
        float pitch = movement.y * pitchFactor;
        Quaternion targetRotation = Quaternion.Euler(roll, 0, pitch);
        transform.localRotation = Quaternion.Lerp(transform.localRotation,targetRotation, rotationSpeed*Time.deltaTime);


    }

}
