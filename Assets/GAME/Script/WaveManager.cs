using System;
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Waypoints waypoints;
    
    private LevelData level;
    private float countdown;
    
    private int currentWave = 0;
    private int enemiesAlive = 0;
    private bool bIsSpawning = false;

    private void Start()
    {
        level = gameManager.GetLevel();
        countdown = level.GetFirstCountdown();
    }

    public int GetWaveNumber()
    {
        return currentWave;
    }
    
    public int GetWaveCount()
    {
        return level.GetWaveCount();
    }
    
    public int GetEnemiesAlive()
    {
        return enemiesAlive;
    }
    
    public float GetCountdown()
    {
        return countdown;
    }

    public void EnemyRemoved()
    {
        enemiesAlive--;
    }

    private void Update()
    {
        if (gameManager.IsGameOver()) return;
        if (bIsSpawning || enemiesAlive > 0) return;
        if (currentWave >= level.GetWaveCount())
        {
            gameManager.EndGame(true);
            return;
        }
        
        countdown -= Time.deltaTime;
        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            countdown = level.GetTimeBetweenWaves();
        }
    }

    public void StartWaveNow()
    {
        countdown = 0f;
    }
    
    public bool IsWaiting()
    {
        return !bIsSpawning && enemiesAlive == 0 && currentWave < level.GetWaveCount();
    }

    private IEnumerator SpawnWave()
    {
        bIsSpawning = true;
        WaveData wave = level.GetWave(currentWave);
        currentWave++;

        foreach (WaveGroup group in wave.GetGroups())
        {
            for (int i = 0; i < group.GetCount(); i++)
            {
                SpawnEnemy(group.GetEnemy());
                yield return  new WaitForSeconds(group.GetSpawnInterval());
            }
        }
        
        bIsSpawning = false;
    }

    private void SpawnEnemy(EnemyData data)
    {
        Transform start = waypoints.GetPoint(0);
        GameObject enemyObj =  Instantiate(data.GetPrefab(), start.position, start.rotation);

        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(gameManager, this,  waypoints, data);
        
        enemiesAlive++;
    }
}
