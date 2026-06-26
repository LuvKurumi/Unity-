using UnityEngine;

public class MoveHintUI : MonoBehaviour
{
    [SerializeField] private GameObject hintRoot;

    void Awake()
    {
        if (hintRoot == null)
        {
            hintRoot = gameObject;
        }

        if (hintRoot != null)
        {
            hintRoot.SetActive(false);
        }
    }

    public void ShowHint()
    {
        if (hintRoot == null)
        {
            return;
        }

        hintRoot.SetActive(true);
    }

    public void HideHint()
    {
        if (hintRoot != null)
        {
            hintRoot.SetActive(false);
        }
    }
}
