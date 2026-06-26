using Cinemachine;
using StarterAssets;
using TMPro;
using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{

    [SerializeField] WeaponSO startingWeapon;
    [SerializeField] CinemachineVirtualCamera playerFollowCamera;
    [SerializeField] Camera weaponCamera;
    [SerializeField] GameObject ZoomVignette;
    [SerializeField] TMP_Text ammoText;


    Animator animator;
    StarterAssetsInputs starterAssetsInputs;
    FirstPersonController firstPersonController;
    Weapon currentWeapon;
    WeaponSO currentWeaponSO;

    const string SHOOT_STRTING = "Shoot";
    float lastShootTime=0;
    float defaultCameraFOV;
    float defaultRotationSpeed;
    int currentAmmo;
    void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        firstPersonController = GetComponentInParent<FirstPersonController>();
        animator = GetComponent<Animator>();
        defaultCameraFOV = playerFollowCamera.m_Lens.FieldOfView;
        defaultRotationSpeed = firstPersonController.RotationSpeed;
    }
    void Start()
    {
        SwitchWeapon(startingWeapon);
        AdjustAmmo(currentWeaponSO.MagazineSize);
    }
    void Update()
    {
        HandleShoot();
        HandleZoom();
    }
    public void AdjustAmmo(int amount)
    {
        currentAmmo += amount;
        if (currentAmmo > currentWeaponSO.MagazineSize)
        {
            currentAmmo = currentWeaponSO.MagazineSize;
        }
        ammoText.text = currentAmmo.ToString("D2");
    }
    public void SwitchWeapon(WeaponSO WeaponSO)
    {
        if (currentWeapon)
        {
            Destroy(currentWeapon.gameObject);
        }
        Weapon newWeapon = Instantiate(WeaponSO.weaponPrefab, transform).GetComponent<Weapon>();
        currentWeapon = newWeapon;
        this.currentWeaponSO = WeaponSO;
        AdjustAmmo(currentWeaponSO.MagazineSize);
    }
    void HandleShoot()
    {
        lastShootTime += Time.deltaTime;

        if (!starterAssetsInputs.shoot)
            return;

        if (lastShootTime >= currentWeaponSO.FireRate&&currentAmmo>0)
        {
            currentWeapon.Shoot(currentWeaponSO);
            animator.Play(SHOOT_STRTING, 0, 0f);
            lastShootTime = 0;
            AdjustAmmo(-1);
        }
        if (!currentWeaponSO.IsAutomatic)
            starterAssetsInputs.ShootInput(false);
    }
    void HandleZoom()
    {
        if (!currentWeaponSO.CanZoom)
            return;

        if (starterAssetsInputs.zoom)
        {
            playerFollowCamera.m_Lens.FieldOfView = currentWeaponSO.ZoomAmount;
            weaponCamera.fieldOfView = currentWeaponSO.ZoomAmount;
            ZoomVignette.SetActive(true);
            firstPersonController.ChangeRotationSpeed(currentWeaponSO.ZoomRotationSpeed);
        }
        else
        {
            playerFollowCamera.m_Lens.FieldOfView = defaultCameraFOV;
            weaponCamera.fieldOfView = defaultCameraFOV;
            ZoomVignette.SetActive(false);
            firstPersonController.ChangeRotationSpeed(defaultRotationSpeed);
        }
    }
}
