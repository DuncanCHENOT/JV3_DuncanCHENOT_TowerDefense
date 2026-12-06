using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private string menuSceneName = "MainMenu";
    [Header("Panneaux")]
    [SerializeField] private GameObject pausePanel;
    private bool isPaused = false;
    private float previousTimeScale = 1f;
    private void Start()
    {
        pausePanel.SetActive(false);
    }
    private void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
    
    public void Pause()
    {
        if (gameManager.IsGameOver()) return;
        isPaused = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }
    
    public void Resume()
    {
        isPaused = false;
        Time.timeScale = previousTimeScale;
        pausePanel.SetActive(false);
    }
    
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
