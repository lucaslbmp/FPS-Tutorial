using UnityEngine;

public class GlobalAmmo : MonoBehaviour
{
    public static int handgunAmmoCount = 2;
    [SerializeField] GameObject remainingAmmoDisplay;

    // Update is called once per frame
    void Update()
    {
        remainingAmmoDisplay.GetComponent<TMPro.TMP_Text>().text = "" + handgunAmmoCount;
    }
}
