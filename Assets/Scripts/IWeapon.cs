using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public interface IWeapon
{
    string WeaponName { get; }
    int MaxAmmo { get; }
    int CurrentAmmo { get; }
    float FireRate { get; }
    float Damage { get; }
    float ReloadTime { get; } 

    float VerticalRecoil { get; }

    float HorizontalRecoil { get; } 

    float RecoilRecoverySpeed { get; }

    float RecoilSnappiness { get; }


    void StartFiring();
    void StopFiring();
    void TryFireSingle();
    void Reload();
    bool IsReloading { get; }
    bool IsAvaible { get; set; }
    //bool CanFire { get; }
}