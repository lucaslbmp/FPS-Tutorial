using UnityEngine;

public class PickHandgunAmmo : MonoBehaviour
{
    [SerializeField] AudioSource ammoCollectSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        ammoCollectSound.Play();
        GlobalAmmo.handgunAmmoCount += 5;
        Destroy(this.gameObject);
    }
}
