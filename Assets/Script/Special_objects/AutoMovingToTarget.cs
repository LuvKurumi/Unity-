using UnityEngine;
using System.Collections;

public class AutoMovingToTarget : MonoBehaviour
{
    [Header("Movement Settings")]
    public Transform targetPosition;
    public Transform startPosition;
    public float forwardSpeed = 2.0f;
    public float backSpeed = 1.5f;
    public float restTime = 2.0f;
    public float stopTime = 1.0f;

    //store original position and start moving if target exists
    void Start()
    {   
        if (targetPosition != null)
        {
            StartCoroutine(MoveRoutine());
        }
        else
        {
            Debug.LogWarning("Target position not set for " + gameObject.name);
        }
    }

    //handles the complete movement cycle
    private IEnumerator MoveRoutine()
    {
        while (true)
        {
            //switch between statts
            yield return StartCoroutine(MoveToPosition(targetPosition.position, forwardSpeed));
            yield return new WaitForSeconds(stopTime);
            yield return StartCoroutine(MoveToPosition(startPosition.position, backSpeed));
            yield return new WaitForSeconds(restTime);
        }
    }

    //moves the object to target position at specified speed
    private IEnumerator MoveToPosition(Vector3 targetPos, float speed)
    {
        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, 
                targetPos, 
                speed * Time.deltaTime
            );
            
            yield return null;
        }
        
        transform.position = targetPos;
    }
}
