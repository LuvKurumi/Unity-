using UnityEngine;
using TMPro;

public class gameOverPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI finalScoreText;


    void Enable()
    {
        if (finalScoreText != null && GameManager.Instance != null)
        { 
            finalScoreText.text = "Final Score: " + GameManager.Instance.currentScore;
        }
    }

    public void OnClickRestart()
    {
        GameManager.Instance.StartGame();
    }

    public void OnClickMenu()
    {
        GameManager.Instance.ShowMainMenu();
    }
}