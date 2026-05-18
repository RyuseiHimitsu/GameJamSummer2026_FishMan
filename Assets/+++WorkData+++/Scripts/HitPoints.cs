using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HitPoints : MonoBehaviour
{
    [Header("Variables")]
    public int maxHitPoints;
    public int currentHitPoints;
    
    [Header("UIElements")]
    public Slider HealthSlider;

    void Start()
    {
        currentHitPoints = maxHitPoints;
        if (HealthSlider != null)
        {
            HealthSlider.maxValue = maxHitPoints;
            HealthSlider.value = currentHitPoints;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHitPoints -= damage;
        if (HealthSlider != null)
        {
            UpdateUI();
        }

        if (currentHitPoints <= 0)
        {
            if (!gameObject.CompareTag("Player"))
            {
                Destroy(gameObject);
            }
        }
    }

    public void UpdateUI()
    {
        HealthSlider.value = currentHitPoints;
    }

}
