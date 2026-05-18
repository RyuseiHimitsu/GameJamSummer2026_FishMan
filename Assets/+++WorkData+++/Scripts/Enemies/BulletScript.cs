using System.Collections;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public float force;
    public Rigidbody2D rb;
    public Rigidbody2D target;
    public Vector2 direction;

    void Start()
    {
        target = FindFirstObjectByType<PlayerMovement>().gameObject.GetComponent<Rigidbody2D>();
        direction = target.transform.position;
        StartCoroutine(BulletDespawn());
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, direction, force * Time.deltaTime);
        if (transform.position == target.transform.position)
        {
            Destroy(gameObject);
        }
    }
    

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(transform.gameObject);
        }

        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("DAMAGE");
            Destroy(transform.gameObject);
        }
    }
    
    
    IEnumerator BulletDespawn()
    {
        yield return new WaitForSeconds(5);
        Debug.Log("Destroying bullet");
        Destroy(gameObject);
    }
}
