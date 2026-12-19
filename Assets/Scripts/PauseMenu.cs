using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    [SerializeField] private Button resumeButton;

    [SerializeField] private Button exitButton;

    [SerializeField] private string menuScene = "MainMenu";

    private bool _isPaused;

    private void Awake()
    {
        resumeButton.onClick.AddListener(Resume);
        exitButton.onClick.AddListener(Exit);

        Resume();
    }

    private void Update()
    {
        CheckInput();
    }

    private void CheckInput()
    {
        if (Keyboard.current == null) return;

        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (_isPaused) Resume();
        else Pause();
    }

    private void Pause()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        _isPaused = true;
    }

    private void Resume()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        _isPaused = false;
    }

    private void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}
