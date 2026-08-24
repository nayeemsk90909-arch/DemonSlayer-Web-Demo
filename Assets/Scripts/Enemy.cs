using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public int maxHp = 200;
    public int hp = 200;
    public int damage = 20;
    public Element elementWeakness = Element.None;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.5f;

    NavMeshAgent agent;
    Transform player;
    float lastAttack = -10f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        var pObj = GameObject.FindGameObjectWithTag("Player");
        if (pObj) player = pObj.transform;
    }

    void Update()
    {
        if (player == null) return;
        agent.SetDestination(player.position);
        if (Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            if (Time.time - lastAttack > attackCooldown)
            {
                lastAttack = Time.time;
                AttackPlayer();
            }
        }
    }

    void AttackPlayer()
    {
        var pc = player.GetComponent<PlayerController>();
        if (pc != null) pc.TakeDamage(damage);
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0) Die();
    }

    void Die()
    {
        LevelManager.Instance.OnEnemyKilled(this);
        Destroy(gameObject);
    }
}
