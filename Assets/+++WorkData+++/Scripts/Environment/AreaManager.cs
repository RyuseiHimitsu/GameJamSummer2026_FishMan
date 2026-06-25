using Unity.VisualScripting;
using UnityEngine;

public class AreaManager : MonoBehaviour
{
    public GameObject WinScreen;
    void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") && gameObject.CompareTag("DeathArea"))
        {
            HitPoints hitPoints = other.GetComponent<HitPoints>();
            hitPoints.TakeDamage(999);
        }

        if (other.gameObject.CompareTag("Player") && gameObject.CompareTag("WinArea"))
        {
            WinScreen.SetActive(true);
        }
    }
}
