using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Enemy : MonoBehaviour
{
    public Health myEnemyHealth;
    public Transform Player;
    public GameObject lookAtBar;
    public Image myEnemyHealthBarUI;
    public Image myEnemyHealthBarUIEffect;

    private void Start()
    {
        myEnemyHealth = GetComponent<Health>();
        myEnemyHealth.SetTarget(100f);
        Player = GameObject.FindGameObjectWithTag("MainPlayer").GetComponentInChildren<Camera>().transform;
        
    }

    void LateUpdate()
    {
        if (Player != null)
        {
            lookAtBar.transform.LookAt(lookAtBar.transform.position + Player.forward);
        }
    }
    private void Update()
    {
        if (myEnemyHealthBarUIEffect.fillAmount > myEnemyHealthBarUI.fillAmount)
        {
            myEnemyHealthBarUIEffect.fillAmount = Mathf.Lerp(
                myEnemyHealthBarUIEffect.fillAmount,
                myEnemyHealthBarUI.fillAmount,
                2 * Time.deltaTime
            );
        }

    }
    public void TakeDamage(float damage)
    {

        

        if (myEnemyHealth != null && myEnemyHealth.IsReady)
        {
            myEnemyHealth.ApplyDamage(damage);
        }
        myEnemyHealthBarUI.fillAmount = myEnemyHealth.hp / myEnemyHealth.maxHp;
    }







}