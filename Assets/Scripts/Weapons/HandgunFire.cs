using System.Collections;
using UnityEngine;
using  UnityEngine.InputSystem;

public class HandgunFire : MonoBehaviour
{
    [SerializeField] AudioSource gunFireSound;
    [SerializeField] AudioSource gunEmptySound;
    [SerializeField] GameObject handgun;
    [SerializeField] bool canFire; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            if(canFire == true)
            {
                if(GlobalAmmo.handgunAmmoCount > 0)
                {
                    canFire = false;
                    StartCoroutine(FiringGun());
                } else
                {
                    canFire = false;
                    StartCoroutine(EmptyGun());
                }
            }  
        }
    }

    IEnumerator FiringGun()
    {
        gunFireSound.Play();
        GlobalAmmo.handgunAmmoCount -= 1;
        handgun.GetComponent<Animator>().Play("HandgunFire");
        yield return new WaitForSeconds(0.5f);
        handgun.GetComponent<Animator>().Play("Idle");
        canFire = true;
    }

    IEnumerator EmptyGun()
    {
        gunEmptySound.Play();
        yield return new WaitForSeconds(0.6f);
        canFire = true;
    }
}
