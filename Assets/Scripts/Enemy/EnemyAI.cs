using Unity.VisualScripting;
using UnityEngine;

public class EnemyAi : MonoBehaviour
{
    PlayerHealth playerHealth;
    // Store the current state of Enemies
    public EnemyState currentState;

    private Rigidbody2D rb;

    // Reference to the player to get player position 
    public Transform player;

    public bool canPatrol = true;

    //public PatrolRounts patrolRouts;
    // the usewd of header for the heading see in inspecter 
    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Detection")]
    public float detectionRange = 8f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    float attackTimer;

    [Header("Patrol")]
    // this is array List of patrol point used for enemies walk between
    public Transform[] patrolPoints;

    // the variable store current Patrol point index
    int currentPatrolIndex;

    // run once time when game is start
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (canPatrol)
        {
            currentState = EnemyState.Patrol;
        }
        else
        {
            currentState = EnemyState.Idle;
        }

        GameObject playerObj =
            GameObject.FindGameObjectWithTag("player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = player.GetComponent<PlayerHealth>();

            if (playerHealth == null)
            {
                Debug.LogError("PlayerHealth component missing on Player!");
            }
        }
        else
        {
            Debug.LogError("Player with tag 'player' not found!");
        }
    }

    void FaceDirection(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            // Horizontal
            if (direction.x > 0)
                transform.rotation = Quaternion.Euler(0, 0, 90);   // Right
            else
                transform.rotation = Quaternion.Euler(0, 0, -90);  // Left
        }
        else
        {
            // Vertical
            if (direction.y > 0)
                transform.rotation = Quaternion.Euler(0, 0, 180);  // Up
            else
                transform.rotation = Quaternion.Euler(0, 0, 0);    // Down
        }
    }
    void Update()
    {
        // Run behavior based on current state
        switch (currentState)
        {
            case EnemyState.Idle:
                break;

            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;

            case EnemyState.ReturnPatrol:
                ReturnToPatrol();
                break;
        }
        // this method check player distance every frame 
        CheckPlayerDistance();
        // the is used to count attack time
        attackTimer -= Time.deltaTime;
    }
    
    // the method create for the Enemy AI and detect Player Position
    void CheckPlayerDistance()
    {
        if (player == null)
            return;
        // the Calculate distance between enemy and player
        float distance = Vector2.Distance(transform.position,player.position);

        // if player come to close enough to attack
        if (distance <= attackRange)
        {
            currentState = EnemyState.Attack;
        }
        // if player is detected but not close enough so only chase player
        else if (distance <= detectionRange)
        {
            currentState = EnemyState.Chase;
        }
        else
        {
            if (canPatrol)
            {
                currentState = EnemyState.Patrol;
            }
            else
            {
                currentState = EnemyState.Idle;
            }
        }
    }

    // this method use to enemy patrol point movement
    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Debug.LogError("No Patrol Points Assigned!");
            return;
        }

        Transform targetPoint = patrolPoints[currentPatrolIndex];

        if (targetPoint == null)
        {
            Debug.LogError("Patrol Point is NULL!");
            return;
        }

        Vector2 direction =
            (targetPoint.position - transform.position).normalized;

        FaceDirection(direction);

        rb.MovePosition(
     Vector2.MoveTowards(
         rb.position,
         targetPoint.position,
         moveSpeed * Time.deltaTime));

        if (Vector2.Distance(
            transform.position,
            targetPoint.position) < 0.2f)
        {
            currentPatrolIndex++;

            if (currentPatrolIndex >= patrolPoints.Length)
            {
                currentPatrolIndex = 0;
            }
        }
    }

    // follow to the player
    void Chase()
{
    Vector2 direction = (player.position - transform.position).normalized;

    FaceDirection(direction);

        rb.MovePosition(
         Vector2.MoveTowards(
             rb.position,
             player.position,
             moveSpeed * Time.deltaTime));
    }

    // attack to the player
    void Attack()
    {
        // check if cooldown is finished
        if(attackTimer <= 0)
        {
            playerHealth.TakeDamage(10);

            Debug.Log("Enemy can hit to player");

            //reset cooldown
            attackTimer = attackCooldown;
        }
        //Debug.Log("Zombie Attacking");
    }


    // return back to patrol position
    void ReturnToPatrol()
    {
        if (canPatrol)
        {
            currentState = EnemyState.Patrol;
        }
        else
        {
            currentState = EnemyState.Idle;
        }
    }

    // Draw detection nd attack range in sence view
    void OnDrawGizmosSelected()
    {
        //yello circle = detection range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        //red circle = attack renge
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}