using UnityEngine;

public class AmmoPickup : Pickup
{
    [SerializeField] int ammoAmount = 50;
    protected override void OnPickup(ActiveWeapon activeWeapon)
    {
        activeWeapon.AdjustAmmo(ammoAmount);
    }

    
}
