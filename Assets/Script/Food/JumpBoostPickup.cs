using UnityEngine;

public class JumpBoostPickup : Pickup
{
    [Header("Jump Boost Settings")]
    [SerializeField] private float extraJumpForce = 3f;
    [SerializeField] private float boostDuration = 5f;

    public override void PickUp()
    {
        ApplyJumpBoost();
        base.PickUp();
    }

    private void ApplyJumpBoost()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null)
        {
            Debug.LogWarning("JumpBoostPickup: PlayerController not found in the scene.");
            return;
        }

        player.AddJumpHighPower(extraJumpForce, boostDuration);
    }
}
