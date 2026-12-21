using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
    [SerializeField] private Button mainManuButton;
    [SerializeField] private Button exitButton;

    private void Awake() 
    {
        mainManuButton.onClick.AddListener(MainMenu);
        exitButton.onClick.AddListener(Exit);
    }

    private void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void Exit()
    {
        Application.Quit();
    }
}
