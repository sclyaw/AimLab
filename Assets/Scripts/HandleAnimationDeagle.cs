using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandleAnimationDeagle : MonoBehaviour
{

    public MyCharacterController characterController;


    public void EndAnimationForDeagle()
    {
        characterController.currentAnimator.ResetTrigger("ShootTrigger");   
        characterController.currentAnimator.SetTrigger("IdleTrigger");

    }

    public void DeagleIsAvaible()
    {
        characterController.activeWeapon.IsAvaible = true;
    }
}
