using UnityEngine;

//put damage tag on some project so it can cause damage. The damage codes is put in control or health? i think 
//

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float rotationSpeed = 10f;
    private float jumpHighPower = 0f;
    private float jumpHighTime = 0f;
    
    public Camera playerCamera;

    [Header("Interaction Settings")]
    public float interactRange = 1f;
    public bool hasMeltPower = false;

    public bool HasJumpBoost => jumpHighTime > 0f;

    [Header("Spawn Settings")]
    public Transform spawnPoint;

    private Rigidbody rb;
    private bool isGrounded = true;
    private int groundContacts = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position;
        }
    }

    void Update()
    {
        //move by wasd
        float h = 0f;
        float v = 0f;

        if (Input.GetKey(KeyCode.A)) h = -1f;
        if (Input.GetKey(KeyCode.D)) h = 1f;
        if (Input.GetKey(KeyCode.S)) v = -1f;
        if (Input.GetKey(KeyCode.W)) v = 1f;
        
        //move relative to camera direction,since change right/left arrow to rotate the carmera instead of the whole map
        if (playerCamera != null)
        {
            Vector3 forward = playerCamera.transform.forward;
            Vector3 right = playerCamera.transform.right;
            forward.y = 0;
            right.y = 0;
            forward.Normalize();
            right.Normalize();
            
            Vector3 moveDirection = (forward * v + right * h).normalized;
            
            Vector3 newVel = moveDirection * moveSpeed;
            newVel.y = rb.linearVelocity.y;
            rb.linearVelocity = newVel;
            //let player alsways face to moving direction
            if (moveDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        //time of my jumpHigh power
        if (jumpHighTime > 0)
        {
            jumpHighTime -= Time.deltaTime;
            if (jumpHighTime <= 0)
            {
                jumpHighPower = 0f;
            }
        }

        //jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            float totalJumpForce = jumpForce + jumpHighPower;
            rb.AddForce(Vector3.up * totalJumpForce, ForceMode.Impulse);
        }

        //interact
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    //ground check
    void OnCollisionEnter(Collision collision)
    {
        if (IsGroundCollision(collision))
        {
            groundContacts++;
            isGrounded = true;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (IsGroundCollision(collision))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (IsGroundCollision(collision))
        {
            groundContacts = Mathf.Max(groundContacts - 1, 0);
            if (groundContacts == 0)
            {
                isGrounded = false;
            }
        }
    }

    private bool IsGroundCollision(Collision collision)
    {
        return collision.gameObject.CompareTag("Ground");
    }

    void OnDisable()
    {
        groundContacts = 0;
        isGrounded = true;
    }

    //make jump higher
    public void AddJumpHighPower(float powerAmount, float duration)
    {
        jumpHighPower = powerAmount;
        jumpHighTime = duration;
    }

    void TryInteract()
    {
        //find objects in range
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactRange);

        float closestDistance = float.MaxValue;
        Pickup closestFood = null;
        Melting closestMeltingObject = null;

        foreach (var hitCollider in hitColliders)
        {
            float distance = Vector3.Distance(transform.position, hitCollider.transform.position);

            //pick up the whole object, if the food is made by several small parts
            Pickup food = hitCollider.GetComponent<Pickup>() ?? hitCollider.GetComponentInParent<Pickup>();
            if (food != null && distance < closestDistance)
            {
                closestDistance = distance;
                closestFood = food;
            }

            //check for melting objects if player has melting power
            if (hasMeltPower)
            {
                Melting meltTarget = hitCollider.GetComponent<Melting>() ?? hitCollider.GetComponentInParent<Melting>();
                if (meltTarget != null && (closestMeltingObject == null || distance < closestDistance))
                {
                    closestMeltingObject = meltTarget;
                    closestDistance = distance;
                }
            }
        }

        //pick up food
        if (closestFood != null)
        {
            closestFood.PickUp();
        }
        //melt target
        else if (closestMeltingObject != null && hasMeltPower)
        {
            closestMeltingObject.Melt();
            //add emoji after use melting power
            if (GameManager.Instance != null && GameManager.Instance.use_power != null)
            {
                GameManager.Instance.createEmoji.ShowEmoji(GameManager.Instance.use_power);
            }
            //make melting power is also can only use once
            hasMeltPower = false;
        }
    }
}
