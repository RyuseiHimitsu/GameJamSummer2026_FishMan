using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class HitPoints : MonoBehaviour
{
    [Header("Variables")]
    public int maxHitPoints;
    public int currentHitPoints;
    
    [Header("UIElements")]
    public Slider HealthSlider;

    public GameObject LosePanel;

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
            AudioManager.instance.PlayerHitSoundPlay();
        }
        else
        {
            AudioManager.instance.EnemyHitSoundPlay();
        }

        if (currentHitPoints <= 0)
        {
            if (!gameObject.CompareTag("Player"))
            {
                Destroy(gameObject);
            }

            if (gameObject.CompareTag("Player"))
            {
                LosePanel.SetActive(true);
            }
        }
    }

    public void UpdateUI()
    {
        HealthSlider.value = currentHitPoints;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //if script on player
        if (gameObject.CompareTag("Player"))
        {
            if (collision.gameObject.CompareTag("DoesDamage") || collision.gameObject.CompareTag("Enemy"))
            {
                if (!SwitchManager.instance.playerHasLegs)
                {
                    TakeDamage(1);
                }
            }
        }

        //if script on enemy
        if (gameObject.CompareTag("Enemy"))
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                if (SwitchManager.instance.playerHasLegs)
                {
                    TakeDamage(1);
                }
            }
        }
    }

}
