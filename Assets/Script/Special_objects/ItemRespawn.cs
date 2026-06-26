using UnityEngine;

public class ItemRespawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    public float respawnDelay = 0.5f;
    
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Rigidbody rb;
    private bool isRespawning = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!isRespawning && other.CompareTag("OutOfMap"))
        {
            Respawn();
        }
    }
    
    public void Respawn()
    {
        if (isRespawning) return;
        
        isRespawning = true;
        
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        
        transform.position = originalPosition;
        transform.rotation = originalRotation;
        
        Invoke(nameof(ResetRespawningFlag), respawnDelay);
    }
    
    private void ResetRespawningFlag()
    {
        isRespawning = false;
    }
    
    public void UpdateSpawnPosition()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(originalPosition, 0.5f);
    }
}

