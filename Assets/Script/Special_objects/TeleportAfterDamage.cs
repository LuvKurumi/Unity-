using UnityEngine;
using System.Collections;

public class TeleportAfterDamage : MonoBehaviour
{
    [Header("Teleport Settings")]
    public Transform teleportDestination;
    public float teleportDelay = 0.2f;
    private bool canTeleport = true;
    
    //checks if teleport destination is set
    private void Start()
    {
        if (teleportDestination == null)
        {
            Debug.LogError("Teleport destination is not set for " + gameObject.name);
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        TryTeleport(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTeleport(other);
    }

    private void TryTeleport(Collider other)
    {
        if (!canTeleport || teleportDestination == null || other == null)
        {
            return;
        }

        GameObject target = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
        if (target == null || !target.CompareTag("Player"))
        {
            return;
        }

        canTeleport = false;
        StartCoroutine(TeleportPlayerAfterDelay(target));
    }

    //not continous teleport
    private IEnumerator TeleportPlayerAfterDelay(GameObject player)
    {
        yield return new WaitForSeconds(teleportDelay);
        
        player.transform.position = teleportDestination.position;
        
        yield return new WaitForSeconds(1.0f);
        canTeleport = true;
    }
}
