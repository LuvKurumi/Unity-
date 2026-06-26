using UnityEngine;
public class MainMenuUI : MonoBehaviour
{
    public void OnClickStart()
    {
        GameManager.Instance.StartGame();

    }

    public void OnClickQuit()
    {
        GameManager.Instance.Quit();
    }
}