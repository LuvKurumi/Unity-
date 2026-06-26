using UnityEngine;

public class FaceToCamera : MonoBehaviour
{
    void LateUpdate()
    {
        Camera cam = Camera.main;
        transform.LookAt(transform.position + cam.transform.forward);
    }
}
