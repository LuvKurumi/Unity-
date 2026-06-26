using UnityEngine;

public class CreateEmoji : MonoBehaviour
{
    //i make an empty gameobject at the top of my player as emojicreateor
    public Transform emojiPosition;
    public float emojiDuration = 2f;

    public void ShowEmoji(GameObject emojiPrefab)
    {
        GameObject emoji = Instantiate(emojiPrefab, emojiPosition.position, Quaternion.identity, emojiPosition);
        Destroy(emoji, emojiDuration);
    }
}