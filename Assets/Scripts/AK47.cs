using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AK47 : AbsWeapon
{
    public override string WeaponName => "AK-47";
    public override int MaxAmmo => 30;
    public override float FireRate => 400f;
    public override float Damage => 5;
    public override float ReloadTime => 5f;

    public override float VerticalRecoil => -3f;

    public override float HorizontalRecoil => 1f;
    public override float RecoilRecoverySpeed => 2f;

    public override float RecoilSnappiness => 15f;

    public override void StartFiring()
    {
        if (IsReloading)
        {
            Debug.Log($"{WeaponName} reloading...");
            return;
        }

        if (firingCoroutine == null)
        {
            firingCoroutine = StartCoroutine(AutoFireCoroutine());
        }
    }

    public override void StopFiring()
    {
        if (firingCoroutine != null)
        {
            StopCoroutine(firingCoroutine);
            MyCharacterController.Instance.currentAnimator.ResetTrigger("ShootTrigger");
            MyCharacterController.Instance.currentAnimator.SetTrigger("IdleTrigger");
            IsAvaible = true;
            firingCoroutine = null;
        }
    }

    public override void TryFireSingle()
    {
        
    }

    private IEnumerator AutoFireCoroutine()
    {
        while (true)
        {
            if (IsReloading)
            {
                yield break;
            }

            if (currentAmmo <= 0)
            {
                Debug.Log($"{WeaponName}: Had to reload...");
                StopFiring();
                Reload();

            }

            bool shot = ShootOneBullet();
            if (shot)
            {
                MyCharacterController.Instance.Shoot(Damage);
            }

            yield return new WaitForSeconds(FireWait);

        }
    }
}