using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Pickup : MonoBehaviour
{
    [Header("Food Properties")]
    public int scoreValue = 1;
    public virtual void PickUp()
    {
        //current score is 1, since i want just count number..?
        GameManager.Instance.AddScore(scoreValue);
        Destroy(gameObject); 
    }
}
