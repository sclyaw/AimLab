using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbsWeapon : MonoBehaviour, IWeapon
{
    public abstract string WeaponName { get; }
    public abstract int MaxAmmo { get; }

    public int currentAmmo;
    public int CurrentAmmo => currentAmmo;
    public abstract float FireRate { get; }

    public abstract float VerticalRecoil { get; }

    public abstract float HorizontalRecoil { get; }

    public abstract float RecoilRecoverySpeed { get; }
        
    public abstract float RecoilSnappiness { get; }

    public float FireWait => 60f / FireRate;
    public abstract float Damage { get; }
    public abstract float ReloadTime { get; }

    public Coroutine firingCoroutine;

    public Coroutine reloadCoroutine;

    public bool IsAvaible { get; set; } = true;
    public bool IsReloading { get; set; } = false;

    //public bool CanFire => !IsReloading && currentAmmo > 0 && IsAvaible;

    public Transform firePointWeapon;


    protected virtual void Awake()
    {
        currentAmmo = MaxAmmo;
    }

    public abstract void StartFiring(); 
    public abstract void StopFiring();
    public abstract void TryFireSingle();

    public virtual void Reload()
    {
        if (IsReloading)
        {
            Debug.Log($"{WeaponName} zaten dolduruluyor.");
            return;
        }

        if (currentAmmo == MaxAmmo)
        {
            Debug.Log($"{WeaponName} zaten dolu.");
            return;
        }

        if (firingCoroutine != null)
        {
            StopCoroutine(firingCoroutine);
            firingCoroutine = null;
        }

        reloadCoroutine = StartCoroutine(ReloadCoroutine());
    }

    protected virtual IEnumerator ReloadCoroutine()
    {
        float timer = 0f;
        

        IsReloading = true;
        Debug.Log($"{WeaponName} reloading... ({ReloadTime} sn)");

        UI_Manager.Instance.ammoFillImageObject.SetActive(true);
        while (timer < ReloadTime)
        {
            timer += Time.deltaTime;
            UI_Manager.Instance.ammoFillImage.fillAmount = timer / ReloadTime;
            yield return null;
        }

        UI_Manager.Instance.ammoFillImage.fillAmount = 0f;
        UI_Manager.Instance.ammoFillImageObject.SetActive(false);

        currentAmmo = MaxAmmo;
        IsReloading = false;
        Debug.Log($"{WeaponName}: Reload completed. ({currentAmmo}/{MaxAmmo})");
        IsAvaible = true;
        UI_Manager.Instance.UpdateAmmo(currentAmmo, MaxAmmo);

    }

    protected bool ShootOneBullet()
    {

        if (!IsAvaible)
        {
            Debug.Log($"{WeaponName} is not available...");
        }

        if (IsReloading)
        {
            Debug.Log($"{WeaponName} reloading...");
            return false;
        }

        if (currentAmmo <= 0)
        {
            Reload();
            Debug.Log($"{WeaponName} is empty...");
            return false;
        }

        currentAmmo--;
        UI_Manager.Instance.UpdateAmmo(currentAmmo, MaxAmmo);
        Debug.Log($"{WeaponName} ateþ edildi. Kalan mermi: {currentAmmo}/{MaxAmmo}");
        if (currentAmmo == 0)
        {
            //Reload();
            Debug.Log($"{WeaponName}: is empty...");
        }

        return true;
    }
}