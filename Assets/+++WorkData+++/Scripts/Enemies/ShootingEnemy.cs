using UnityEngine;

public class ShootingEnemy : MonoBehaviour
{ 
    public GameObject BulletObject;
    public Transform BulletSpawn;
    public float shootCooldown;
    public bool playerInRange;

    private float timer;

    void Update()
    {
        if (playerInRange)
        {
            timer += Time.deltaTime;

            if (timer > shootCooldown)
            {
                timer = 0;
                Shoot();
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
    

    void Shoot()
    {
        Instantiate(BulletObject, BulletSpawn.position, Quaternion.identity);
    }
}
