using UnityEngine;

public class Boss : MonoBehaviour
{
    public int maxHp = 5000;
    public int hp = 5000;
    public Element element = Element.Electric;
    public string bossName = "Demon Warlord";

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0) Die();
    }

    void Die()
    {
        LevelManager.Instance.OnBossDefeated(this);
        Destroy(gameObject);
    }

    // Add phase logic, element changes, big AOEs etc here
}
