using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHp;
    public float hp { get; private set; }
    public bool IsReady = false;
    public bool IsDead => hp > 0 && IsReady;

    public GameObject explodeVFX;

    //private void Awake()
    //{
    //    ResetTarget();
    //}

    public void SetTarget(float SettingHp)
    {
        maxHp = SettingHp;
        ResetHp();
        IsReady = true;
    }

    public void ResetHp()
    {
        hp = maxHp;
        Debug.Log($"Can tam dolu:{hp}/{maxHp}");
    }

    public void ApplyDamage(float dmg)
    {
        if (hp <= 0)
        {
            Debug.Log("Hedef kullanýlamýyor.");
            return;
        }

        hp -= dmg;
        if (hp < 0) hp = 0;
        Debug.Log($"Hedef {dmg} hasar aldý, kalan saðlýk = {hp}/{maxHp}");

        if (hp == 0)
        {
            Debug.Log("Hedefin caný tükendi.");
            SpawnManager.Instance.enemyCount--;
            UI_Manager.Instance.enemyCounter++;
            UI_Manager.Instance.UpdateEnemyCounter();
            GameObject vfx = Instantiate(explodeVFX, transform.position, Quaternion.identity);
            Destroy(vfx, 3f);
            Destroy(gameObject);
         
                

        }

    }
}