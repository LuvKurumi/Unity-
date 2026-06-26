using UnityEngine;

//food: melting power
public class MeltingPower : Pickup
{
    public GameObject mainCharacter;
    public override void PickUp()
    {
        mainCharacter = GameObject.FindGameObjectWithTag("Player");
        mainCharacter.GetComponent<PlayerController>().hasMeltPower = true;
        base.PickUp();
    }
}