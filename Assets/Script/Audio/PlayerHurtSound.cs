using UnityEngine;

public class PlayerHurtSound : MonoBehaviour
{
    public AudioClip hurtSound;    
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Trap"))
        {
            if (hurtSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(hurtSound);
            }

            Debug.Log("Player got hurt by trap!");
        }
    }
}