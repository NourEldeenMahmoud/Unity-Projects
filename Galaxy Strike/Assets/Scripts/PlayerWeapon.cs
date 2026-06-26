using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    bool isFiring = false;
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;    
    [SerializeField] float targetDistance = 150f;
    public void OnFire(InputValue value)
    {
        isFiring = value.isPressed;
    }
    void Start()
    {
        Cursor.visible = false;
    }
    void Update()
    {
        ProcessFire();
        ProcessCrosshair();
        ProcessTargePoint();
        AimLaser();

    }


    void ProcessFire()
    {
        foreach (var laser in lasers)
        {
            var emissionModule = laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isFiring;
        }
    }

    void ProcessCrosshair()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        crosshair.position = mousePos;
    }
    void ProcessTargePoint()
    {
        Vector3 targetPointPossision = new Vector3(crosshair.position.x, crosshair.position.y,targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPossision);
    }
    void AimLaser()
    {
        foreach (var laser in lasers)
        {
            Vector3 FireDirection = targetPoint.position - transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(FireDirection);
            laser.transform.rotation = rotationToTarget;

        }
    }
}
