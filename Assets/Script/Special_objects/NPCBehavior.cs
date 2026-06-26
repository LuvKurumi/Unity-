using UnityEngine;
using System.Collections;

public class NPCBehavior : MonoBehaviour
{
    [Header("Target")]
    public GameObject targetObject;
    private bool isActivated = false;

    [Header("Emoji Settings")]
    public Transform emojiPosition;
    public GameObject emojiPrefab;
    public float emojiDuration = 2;

    [Header("Moving Settings")]
    public GameObject MovingObject;
    public Transform targetPosition;
    public float moveDuration = 4;

    private void OnCollisionEnter(Collision collision)
    {
        if (isActivated || targetObject == null)
            return;
    
        if (collision.gameObject == targetObject)
        {
            isActivated = true;
            ShowEmoji();
            Destroy(collision.gameObject);
            if (MovingObject != null && targetPosition != null)
            {
                StartCoroutine(MoveThings());
            }
        }
    }
    
    private void ShowEmoji()
    {
        if (emojiPrefab != null && emojiPosition != null)
        {
            GameObject emoji = Instantiate(emojiPrefab, emojiPosition.position, Quaternion.identity, emojiPosition);
            Destroy(emoji, emojiDuration);
        }
    }
    
    //move floor maybe
    private IEnumerator MoveThings()
    {
        Vector3 startPosition = MovingObject.transform.position;
        float elapsedTime = 0;
        
        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / moveDuration;
            MovingObject.transform.position = Vector3.Lerp(startPosition, targetPosition.position, t);
            
            yield return null;
        }
        MovingObject.transform.position = targetPosition.position;
    }
}
