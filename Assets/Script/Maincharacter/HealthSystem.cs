using UnityEngine;
using System.Collections;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;           
    public int currentHealth;           
    [Header("Damage Effects")]
    public float knockbackForce = 5f; 
    public float invincibleTime = 1f;
    public Color damageColor = Color.red; 
    [Header("Respawn Settings")]
    public Transform respawnPoint;
    
    private bool isInvincible = false;
    public bool hasShield = false;
    private Rigidbody rb;                 
    private Renderer[] renderers;        
    private Color[] originalColors; 
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        renderers = GetComponentsInChildren<Renderer>();
        
        //keep original colors for damage effect
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].material.HasProperty("_Color"))
            {
                originalColors[i] = renderers[i].material.color;
            }
        }
        
        currentHealth = maxHealth;
        UpdateHealthUI();
    }
    
    //damage handling
    public void TakeDamage(int damage, Vector3 damageDirection)
    {
        if (isInvincible) return;
        
        //use shield before taking damage
        if (hasShield)
        {
            hasShield = false;
            StartCoroutine(ShieldEffect(5f, Color.blue));
            
            //always add a emoji when use any power
            if (GameManager.Instance != null && GameManager.Instance.star != null)
            {
                GameManager.Instance.createEmoji.ShowEmoji(GameManager.Instance.star);
            }
            return;
        }
    
        currentHealth -= damage;
        UpdateHealthUI();

        //show hurt emoji
        if (GameManager.Instance != null && GameManager.Instance.sad != null)
        {
            GameManager.Instance.createEmoji.ShowEmoji(GameManager.Instance.sad);
        }

        //knockback effect,make a opposite force to player (temporarily disabled)
        /*
        if (rb != null && damageDirection != Vector3.zero)
        {
            Vector3 knockbackDirection = -damageDirection;
            knockbackDirection.y = 0f;
            if (knockbackDirection.sqrMagnitude < 0.0001f)
            {
                knockbackDirection = -transform.forward;
                knockbackDirection.y = 0f;
                if (knockbackDirection.sqrMagnitude < 0.0001f)
                {
                    knockbackDirection = Vector3.back;
                }
            }

            knockbackDirection = knockbackDirection.normalized;
            rb.AddForce(knockbackDirection * knockbackForce, ForceMode.Impulse);
        }
        */

        //death check
        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
        }
        else
        {
            StartCoroutine(DamageEffect());
        }
    }

    private void UpdateHealthUI()
    {
        if (GameManager.Instance != null && GameManager.Instance.healthText != null)
        {
            GameManager.Instance.UpdateHealthUI(currentHealth, maxHealth);
        }
    }

    //damage effect and invincibility duration
    private IEnumerator DamageEffect()
    {
        isInvincible = true;

        //switch red and original color 3 times
        float flashInterval = invincibleTime / 6;
        
        for (int flash = 0; flash < 3; flash++)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].material.HasProperty("_Color"))
                {
                    renderers[i].material.color = damageColor;
                }
            }
            
            yield return new WaitForSeconds(flashInterval);
            
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].material.HasProperty("_Color"))
                {
                    renderers[i].material.color = originalColors[i];
                }
            }
            
            yield return new WaitForSeconds(flashInterval);
        }
        
        isInvincible = false;
    }

    private IEnumerator Die()
    {
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(Respawn());
    }


    //if the player fall off the map, deal one damage and use spawn to save him
    [System.Obsolete]
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("OutOfMap"))
        {
            currentHealth -= 1;
            UpdateHealthUI();

            //show hurt emoji
            if (GameManager.Instance != null && GameManager.Instance.sad != null)
            {
                GameManager.Instance.createEmoji.ShowEmoji(GameManager.Instance.sad);
            }
            //reset position
            if (respawnPoint != null)
            {
                transform.position = respawnPoint.position;
                rb.velocity = Vector3.zero;
            }
        }
    }

    //respawn process
    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(0.3f);
        //reset position
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
        }

        //restore health
        currentHealth = maxHealth;
        UpdateHealthUI();

        //no idea of reset, effects. add that in the future.

    }

    //turn player to blue to show the shield is working
    private IEnumerator ShieldEffect(float duration, Color shieldColor)
    {
        isInvincible = true;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].material.HasProperty("_Color"))
            {
                renderers[i].material.color = shieldColor;
            }
        }
        yield return new WaitForSeconds(duration);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].material.HasProperty("_Color"))
            {
                renderers[i].material.color = originalColors[i];
            }
        }
        isInvincible = false;
    }
    
    //handle damage from objects with damage tags
    private void OnCollisionEnter(Collision collision)
    {
        GameObject obj = collision.gameObject;

        //create kinds of  damage 3 object to let shield become more useful
        //so player can not use the short invincibility to pass some hard parts
        for (int i = 1; i <= 3; i++)
        {
            string damageTag = "Damage" + i;
            if (obj.CompareTag(damageTag))
            {
                Vector3 damageDir = transform.position - collision.contacts[0].point;
                damageDir.y = 0;
                TakeDamage(i, damageDir);
                return;
            }
        }
        // old damage tag logic
        if (obj.CompareTag("Damage"))
        {
            Vector3 damageDir = transform.position - collision.contacts[0].point;
            damageDir.y = 0;
            TakeDamage(1, damageDir);
        }
    }
}
