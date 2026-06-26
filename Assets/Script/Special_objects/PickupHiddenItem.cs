using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class PickupHiddenItem : MonoBehaviour
{
    [Header("Position Settings")]
    //set start and final position since i want the item can slowly move to final position to make kinds of animation effects
    public Transform startPosition;
    public Transform finalPosition;

    [Header("Animation Settings")]
    public Transform cameraPosition;
    public float AnimationDuration = 5f;
    public GameObject mainCamera;
    
    private bool isActivated = false;
    
    //just start when collision
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isActivated)
        {
            isActivated = true;
            StartCoroutine(ShowItemAnimation());
        }
    }
    
    //show hidden item animation
    private IEnumerator ShowItemAnimation()
    {
        //I think delay a bit could be better
        yield return new WaitForSeconds(0.6f);
        //move the camera to the new position to show the animation
        if (mainCamera != null && cameraPosition != null)
        {
            FixCameraAngle cameraController = mainCamera.GetComponent<FixCameraAngle>();
            cameraController.StartAnimationMod(cameraPosition, AnimationDuration);
        }
        
        //move the item to start position
        if (startPosition != null)
        {
            transform.position = startPosition.position;
            transform.rotation = startPosition.rotation;
        }
        
        //slowly move the item to final position
        if (finalPosition != null)
        {
            float moveDuration = AnimationDuration - 1f;
            float moveStartTime = Time.time;
            float moveEndTime = moveStartTime + moveDuration;
            
            Vector3 startPos = transform.position;
            Vector3 targetPos = finalPosition.position;
            Quaternion startRot = transform.rotation;
            Quaternion targetRot = finalPosition.rotation;
            
            while (Time.time < moveEndTime)
            {
                float elapsedTime = Time.time - moveStartTime;
                float t = Mathf.SmoothStep(0, 1, elapsedTime / moveDuration);
                
                transform.position = Vector3.Lerp(startPos, targetPos, t);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
                yield return null;
            }
            transform.position = targetPos;
            transform.rotation = targetRot;
        }
    }
}
