using System.Collections;
using UnityEngine;

[System.Serializable]
public class Wave
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int count = 5;
    [SerializeField] private float spawnInterval = 1f;

    public GameObject GetEnemyPrefab()
    {
        return enemyPrefab;
    }

    public int GetCount()
    {
        return count;
    }
    
    public float GetSpawnInterval()
    {
        return spawnInterval;
    }
}

public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Waypoints waypoints;
    
    [SerializeField] private Wave[] waves;
    [SerializeField] private float timeBetweenWaves = 10f;
    [SerializeField] private float countdown = 5f;
    
    private int currentWave = 0;
    private int enemiesAlive = 0;
    private bool bIsSpawning = false;
    
    public int GetWaveNumber()
    {
        return currentWave;
    }
    
    public int GetWaveCount()
    {
        return waves.Length;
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
        if (currentWave >= waves.Length)
        {
            gameManager.EndGame(true);
            return;
        }
        
        countdown -= Time.deltaTime;
        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            countdown = timeBetweenWaves;
        }
    }

    public void StartWaveNow()
    {
        countdown = 0f;
    }
    
    public bool IsWaiting()
    {
        return !bIsSpawning && enemiesAlive == 0 && currentWave < waves.Length;
    }

    private IEnumerator SpawnWave()
    {
        bIsSpawning = true;
        Wave wave = waves[currentWave];
        currentWave++;

        for (int i = 0; i < wave.GetCount(); i++)
        {
            SpawnEnemy(wave.GetEnemyPrefab());
            yield return new WaitForSeconds(wave.GetSpawnInterval());
        }
        
        bIsSpawning = false;
    }

    private void SpawnEnemy(GameObject prefab)
    {
        Transform start = waypoints.GetPoint(0);
        GameObject enemyObj =  Instantiate(prefab, start.position, start.rotation);

        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(gameManager, this,  waypoints);
        
        enemiesAlive++;
    }
}
