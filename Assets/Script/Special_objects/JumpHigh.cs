using UnityEngine;

public class JumpHigh : MonoBehaviour
{
    //jump height increase
    public float jumpHighPowerAmount = 3f;
    
    //power duration
    public float jumpHighDuration = 1.5f;
    
    void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            //player need to step from above
            if (Vector3.Dot(contact.normal, Vector3.down) > 0.7f && collision.gameObject.CompareTag("Player"))
            {
                PlayerController player = collision.gameObject.GetComponent<PlayerController>();
                if (player != null)
                {
                    player.AddJumpHighPower(jumpHighPowerAmount, jumpHighDuration);
                    
                    //show a emoji
                    if (GameManager.Instance != null && GameManager.Instance.Wow != null)
                    {
                        GameManager.Instance.createEmoji.ShowEmoji(GameManager.Instance.Wow);
                    }
                }
                break;
            }
        }
    }
}
