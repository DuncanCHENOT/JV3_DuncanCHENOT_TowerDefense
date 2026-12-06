using UnityEngine;

public class Heal : MonoBehaviour
{
    private GameManager gameManager;
    private LootData lootData;

    public void Init(GameManager newGameManager, LootData newLootData)
    {
        gameManager = newGameManager;
        lootData = newLootData;
    }

    public void ApplyLoot()
    {
        gameManager.LoseLife(-lootData.GetHealAmount());
    }
}
