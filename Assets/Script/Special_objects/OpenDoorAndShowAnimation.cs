using UnityEngine;
using System.Collections;

public class OpenDoorAndShowAnimation : MonoBehaviour
{
    [Header("Object Settings")]
    //move the teleport object to cuurent position, so the player can immdeiately teleport back to mainroom after 
    //trigger this button, which means one door is opened
    public GameObject TeleportObject;
    public GameObject door;

    [Header("Camera Settings")]
    public Transform cameraNewPosition;
    //find a good position which face the door that will be opened
    public float AnimationDuration = 3f;
    public GameObject myCamera;

    private bool isActivated = false;
    //only activate once per button

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isActivated)
        {
            isActivated = true;
            StartCoroutine(PlayAnimation());
        }
    }

    //do animation
    private IEnumerator PlayAnimation()
    {
        //I think delay a bit could be better
        yield return new WaitForSeconds(0.6f);
        //move the camera to the new position
        if (myCamera != null && cameraNewPosition != null)
        {
            FixCameraAngle cameraController = myCamera.GetComponent<FixCameraAngle>();
            if (cameraController != null)
            {
                cameraController.StartAnimationMod(cameraNewPosition, AnimationDuration);
            }
        }

        //teleport the object
        if (TeleportObject != null)
        {
            TeleportObject.transform.position = this.transform.position;
        }

        //opening the door after the camera is ready
        yield return new WaitForSeconds(0.5f);

        //start open the door
        if (door != null)
        {
            float doorAnimationDuration = AnimationDuration - 1f;
            Quaternion startRotation = door.transform.rotation;
            Quaternion endRotation = startRotation * Quaternion.Euler(0, -110f, 0);
            float doorStartTime = Time.time;
            float endTime = doorStartTime + doorAnimationDuration;
            
            while (Time.time < endTime)
            {
                float elapsedTime = Time.time - doorStartTime;
                float t = Mathf.SmoothStep(0, 1, elapsedTime / doorAnimationDuration);
                door.transform.rotation = Quaternion.Slerp(startRotation, endRotation, t);
                yield return null;
            }
            door.transform.rotation = endRotation;
        }
        
        //destroy itself since it is no longer needed
        float remainingTime = AnimationDuration - 0.5f;
        if (remainingTime > 0)
            yield return new WaitForSeconds(remainingTime);
            
        Destroy(gameObject);
    }
}
