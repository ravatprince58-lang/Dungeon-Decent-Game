using UnityEngine;

public class BulletSystem : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 10;

    private Vector2 startPosition;
    public float maxDistance = 10f;



    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Record the starting position of the bullet
        startPosition = transform.position;

        rb = GetComponent<Rigidbody2D>();

        // This will make the bullet move in the direction it is facing (right) at the specified speed
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, 3f);
    }

    // Update is called once per frame
    void Update()
    {
        // Check the distance from the starting position
        float distance = Vector2.Distance(startPosition, transform.position);

        if (distance >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    // This method is called when the bullet collides with another collider (2D)
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the collided object has the tag "Enemy"
        if (other.CompareTag("Enemy"))
        {
            // Try to get the EnemyHealth component from the collided object
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            //  If the EnemyHealth component exists, call the TakeDamage method to apply damage
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
