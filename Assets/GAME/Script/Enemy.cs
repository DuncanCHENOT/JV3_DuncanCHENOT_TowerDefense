using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private EnemyData data;
    private int health;
    
    private GameManager gameManager;
    private WaveManager waveManager;
    private Waypoints waypoints;
    
    private int waypointIndex = 0;
    private bool bIsDead = false;
    private float walkedDistance = 0f;
    
    public void Init(GameManager newGameManager, WaveManager newWaveManager, Waypoints newWaypoints, EnemyData newData)
    {
        gameManager = newGameManager;
        waveManager = newWaveManager;
        waypoints = newWaypoints;
        
        data = newData;
        health = data.GetMaxHealth();
    }

    // Un getter pour que la tourelle récupère la ditance parcourue par l'ennemi
    public float GetWalkedDistance()
    {
        return walkedDistance;
    }

    private void Update()
    {
        Transform target = waypoints.GetPoint(waypointIndex);
        
        transform.position = Vector3.MoveTowards(transform.position, target.position, data.GetSpeed() * Time.deltaTime);
        transform.LookAt(target.position);
        // on ajoute la distance parcourue en temps réel pour que la tourelle puisse choisir l'ennemi le plus avancé
        walkedDistance += data.GetSpeed() * Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            waypointIndex++;
            if (waypointIndex >= waypoints.GetCount())
            {
                ReachEnd();
            }
        }
    }

    public void TakeDamage(int amount)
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
        gameManager.AddMoney(data.GetReward());
        waveManager.EnemyRemoved();
        Destroy(gameObject);
    }

    private void ReachEnd()
    {
        bIsDead = true;
        gameManager.LoseLife(data.GetDamage());
        waveManager.EnemyRemoved();
        Destroy(gameObject);
    }
}
