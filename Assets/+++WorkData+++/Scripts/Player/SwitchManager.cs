using System.Collections;
using UnityEngine;

public class SwitchManager : MonoBehaviour
{

    public bool playerHasLegs;
    public int timeBetweenSwitches;
    public float jumpBoost;
    
    private PlayerMovement playerMovement;
    [SerializeField] SpriteRenderer spriteRenderer;
    
    public Sprite LegsSprite;
    public Sprite TailSprite;
    
    void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        StartCoroutine(StateChangeLoop());
    }

    private IEnumerator StateChangeLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeBetweenSwitches);
            playerHasLegs = !playerHasLegs;
            PlayerStateCheck();
            Debug.Log("FISH!");
        }
    }

    private void PlayerStateCheck()
    {
        if (playerHasLegs)
        {
            playerMovement.jumpPower = playerMovement.jumpPower - jumpBoost;
            spriteRenderer.sprite = LegsSprite;
        }
        else
        {
            playerMovement.jumpPower = playerMovement.jumpPower + jumpBoost;
            spriteRenderer.sprite = TailSprite;
        }
    }
}
