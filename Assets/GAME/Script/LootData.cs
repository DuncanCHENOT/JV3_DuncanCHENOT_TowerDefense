using UnityEngine;

[CreateAssetMenu(fileName = "Loot", menuName = "Tower Defense/Loot Data")]
public class LootData : ScriptableObject
{
    [Header("Heal")]
    [SerializeField] private string itemName = "Heal";
    [SerializeField] private int weight = 5;
    [SerializeField] private int healAmount = 3;
    [SerializeField] private GameObject prefab;

    public int GetHealAmount()
    {
        return healAmount;
    }

    public int GetWeight()
    {
        return weight;
    }

    public GameObject GetPrefab()
    {
        return prefab;
    }
}
