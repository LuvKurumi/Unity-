using UnityEngine;
using TMPro;
using System.Collections;

public class ShowMessage : MonoBehaviour
{
    public GameObject messagePanel;
    public TextMeshProUGUI messageText;
    public string displayText1;
    public float duration = 4f;

    public string displayText2;
    public float duration2 = 4f;

    private bool hasTriggered = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (!hasTriggered && other.CompareTag("Player"))
        {
            hasTriggered = true;
            messageText.text = displayText1;
            messagePanel.SetActive(true);
            StartCoroutine(HidePanelAfterDelay());
        }
    }
    
    private IEnumerator HidePanelAfterDelay()
    {
        yield return new WaitForSeconds(duration);
        if(duration2 > 0)
        {
            messageText.text = displayText2;
            yield return new WaitForSeconds(duration2);
        }
        messagePanel.SetActive(false);
    }
}
