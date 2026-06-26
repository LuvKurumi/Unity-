using UnityEngine;

public class PauseUI : MonoBehaviour
{
    public void OnClickResume()
    {
        GameManager.Instance.TogglePause();
    }

    public void OnClickQuit()
    {
        GameManager.Instance.Quit();
    }
}