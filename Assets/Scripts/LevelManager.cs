using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public int currentLevel = 1;
    public EnemySpawner spawner;
    public GameObject bossPrefab;
    public GameObject fusionBossPrefab;

    public int waveNumber = 0;
    public float levelTimer = 180f;
    float timer;

    void Awake() { Instance = this; }

    void Start()
    {
        StartLevel(currentLevel);
    }

    public void StartLevel(int level)
    {
        currentLevel = level;
        timer = levelTimer;
        bool boss = IsBossLevel(level);
        if (boss)
        {
            // spawn boss
            GameObject bossToSpawn = level >= 50 ? fusionBossPrefab : bossPrefab;
            spawner.SpawnBoss(bossToSpawn);
        }
        else
        {
            spawner.SpawnWave(level);
        }
        if (UIManager.Instance) UIManager.Instance.UpdateLevelUI(level, timer);
    }

    public bool IsBossLevel(int level)
    {
        if (level == 5 || level == 10 || level == 20) return true;
        if (level > 20 && level % 10 == 0) return true;
        return false;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (UIManager.Instance) UIManager.Instance.UpdateTimer(timer);
        if (timer <= 0) OnLevelFailed();
    }

    public void OnEnemyKilled(Enemy e)
    {
        CurrencyManager.Instance.AddCoins(10); // per enemy
    }

    public void OnBossDefeated(Boss b)
    {
        CurrencyManager.Instance.AddCoins(2500);
        CurrencyManager.Instance.AddSoulShards(30);
        // give fusion crystal / elemental power
        PlayerPowerManager.Instance.GiveElementalReward(b.element);
        // next level
        StartLevel(currentLevel + 1);
    }

    public void OnPlayerDeath()
    {
        // show fail screen, allow continue, respawn, or restart level
        if (UIManager.Instance) UIManager.Instance.ShowFail();
    }

    public void OnLevelFailed()
    {
        if (UIManager.Instance) UIManager.Instance.ShowFail();
    }
}
