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

    public Animator playerAnimator;
    public Animator iconAnimator;
    public Animator flashAnimator;
    
    public static SwitchManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        StartCoroutine(StateChangeLoop());
    }

    private IEnumerator StateChangeLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeBetweenSwitches-4);
            flashAnimator.SetTrigger("flash");
            yield return new WaitForSeconds(4f);
            AudioManager.instance.StateChangePlay();
            playerHasLegs = !playerHasLegs;
            PlayerStateCheck();
            Debug.Log("FISH!");
        }
    }

    private void PlayerStateCheck()
    {
        if (playerHasLegs)
        {
            playerMovement.maxJumps = 1;
            spriteRenderer.sprite = LegsSprite;
            playerAnimator.SetBool("IsSwimming", false);
            iconAnimator.SetBool("hasTail", false);
        }
        else
        {
            playerMovement.maxJumps = 2;
            spriteRenderer.sprite = TailSprite;
            playerAnimator.SetBool("IsSwimming", true);
            iconAnimator.SetBool("hasTail", true);
        }
    }
}
