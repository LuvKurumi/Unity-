using System.Collections.Generic;
using UnityEngine;

public class KnifeSpinTrap : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] private Transform rotatingPart;
    [SerializeField] private Vector3 axis = Vector3.up;
    [SerializeField] private float speedDegreesPerSecond = 180f;
    [SerializeField] private bool clockwise = true;

    [Header("Damage")]
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float damageCooldown = 0.5f;
    [SerializeField] private string playerTag = "Player";

    private Collider trapCollider;
    private readonly Dictionary<HealthSystem, float> lastDamageTimes = new Dictionary<HealthSystem, float>();

    void Awake()
    {
        trapCollider = GetComponent<Collider>();
        if (rotatingPart == null)
        {
            rotatingPart = transform;
        }
    }

    void Update()
    {
        if (rotatingPart == null)
        {
            return;
        }

        float direction = clockwise ? -1f : 1f;
        rotatingPart.Rotate(axis.normalized, direction * speedDegreesPerSecond * Time.deltaTime, Space.Self);
    }

    void OnDisable()
    {
        lastDamageTimes.Clear();
    }

    void OnTriggerEnter(Collider other)
    {
        TryDealDamage(other);
    }

    void OnTriggerStay(Collider other)
    {
        TryDealDamage(other);
    }

    void OnTriggerExit(Collider other)
    {
        ClearDamageTimer(other);
    }

    void OnCollisionEnter(Collision collision)
    {
        TryDealDamage(collision.collider);
    }

    void OnCollisionStay(Collision collision)
    {
        TryDealDamage(collision.collider);
    }

    void OnCollisionExit(Collision collision)
    {
        ClearDamageTimer(collision.collider);
    }

    private void TryDealDamage(Collider other)
    {
        HealthSystem targetHealth = GetHealth(other);
        if (targetHealth == null)
        {
            return;
        }

        if (damageCooldown > 0f && lastDamageTimes.TryGetValue(targetHealth, out float lastTime))
        {
            if (Time.time < lastTime + damageCooldown)
            {
                return;
            }
        }

        Vector3 damageDirection = targetHealth.transform.position - rotatingPart.position;
        if (damageDirection.sqrMagnitude < 0.0001f)
        {
            damageDirection = rotatingPart.forward;
        }

        targetHealth.TakeDamage(damageAmount, damageDirection);
        lastDamageTimes[targetHealth] = Time.time;
    }

    private void ClearDamageTimer(Collider other)
    {
        HealthSystem targetHealth = GetHealth(other);
        if (targetHealth != null && lastDamageTimes.ContainsKey(targetHealth))
        {
            lastDamageTimes.Remove(targetHealth);
        }
    }

    private HealthSystem GetHealth(Collider other)
    {
        HealthSystem health = other.GetComponent<HealthSystem>() ?? other.GetComponentInParent<HealthSystem>();
        if (health == null)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(playerTag) && !health.CompareTag(playerTag))
        {
            return null;
        }

        return health;
    }
}
