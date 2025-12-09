using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameUI : MonoBehaviour
{
    public GameObject endGamePanel;

    public void Show()
    {
        if (endGamePanel != null) endGamePanel.SetActive(true);
        Time.timeScale = 0f; // Dừng game khi hiện panel
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
