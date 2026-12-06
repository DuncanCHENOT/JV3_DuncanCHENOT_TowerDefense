using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Tower Defense/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Apparence")]
    [SerializeField] private string enemyName = "Ennemi";
    [SerializeField] private GameObject prefab;
    [Header("Stats")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int reward = 10;
    [SerializeField] private int damage = 1;

    public string GetEnemyName()
    {
        return enemyName;
    }
    public GameObject GetPrefab()
    {
        return prefab;
    }
    public float GetSpeed()
    {
        return speed;
    }
    public int GetMaxHealth()
    {
        return maxHealth;
    }
    public int GetReward()
    {
        return reward;
    }
    public int GetDamage()
    {
        return damage;
    }
}
