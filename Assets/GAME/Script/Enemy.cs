using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private int health = 10;
    [SerializeField] private int reward = 10;
    [SerializeField] private int damage = 1;
    
    private GameManager gameManager;
    private WaveManager waveManager;
    private Waypoints waypoints;
    
    private int waypointIndex = 0;
    private bool bIsDead = false;
    
    public void Init(GameManager newGameManager, WaveManager newWaveManager, Waypoints newWaypoints)
    {
        gameManager = newGameManager;
        waveManager = newWaveManager;
        waypoints = newWaypoints;
    }

    private void Update()
    {
        Transform target = waypoints.GetPoint(waypointIndex);
        
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        transform.LookAt(target.position);

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            waypointIndex++;
            if (waypointIndex >= waypoints.GetCount())
            {
                ReachEnd();
            }
        }
    }

    private void TakeDamage(int amount)
    {
        if (bIsDead) return;
        health -= amount;
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        bIsDead = true;
        gameManager.AddMoney(reward);
        waveManager.EnemyRemoved();
        Destroy(gameObject);
    }

    private void ReachEnd()
    {
        bIsDead = true;
        gameManager.LoseLife(damage);
        waveManager.EnemyRemoved();
        Destroy(gameObject);
    }
}
