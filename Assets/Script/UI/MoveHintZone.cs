using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MoveHintZone : MonoBehaviour
{
    [SerializeField] private MoveHintUI moveHintUI;
    [SerializeField] private string playerTag = "Player";

    private Collider zoneCollider;
    private bool playerInside = false;

    void Awake()
    {
        zoneCollider = GetComponent<Collider>();
        if (zoneCollider == null)
        {
            Debug.LogError($"{nameof(MoveHintZone)} requires a collider.", this);
            enabled = false;
            return;
        }

        zoneCollider.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other))
        {
            return;
        }

        if (!playerInside)
        {
            playerInside = true;
            if (moveHintUI != null)
            {
                moveHintUI.ShowHint();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other))
        {
            return;
        }

        if (playerInside)
        {
            playerInside = false;
            if (moveHintUI != null)
            {
                moveHintUI.HideHint();
            }
        }
    }

    void OnDisable()
    {
        playerInside = false;
        if (moveHintUI != null)
        {
            moveHintUI.HideHint();
        }
    }

    private bool IsPlayer(Collider other)
    {
        if (other == null)
        {
            return false;
        }

        if (string.IsNullOrEmpty(playerTag))
        {
            return true;
        }

        if (other.CompareTag(playerTag))
        {
            return true;
        }

        Rigidbody attachedRigidbody = other.attachedRigidbody;
        if (attachedRigidbody != null && attachedRigidbody.CompareTag(playerTag))
        {
            return true;
        }

        Transform root = other.transform.root;
        return root != null && root.CompareTag(playerTag);
    }
}
