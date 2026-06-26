using UnityEngine;
using TMPro;

public class HUDUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI timerText;

    void Update()
    {
        if (GameManager.Instance != null)
        {
            if (scoreText != null) { }
            if (healthText != null) { }
            if (timerText != null) { }
        }
    }
}