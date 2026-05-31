using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI")]
    public Image healthBar;

    [Header("Knockback Settings")]
    public float knockbackForce = 5f;
    public float knockbackTime = 0.2f;

    [Header("Visual Effects")]
    public SpriteRenderer spriteRenderer;
    public Color damageColor = Color.red;
    public float flashDuration = 0.1f;

    private Rigidbody2D rb;
    private Movement movementScript;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<Movement>();
        UpdateHealthBar();
        
        if (rb == null) Debug.LogError("WARNING: " + gameObject.name + " is missing a Rigidbody2D!");
        if (movementScript == null) Debug.LogError("WARNING: " + gameObject.name + " is missing the Movement script!");
    }

    public void TakeDamage(int damageAmount, Transform attacker)
    {
        currentHealth -= damageAmount;
        Debug.Log(gameObject.name + " took " + damageAmount + " damage! Health left: " + currentHealth);
        
        UpdateHealthBar();
        
        float knockbackDirection = attacker.position.x < transform.position.x ? 1f : -1f;
        StartCoroutine(KnockbackRoutine(knockbackDirection));
        
        if (spriteRenderer != null) 
        {
            StartCoroutine(FlashRoutine());
        }
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    private IEnumerator FlashRoutine()
    {
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = damageColor;       
        yield return new WaitForSeconds(flashDuration);        
        spriteRenderer.color = originalColor;
    }

    private void Die()
    {
        FindObjectOfType<GameManager>().Knockout(this.gameObject);
    }
    
    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    private IEnumerator KnockbackRoutine(float direction)
    {
        ZombieAI aiScript = GetComponent<ZombieAI>();
        bool wasHuman = movementScript.enabled;
        bool wasZombie = (aiScript != null && aiScript.enabled);
        
        movementScript.enabled = false;
        if (aiScript != null) aiScript.enabled = false;
        
        rb.linearVelocity = new Vector2(direction * knockbackForce, knockbackForce / 2f);
        
        yield return new WaitForSeconds(knockbackTime);
        
        if (currentHealth <= 0) yield break; // Do not revive dead characters
        
        if (wasHuman) movementScript.enabled = true;
        if (wasZombie) aiScript.enabled = true;
    }
}