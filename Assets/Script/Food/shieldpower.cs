using UnityEngine;

//food: shield power
public class ShieldPower : Pickup
{
    [Header("Shield Settings")]
    public float shieldDuration = 5f;
    public Color shieldColor = Color.blue;
    
    public override void PickUp()
    {
        //active shield to player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            HealthSystem healthSystem = player.GetComponent<HealthSystem>();
            if (healthSystem != null)
            {
                healthSystem.hasShield = true;
            }
        }
        base.PickUp();
    }
}
