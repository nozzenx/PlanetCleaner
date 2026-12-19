using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;

    [SerializeField] private Button exitButton;

    [SerializeField] private string gameScene = "Game";

    private void Awake()
    {
        playButton.onClick.AddListener(Play);
        exitButton.onClick.AddListener(Exit);
    }

    private void Play()
    {
        SceneManager.LoadScene(gameScene);
    }

    private void Exit()
    {
        Application.Quit();
    }
}
