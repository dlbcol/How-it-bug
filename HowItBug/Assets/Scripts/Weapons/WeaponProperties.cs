using UnityEngine;

public enum WeaponType
{
    Rifle,
    Pistol,
    Shotgun,
    Sniper,
    SMG,
    Melee,
    Launcher
}

[CreateAssetMenu (fileName = "NewWeaponEntity", menuName = "Weapons/WeaponProperties")]
public class WeaponProperties : ScriptableObject
{
    [Header("Weapon Identity")]
    public string weaponName;
    public WeaponType weaponType;

    public LayerMask targetLayerMask;

    [Header("Firing Configurations")]
    public float weaponRange;
    public float cycleRate;
    public float magSize;
    public float reloadTime;
  

    [Header("Damage and Accuracy")]
    public float damagePerShot;
    public float accuracy;
    [Tooltip("Values between 0-1. Lower = more accurate")]
    public float spread;

    [Header("Ammo Configuration")]
    [Tooltip("For melee weapons, keep the following two values at -1")]
    public int maxAmmoCapacity;
    public int currentAmmo;

    [Header("Recoil Settings")]
    public float recoilForce;
    [Tooltip("Time in seconds for recoil recovery")]
    public float recoilRecoveryTime;
    public float maxRecoilAngle;
}
    
