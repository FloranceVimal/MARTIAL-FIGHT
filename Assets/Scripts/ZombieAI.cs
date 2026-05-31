using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    [Header("Targeting")]
    public Transform playerToChase;
    
    [Header("Zombie Stats")]
    public float moveSpeed = 3f;
    public float attackRange = 1.5f; 
    public float timeBetweenAttacks = 1f; 

    private Rigidbody2D rb;
    private Animator anim;
    private Health myHealth;
    private float attackTimer;

    void Start()
    {
        // Read the sticky note from the Main Menu
        if (PlayerPrefs.GetInt("IsSinglePlayer", 0) == 0)
        {
            this.enabled = false; 
            return; 
        }

        if (GetComponent<Movement>() != null)
        {
            GetComponent<Movement>().enabled = false;
        }

        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        myHealth = GetComponent<Health>();
    }

    void Update()
    {
        if (myHealth.currentHealth <= 0 || playerToChase == null) return;
        
        float distanceToPlayer = Vector2.Distance(transform.position, playerToChase.position);
        attackTimer -= Time.deltaTime;
        
        if (distanceToPlayer > attackRange)
        {
            Chase();
        }
        else if (attackTimer <= 0)
        {
            Attack();
        }
        
        anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        anim.SetBool("IsGrounded", true);
    }

    private void Chase()
    {
        float direction = playerToChase.position.x < transform.position.x ? -1f : 1f;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        
        Vector3 currentScale = transform.localScale;
        currentScale.x = Mathf.Abs(currentScale.x) * direction;
        transform.localScale = currentScale;
    }
    
    private void Attack()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetTrigger("Attack");
        attackTimer = timeBetweenAttacks;
    }
}