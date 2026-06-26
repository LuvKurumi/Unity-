using UnityEngine;
using System.Collections;

public class FixCameraAngle : MonoBehaviour
{
    [Header("Target Settings")]
    //now is follow to player
    public Transform target;

    [Header("Distance Settings")]
    public float distance = 10f;
    public float minDistance = 5f;
    public float maxDistance = 20f;
    public float zoomSpeed = 5f;
    
    [Header("View Angle Settings")]
    public float verticalRotateSpeed = 0.5f;
    public float minYValue = 0.2f;
    public float maxYValue = 1.5f;
    public float horizontalRotateSpeed = 8f;

    [Header("Camera Angle Settings")]
    //this is initial angle to target
    public Vector3 direction = new Vector3(0, 1, 1);

    [Header("Smooth Settings")]
    public float moveSmooth = 5f;
    public float rotateSmooth = 5f;

    [Header("Intro Pan Settings")]
    public Transform goal;
    public float introPanSpeed = 2f;
    public float waitAtGoal = 2f;
    public float arcHeight = 10f;
    public float orbitDuration = 8f;
    public float orbitAngularSpeed = 60f;
    public float orbitDownSpeed = 1f;

    private Vector3 offset;
    private float verticalAngle = 1f;
    private float horizontalAngle = 180f;
    
    //show whether camera is in animation mode
    private bool isAnimationMode = false;

    //this is initial 
    void Start()
    {
        if (target == null)
        {
            Debug.LogError("No target set for camera!");
            return;
        }

        verticalAngle = direction.normalized.y;
        offset = direction.normalized * distance;

        if (goal != null)
        {
 
            transform.position = goal.position + new Vector3(0, 7, -14);
            transform.LookAt(goal.position);
            StartCoroutine(PanToGoal());
        }
        else
        {
            transform.position = target.position + offset;
            transform.LookAt(target.position);
        }
    }

    //use mouse wheel to move closer, and use up/down arrows to change angle
    void Update()
    {
        if (target == null) return;

        //if camera is in animation mode, do not continue fllowing target
        if (isAnimationMode)
            return;

        //angle changes with up/down arrows
        if (Input.GetKey(KeyCode.UpArrow))
        {
            verticalAngle += verticalRotateSpeed * Time.deltaTime;
            verticalAngle = Mathf.Clamp(verticalAngle, minYValue, maxYValue);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            verticalAngle -= verticalRotateSpeed * Time.deltaTime;
            verticalAngle = Mathf.Clamp(verticalAngle, minYValue, maxYValue);
        }
        
        //horizontal rotation with left/right arrows
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            horizontalAngle += horizontalRotateSpeed * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            horizontalAngle -= horizontalRotateSpeed * Time.deltaTime;
        }

        //zoom with mouse wheel
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        //update camera position(vertical)
        Vector3 newDirection = direction;
        newDirection.y = verticalAngle;
        newDirection = newDirection.normalized;
        
        //horizontal rotation
        Quaternion rotation = Quaternion.Euler(0, horizontalAngle, 0);
        newDirection = rotation * newDirection;
        
        offset = newDirection * distance;
        Vector3 targetPos = target.position + offset;

        //smooth movement and rotation
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSmooth);
        Quaternion targetRot = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotateSmooth);
    }
    
    //set camera to a fixed angle, to show some special objects
    //input is the fixed camera transform, and animation duration
    public void StartAnimationMod(Transform newCameraTransform, float duration)
    {
        StartCoroutine(AnimationMod(newCameraTransform, duration));
    }

    //just keep camera at a fixed angle
    private IEnumerator AnimationMod(Transform newCameraTransform, float duration)
    {
        //save original position and rotation
        Vector3 originalPosition = transform.position;
        Quaternion originalRotation = transform.rotation;
        
        isAnimationMode = true;

        transform.position = newCameraTransform.position;
        transform.rotation = newCameraTransform.rotation;
        yield return new WaitForSeconds(duration);

        float transitionTime = 1.5f;
        float passedTime = 0;

        while (passedTime < transitionTime)
        {
            float t = Mathf.SmoothStep(0, 1, passedTime / transitionTime);
            transform.position = Vector3.Lerp(newCameraTransform.position, originalPosition, t);
            transform.rotation = Quaternion.Slerp(newCameraTransform.rotation, originalRotation, t);
            passedTime += Time.deltaTime;
            yield return null;
        }

        //end, exit animation mode and make camera follow target again like before
        isAnimationMode = false;
    }

    private IEnumerator PanToGoal()
    {
        isAnimationMode = true;

        //try to build a kind of orbiting animation around the goal to show the whole path
        //wait for a while to let player see the goal first
        yield return new WaitForSeconds(waitAtGoal);

        //oribit around the goal while moving down
        float orbitTime = 0f;

        Vector3 initialPosition = transform.position;
        Vector3 directionToGoal = initialPosition - goal.position;
        float initialHeight = directionToGoal.y;
        float initialRadius = new Vector3(directionToGoal.x, 0, directionToGoal.z).magnitude;
        float currentAngle = Mathf.Atan2(directionToGoal.z, directionToGoal.x) * Mathf.Rad2Deg;

        //start oribiting and moving down
        while (orbitTime < orbitDuration)
        {
            orbitTime += Time.deltaTime;
            currentAngle += orbitAngularSpeed * Time.deltaTime;

            float currentHeight = initialHeight - (orbitDownSpeed * orbitTime);

            float radians = currentAngle * Mathf.Deg2Rad;
            float x = goal.position.x + initialRadius * Mathf.Cos(radians);
            float z = goal.position.z + initialRadius * Mathf.Sin(radians);

            transform.position = new Vector3(x, goal.position.y + currentHeight, z);
            //make the target also move down to keep view angle
            Vector3 lookAtPoint = goal.position;
            lookAtPoint.y -= (orbitDownSpeed * orbitTime);
            transform.LookAt(lookAtPoint);

            yield return null;
        }
        yield return StartCoroutine(MoveCameraToPosition(transform.position, target.position));

        isAnimationMode = false;
    }

    private IEnumerator MoveCameraToPosition(Vector3 from, Vector3 to)
    {
        //no more offset since add orbit animation to show the whole path
        Vector3 startPos = from;
        //Vector3 startPos = from + new Vector3(0, 5, -10);
        Vector3 endPos = to + new Vector3(0, 5, -10);
        
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * introPanSpeed;
            
            Vector3 linearPos = Vector3.Lerp(startPos, endPos, t);
            float arcHeightAtT = arcHeight * Mathf.Sin(t * Mathf.PI);
            Vector3 arcPos = linearPos + Vector3.up * arcHeightAtT;
            
            transform.position = arcPos;
            
            Vector3 lookTarget = Vector3.Lerp(from, to, t);
            transform.LookAt(lookTarget);
            
            yield return null;
        }
        
        transform.position = endPos;
        transform.LookAt(to);
    }
}