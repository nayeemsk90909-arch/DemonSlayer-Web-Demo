using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;
    public int coins;
    public int soulShards;
    public int fusionCrystals;

    void Awake() { Instance = this; }

    public void AddCoins(int amount) { coins += amount; /* update UI */ }
    public bool SpendCoins(int amount) { if (coins >= amount) { coins -= amount; return true; } return false; }
    public void AddSoulShards(int amount) { soulShards += amount; }
    public void AddFusionCrystals(int amount) { fusionCrystals += amount; }
}
