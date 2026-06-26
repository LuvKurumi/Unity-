using UnityEngine;

public class PlaneRotate : MonoBehaviour
{
    //rotate the whole map by left/right arrow key
    [Header("Rotation Settings")]
    public float rotationAngle = 30f;      
    public float rotationSpeed = 5f;       

    private Quaternion targetRotation;

    void Start()
    {
        targetRotation = transform.rotation;
    }

    void Update()
    {
        //detect key input
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            targetRotation *= Quaternion.Euler(0, -rotationAngle, 0);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            targetRotation *= Quaternion.Euler(0, rotationAngle, 0);
        }

        //smoothly rotate towards target
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }
}
