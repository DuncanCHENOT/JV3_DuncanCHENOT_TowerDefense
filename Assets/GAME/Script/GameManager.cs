using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    [SerializeField] private LevelData level;
    
    private int money;
    private int lives;
    
    private bool bIsGameOver = false;

    private void Awake()
    {
        Time.timeScale = 1f;

        money = level.GetStartMoney();
        lives = level.GetStartLives();
    }

    public LevelData GetLevel()
    {
        return level;
    }
    
    public int GetMoney()
    {
       return money; 
    }

    public int GetLives()
    {
        return lives;
    }
    
    public bool IsGameOver()
    {
        return bIsGameOver;
    }

    public bool Spend(int cost)
    {
        if (money < cost)
        {
            return false;
        }
        
        money -= cost;
        return true;
    }

    public void AddMoney(int amount)
    {
        money += amount;
    }

    public void LoseLife(int amount)
    {
        if (bIsGameOver) return;
        
        lives -= amount;
        if (lives <= 0)
        {
            lives = 0;
            EndGame(false);
        }
    }

    public void EndGame(bool win)
    {
        if (bIsGameOver) return;
        
        bIsGameOver = true;
        Time.timeScale = 0f;
        
        uiManager.ShowEndScreen(win);
    }

    public void ToggleSpeed()
    {
        if (bIsGameOver) return;
        if (Time.timeScale == 1f)
        {
            Time.timeScale = 2f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
