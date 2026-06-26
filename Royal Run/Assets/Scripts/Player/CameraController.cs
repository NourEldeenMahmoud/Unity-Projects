using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] ParticleSystem speedUpParticleSystem;
    [SerializeField] float minFov = 40f;
    [SerializeField] float maxFov = 120f;
    [SerializeField] float zoomDuration = 1.0f;
    [SerializeField] float zoomSpeedModifier= 5f;

    CinemachineCamera cinemachine;
    void Awake()
    {
        cinemachine = GetComponent<CinemachineCamera>();
    }
    public void ChangeFov(float fovChangeAmount)
    {
        StopAllCoroutines();
        StartCoroutine(ChangeFOVRountine(fovChangeAmount));
        if (fovChangeAmount > 0)
        {
            speedUpParticleSystem.Play();
        }
    }
    IEnumerator ChangeFOVRountine(float fovChangeAmount)
    {
        float startFov = cinemachine.Lens.FieldOfView;
        float targetFov = Mathf.Clamp(startFov+ fovChangeAmount* zoomSpeedModifier, minFov, maxFov);
        
        float elapsedTime = 0f;
        while (elapsedTime < zoomDuration)
        {
            float t = elapsedTime / zoomDuration;
            elapsedTime += Time.deltaTime;
            cinemachine.Lens.FieldOfView = Mathf.Lerp(startFov, targetFov, t);

            yield return null;
        }

        cinemachine.Lens.FieldOfView = targetFov;
    }
}
