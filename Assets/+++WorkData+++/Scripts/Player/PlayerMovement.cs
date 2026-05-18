using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private Transform turnPivot;
    private Rigidbody2D rb;
    public float moveSpeed = 5f;
    public float horizontalMovement;

    [Header("Jumping")]
    public float jumpPower = 10f;
    public int maxJumps = 2;
    private int jumpsRemaining;

    [Header("GroundCheck")]
    public Transform groundCheckPos;
    public Vector2 groundCheckSize = new Vector2(0.49f, 0.03f);
    public LayerMask groundLayer;

    [Header("Gravity")]
    public float baseGravity= 2f;
    public float maxFallSpeed = 18f;
    public float fallGravityMult = 2f;
    
    [Header("Animation")]
    public float MoveInput;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); 
    }
    
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, rb.linearVelocity.y);
        
        if (horizontalMovement != 0)
        {
            turnPivot.rotation = Quaternion.LookRotation(Vector3.forward, rb.linearVelocity);
        }
        
        if(rb.linearVelocity.y < 0)
        {
            rb.gravityScale = baseGravity * fallGravityMult; 
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -maxFallSpeed)); 
        }
        else
        {
            rb.gravityScale = baseGravity;
        }

        GroundCheck();
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
        MoveInput = context.ReadValue<Vector2>().x;
        if (MoveInput < -0.0001)
        {
            //animator.SetBool("FacingLeft", true);
            //animator.SetBool("FacingRight", false);
        }
        if (MoveInput > 0.0001)
        {
            //animator.SetBool("FacingLeft", false);
            //animator.SetBool("FacingRight", true);
        }
        if (MoveInput == 0)
        {
            //animator.SetBool("FacingRight", false);
            //animator.SetBool("FacingLeft", false);
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if(jumpsRemaining > 0)
        {
            if (context.performed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
                jumpsRemaining--;
            }
            else if (context.canceled && rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
                jumpsRemaining--;
            }
        }
    }

    private void GroundCheck()
    {
        if (Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer)) 
        {
            jumpsRemaining = maxJumps;
        }
    }
    
}
