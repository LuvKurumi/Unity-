using UnityEngine;

public class ShowWhenCloseToPlayer : MonoBehaviour
{
    public Renderer targetRenderer;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetRenderer.enabled = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            targetRenderer.enabled = false;
        }
    }
}
