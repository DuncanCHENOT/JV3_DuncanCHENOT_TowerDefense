using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Level_01_Plains";
    private void Start()
    {
        Time.timeScale = 1f;
    }
    
    public void Play()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
