using UnityEngine;

public class LootManager : MonoBehaviour
{
    [SerializeField] private LootData[] lootData;

    private GameObject item;
    private int totalWeight = 0;
    
    private int RollRandom()
    {
        foreach (var loot in lootData)
        {
            totalWeight += loot.GetWeight();
        }
        
        return Random.Range(0, totalWeight);
    }
    
    public LootData GetRandomLoot()
    {
        return lootData[RollRandom()];
    }
    
    public void SpawnLoot(Vector3 position)
    {
        item = Instantiate(GetRandomLoot().GetPrefab(), position, Quaternion.identity);
        //item.GetComponent<>();
    }
}
