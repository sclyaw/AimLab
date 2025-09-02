using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Deagle : AbsWeapon
{
    public override string WeaponName => "Deagle";
    public override int MaxAmmo => 10;
    public override float FireRate => 60f;
    public override float Damage => 40;
    public override float ReloadTime => 4f;

    public override float VerticalRecoil => -4f;

    public override float HorizontalRecoil => 1f;

    public override float RecoilRecoverySpeed => 3f;

    public override float RecoilSnappiness => 15f;

    public override void StartFiring()
    {
        //
    }

    public override void StopFiring()
    {
        //
    }

    public override void TryFireSingle()
    {
        if (IsAvaible == false) return;
        IsAvaible = false;
        bool shot = ShootOneBullet();
        if (!shot) return;

        if (firingCoroutine == null)
        {
            firingCoroutine = StartCoroutine(DeagleFireCoroutine());
        }

    }

    private IEnumerator DeagleFireCoroutine()
    {
        //if (IsReloading)
        //{
        //    Debug.Log($"{WeaponName} reloading...");
        //    yield break;
        //}
        //if (currentAmmo <= 0)
        //{
        //    Debug.Log($"{WeaponName}: boþ.");
        //    yield break;
        //}

        MyCharacterController.Instance.Shoot(Damage);
        yield return new WaitForSeconds(FireWait);
        MyCharacterController.Instance.currentAnimator.ResetTrigger("ShootTrigger");
        MyCharacterController.Instance.currentAnimator.SetTrigger("IdleTrigger");
        IsAvaible = true;
        
        firingCoroutine = null;

    }


}