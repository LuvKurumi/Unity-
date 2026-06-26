using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //singleton pattern implementation
    public static GameManager Instance { get; private set; }

    [Header("Score Settings")]
    public int currentScore = 0;
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;

    [Header("Different Emoji prefabs")]
    public GameObject happy;
    public GameObject sad;
    public GameObject confused;
    public GameObject Wow;
    public GameObject use_power;
    public GameObject star;
    public CreateEmoji createEmoji;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject hudPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject guidePanel;
    public GameObject winPanel;
    public GameObject promptPanel;

    [Header("Move Hint")]
    [SerializeField] private MoveHintUI moveHintUI;

    [Header("HUD Extra")]
    public TextMeshProUGUI timerText;


    private float elapsedTime = 0f;
    private bool isPause = false;
    private bool isGameOver = false;




    //Singleton
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        //initialize score display
        UpdateScoreUI();
        ShowMainMenu();
    }


    public void AddScore(int points)
    {
        currentScore += points;
        createEmoji.ShowEmoji(happy);
        UpdateScoreUI();
    }

    //upload score. since now i set score as 1, so it just count number of food
    //maybe later i will change it to different score
    [Header("Total number of food in the scene")]
    public int totalNumberOfFood = 5;
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Total number of food: " + totalNumberOfFood + "\nCollected: " + currentScore.ToString();
        }
    }

    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    //uplate health display
    public void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        if (healthText != null)
        {
            string healthDisplay = "";
            for (int i = 0; i < currentHealth; i++)
            {
                healthDisplay += "♥  ";
            }
            healthText.text = healthDisplay;
        }

        if (currentHealth <= 0)
        {
            GameOver();
        }
    }


    void Update()
    {
        //timer
        if (!isPause && !isGameOver)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI(elapsedTime);
        }

        // press "ESC" to pause
        if (Input.GetKeyDown(KeyCode.Q) && !isGameOver)
        {
            TogglePause();
        }
    }

    private void UpdateTimerUI(float time)
    {
        if (timerText != null)
        {
            int m = Mathf.FloorToInt(time / 60f);
            int s = Mathf.FloorToInt(time % 60f);
            timerText.text = $"{m:00}:{s:00}";
        }
    }


    public void RestartGame()
    {
        Time.timeScale = 1; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowMainMenu()
    {
        Time.timeScale = 0;
        if (mainMenuPanel != null) { mainMenuPanel.SetActive(true); }
        if (hudPanel != null) { hudPanel.SetActive(false); }
        if (pausePanel != null) { pausePanel.SetActive(false); }
        if (gameOverPanel != null) { gameOverPanel.SetActive(false); }
        if (moveHintUI != null) { moveHintUI.HideHint(); }
        if (guidePanel != null) { guidePanel.SetActive(false); }
        if (winPanel != null) { winPanel.SetActive(false); }
        if (promptPanel != null) { promptPanel.SetActive(false); }

        isPause = true;
        isGameOver = false;
    }


    public void StartGame()
    {
        Time.timeScale = 1;
        ResetScore();
        elapsedTime = 0f;

        if (mainMenuPanel != null) { mainMenuPanel.SetActive(false); }
        if (hudPanel != null) { hudPanel.SetActive(true); }
        if (pausePanel != null) { pausePanel.SetActive(false); }
        if (gameOverPanel != null) { gameOverPanel.SetActive(false); }
        if (moveHintUI != null) { moveHintUI.HideHint(); }
        if (guidePanel != null) { guidePanel.SetActive(true); }
        if (winPanel != null) { winPanel.SetActive(false); }

        isPause = false;
        isGameOver = false;
    }

    public void TogglePause()
    {
        isPause = !isPause;
        Time.timeScale = isPause ? 0 : 1;
        if (hudPanel != null) { hudPanel.SetActive(!isPause); }
        if (pausePanel != null) { pausePanel.SetActive(isPause); }

    }

    public void GameOver()
    {
        Time.timeScale = 0;
        isGameOver = true;
        if (gameOverPanel != null) { gameOverPanel.SetActive(true); }
        if (hudPanel != null) { hudPanel.SetActive(false); }
        if (moveHintUI != null) { moveHintUI.HideHint(); }
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void CloseGuide()
    {
        if (guidePanel != null) { guidePanel.SetActive(false); }

        isPause = false;
    }

    public void ShowGuide()
    {
        if (guidePanel != null) { guidePanel.SetActive(true); }
        TogglePause();
    }
}
