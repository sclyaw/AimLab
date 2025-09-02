using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UI_Manager : MonoBehaviour
{
    public static UI_Manager Instance { get; private set; }
    public Image ImageAK;
    public Image ImageDeagle;

    public TextMeshProUGUI TextAmmo;

    public Image ammoFillImage;
    public GameObject ammoFillImageObject;

    public TextMeshProUGUI enemyCounterUI;
    public int enemyCounter;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this.gameObject);
        Instance = this;
    }

    private void Start()
    {
        
    }


    public void ChangeSelector()
    {
        if (ImageAK.gameObject.activeSelf)
        {
            ImageAK.gameObject.SetActive(false);
            ImageDeagle.gameObject.SetActive(true);
        }
        else
        {
            ImageAK.gameObject.SetActive(true);
            ImageDeagle.gameObject.SetActive(false);    
        }
    }

    public void UpdateAmmo(int current, int max)
    {
        TextAmmo.text = $"{current} - {max}";
    }

    public void UpdateEnemyCounter()
    {
        enemyCounterUI.text = $"{enemyCounter}";


    }
}