using UnityEngine;
using TMPro;

public class showsPowers : MonoBehaviour
{
    [Header("References")]
    public GameObject player;
    public TextMeshProUGUI powersText;
    private PlayerController playerController;
    private HealthSystem healthSystem;
    
    void Start()
    {
        if (player != null)
        {
            playerController = player.GetComponent<PlayerController>();
            healthSystem = player.GetComponent<HealthSystem>();
        }
    }
    //maybe add more powers in the future, like flash
    void Update()
    {
        string powerStatus = "Current powers: ";
        
        bool hasPowers = false;
        
        if (playerController.hasMeltPower)
        {
            powerStatus += "Melting ";
            hasPowers = true;
        }
        
        if (healthSystem.hasShield)
        {
            powerStatus += "Shield ";
            hasPowers = true;
        }
        
        if (playerController.HasJumpBoost)
        {
            powerStatus += "Jump Boost ";
            hasPowers = true;
        }
        
        if (!hasPowers)
        {
            powerStatus += "None";
        }
        powersText.text = powerStatus;
    }
}
