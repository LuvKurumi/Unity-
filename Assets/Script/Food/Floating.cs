using UnityEngine;

public class Floating : MonoBehaviour
{
    //just make the object can float and rotate
    [Header("Visual Effects")]
    public bool rotateObject = true;
    public bool floatingObject = true;  
    public float floatingHeight = 0.2f;
    public float floatingSpeed = 1f;
    public float rotateSpeed = 50f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (rotateObject)
        {
            transform.Rotate(0, rotateSpeed * Time.deltaTime, 0, Space.World);
        }

        if (floatingObject)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * floatingSpeed) * floatingHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }
}
