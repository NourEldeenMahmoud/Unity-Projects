using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movment : MonoBehaviour
{
    [SerializeField] InputAction thrustAction;
    [SerializeField] InputAction rotationAction;
    [SerializeField] float ThrustForce = 150f;
    [SerializeField] float RotationForce = 10f;
    [SerializeField] ParticleSystem mainThrustersParticles;
    [SerializeField] ParticleSystem LeftThrustersParticles;
    [SerializeField] ParticleSystem RightThrustersParticles;

    Rigidbody rb;
    AudioSource audioSource;
    void OnEnable()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        thrustAction.Enable();
        rotationAction.Enable();
    }
    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    void ProcessThrust()
    {
        if (thrustAction.IsPressed())
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
            rb.AddRelativeForce(Vector3.up * ThrustForce * Time.deltaTime);
            if (!mainThrustersParticles.isPlaying)
            {

                mainThrustersParticles.Play();
            }
        }
        else
        {
            mainThrustersParticles.Stop();
            audioSource.Stop();
        }
    }
    void ProcessRotation()
    {
        float InputRotation = rotationAction.ReadValue<float>() ;
        if (InputRotation < 0)
        {
            ApplyRotation(RotationForce);
            if (!LeftThrustersParticles.isPlaying)
                LeftThrustersParticles.Play();
        }
        else if (InputRotation > 0) 
        {
            ApplyRotation(-RotationForce);
            if (!RightThrustersParticles.isPlaying)
                RightThrustersParticles.Play();

        }
        else
        {
            LeftThrustersParticles.Stop();
            RightThrustersParticles.Stop();
        }
    }
    void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = false; // freezing rotation so we can manually rotate
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        rb.freezeRotation = true; // freezing rotation so we can manually rotate

    }
}
