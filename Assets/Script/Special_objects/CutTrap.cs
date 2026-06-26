using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeTrap : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Transform knifeHead;
    [SerializeField] private bool cutUpward = false;
    [SerializeField] private Vector3 dropDirection = Vector3.down;
    [SerializeField] private float dropDistance = 2f;
    [SerializeField] private float dropSpeed = 8f;
    [SerializeField] private float riseSpeed = 3f;

    [Header("Timing")]
    [SerializeField] private float waitAtTop = 1f;
    [SerializeField] private float waitAtBottom = 0.5f;

    [Header("Damage")]
    [SerializeField] private int damageAmount = 1;
    [SerializeField] private float damageCooldown = 0.5f;
    [SerializeField] private string playerTag = "Player";

    private Vector3 topPosition;
    private Vector3 bottomPosition;
    private Coroutine moveRoutine;
    private Collider trapCollider;
    private readonly Dictionary<HealthSystem, float> lastDamageTimes = new Dictionary<HealthSystem, float>();

    void Awake()
    {
        trapCollider = GetComponent<Collider>();
    }

    void Start()
    {
        if (knifeHead == null)
        {
            knifeHead = transform;
        }

        // Use cutUpward option to override direction
        Vector3 direction;
        if (cutUpward)
        {
            direction = Vector3.up;
        }
        else
        {
            direction = dropDirection.sqrMagnitude > 0f ? dropDirection.normalized : Vector3.down;
        }
        
        topPosition = knifeHead.position;
        bottomPosition = topPosition + direction * dropDistance;

        moveRoutine = StartCoroutine(MoveLoop());
    }

    void OnDisable()
    {
        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }

        lastDamageTimes.Clear();
    }

    private IEnumerator MoveLoop()
    {
        while (true)
        {
            yield return MoveTo(bottomPosition, dropSpeed);
            if (waitAtBottom > 0f)
            {
                yield return new WaitForSeconds(waitAtBottom);
            }

            yield return MoveTo(topPosition, riseSpeed);
            if (waitAtTop > 0f)
            {
                yield return new WaitForSeconds(waitAtTop);
            }
        }
    }

    private IEnumerator MoveTo(Vector3 targetPosition, float speed)
    {
        while (Vector3.Distance(knifeHead.position, targetPosition) > 0.01f)
        {
            knifeHead.position = Vector3.MoveTowards(
                knifeHead.position,
                targetPosition,
                Mathf.Max(0.01f, speed) * Time.deltaTime
            );
            yield return null;
        }

        knifeHead.position = targetPosition;
    }

    void OnTriggerEnter(Collider other)
    {
        if (trapCollider == null || !trapCollider.isTrigger)
        {
            return;
        }

        TryDealDamage(other);
    }

    void OnTriggerStay(Collider other)
    {
        if (trapCollider == null || !trapCollider.isTrigger)
        {
            return;
        }

        TryDealDamage(other);
    }

    void OnTriggerExit(Collider other)
    {
        if (trapCollider == null || !trapCollider.isTrigger)
        {
            return;
        }

        ClearDamageTimer(other);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (trapCollider == null || trapCollider.isTrigger)
        {
            return;
        }

        TryDealDamage(collision.collider);
    }

    void OnCollisionStay(Collision collision)
    {
        if (trapCollider == null || trapCollider.isTrigger)
        {
            return;
        }

        TryDealDamage(collision.collider);
    }

    void OnCollisionExit(Collision collision)
    {
        if (trapCollider == null || trapCollider.isTrigger)
        {
            return;
        }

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

        Vector3 damageDirection = targetHealth.transform.position - knifeHead.position;
        if (damageDirection.sqrMagnitude < 0.0001f)
        {
            Vector3 fallback = dropDirection.sqrMagnitude > 0f ? -dropDirection.normalized : Vector3.forward;
            damageDirection = fallback;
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

    void OnDrawGizmosSelected()
    {
        Transform previewTransform = knifeHead != null ? knifeHead : transform;
        Vector3 previewOrigin = Application.isPlaying ? topPosition : previewTransform.position;
        
        // Use cutUpward option to determine direction
        Vector3 direction;
        if (cutUpward)
        {
            direction = Vector3.up;
        }
        else
        {
            direction = dropDirection.sqrMagnitude > 0f ? dropDirection.normalized : Vector3.down;
        }
        
        Vector3 previewBottom = previewOrigin + direction * dropDistance;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(previewOrigin, previewBottom);
        Gizmos.DrawSphere(previewOrigin, 0.05f);
        Gizmos.DrawSphere(previewBottom, 0.05f);
    }
}
