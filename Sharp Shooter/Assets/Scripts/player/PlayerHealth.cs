using Cinemachine;
using StarterAssets;
using System;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Range(1,10)]
    [SerializeField] int startingHealth = 5;
    [SerializeField] CinemachineVirtualCamera deathVirtualCamera;
    [SerializeField] Transform weaponCamera;
    [SerializeField] GameObject gameOverContainer;
    [SerializeField] Image [] shieldBars;

    int currentHealth = 3;
    int gameOverCameraPriority = 20;
    void Awake()
    {
        currentHealth = startingHealth;
        AdjustShieldUI();
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        AdjustShieldUI();

        if (currentHealth <= 0)
        {
            PlayerGamerOver();
        }
    }

    void PlayerGamerOver()
    {
        weaponCamera.parent = null;
        deathVirtualCamera.Priority = gameOverCameraPriority;
        gameOverContainer.SetActive(true);
        StarterAssetsInputs starterAssetsInputs = FindFirstObjectByType<StarterAssetsInputs>();
        starterAssetsInputs.SetCursorState(false);
        Destroy(this.gameObject);
    }

    void AdjustShieldUI()
    {
        for (int i = 0; i < shieldBars.Length; i++)
        {
            if (i < currentHealth)
            {
                shieldBars[i].gameObject.SetActive(true);
            }
            else
            {
                shieldBars[i].gameObject.SetActive(false);
            }
        }
    }
}
