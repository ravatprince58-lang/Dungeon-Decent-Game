using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5;

   private Rigidbody2D rb;
   private Vector2 movement;

    void Start ()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if(movement.x > 0) // right 
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
        else if (movement.x < 0) // left
        {
            transform.rotation = Quaternion.Euler(0, 0, -90); 
        }
        else if (movement.y > 0) // up
        {
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        else if (movement.y < 0) // down
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement.normalized * speed;
    }
}
