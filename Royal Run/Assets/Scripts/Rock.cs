using Unity.Cinemachine;
using UnityEngine;

public class Rock : MonoBehaviour
{
    [SerializeField] float shakeModifier = 5f;
    [SerializeField] ParticleSystem collisionParicleSystem;
    [SerializeField] AudioSource shakeAudioSource;
    [SerializeField] float collisionCooldDown=2f;
    CinemachineImpulseSource impulseSource;

    float collisionTimer = 1;
    void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }
    void Update()
    {
        collisionTimer += Time.deltaTime;
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collisionTimer <collisionCooldDown) 
            return;
        FireImpulse();
        CollisionFX(collision);
        collisionTimer = 0;
    }

    void FireImpulse()
    {
        float Distance = Vector3.Distance(transform.position, Camera.main.transform.position);
        float ShakeIntensity = (1 / Distance) * shakeModifier;
        ShakeIntensity = Mathf.Min(ShakeIntensity, 1f);
        impulseSource.GenerateImpulse(ShakeIntensity);
    }
    void CollisionFX(Collision collision)
    {
        ContactPoint contactPoint = collision.contacts[0];
        collisionParicleSystem.transform.position = contactPoint.point; 
        collisionParicleSystem.Play();
        shakeAudioSource.Play();
    }
}
