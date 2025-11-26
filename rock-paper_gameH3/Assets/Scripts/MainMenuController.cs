using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public Button playButton;

    void Start()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(PlayGame);
        }
        else
        {
            Debug.LogWarning("Play button not assigned in MainMenuController!");
        }
    }

    void PlayGame()
    {
        Debug.Log("Play button clicked! Loading GameScene...");
        SceneManager.LoadScene("GameScene");
    }
}
