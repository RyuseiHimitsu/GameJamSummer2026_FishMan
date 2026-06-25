using UnityEngine;

public class MovingEnemy : MonoBehaviour
{
    public float speed;
    public int startingPoint;
    public Transform[] points;
    [SerializeField] Transform target;
    
    private SpriteRenderer spriteRenderer;
    private bool isFacingRight = false;
    private float horizontal;

    private int i;

    void Start()
    {
        transform.position = points[startingPoint].position; //sets enemy to starting point
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        Flip();
        if (Vector2.Distance(transform.position, points[i].position) < 0.02f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0;
            }
            isFacingRight = !isFacingRight;
        }
        
        //moving enemy
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && transform.position.y < collision.transform.position.y)
        {
            //collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            //collision.transform.SetParent(null);
        }
    }
    private void Flip()
    {
        if (isFacingRight)
        {
            spriteRenderer.flipX = false;
        }

        if (!isFacingRight)
        {
            spriteRenderer.flipX = true;
        }
    }
}
