using UnityEngine;
using UnityEngine.AI;
using System;

public enum Element { None, Electric, Water, Stone, Ground, Fire, Thunder, Fusion }

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public CharacterStats stats;
    public Element currentElement = Element.None;
    public Transform swordPoint;
    public float rotationSpeed = 10f;

    CharacterController cc;
    Vector3 moveDir;
    public Animator animator;
    public float gravity = -9.81f;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleMovement();
        // simple input for demo; hook to UI buttons
        if (Input.GetKeyDown(KeyCode.Space)) Attack();
    }

    void HandleMovement()
    {
        Vector2 input = VirtualInput.Instance.GetMovement(); // from joystick script
        Vector3 dir = new Vector3(input.x, 0, input.y);
        if (dir.magnitude > 0.1f)
        {
            transform.forward = Vector3.Slerp(transform.forward, dir.normalized, rotationSpeed * Time.deltaTime);
            if (animator) animator.SetBool("isRunning", true);
        }
        else if (animator) animator.SetBool("isRunning", false);

        moveDir = dir * stats.moveSpeed;
        moveDir.y += gravity * Time.deltaTime;
        cc.Move(moveDir * Time.deltaTime);
    }

    public void Attack()
    {
        if (animator) animator.SetTrigger("Attack");
        // Detect hit via overlap sphere from swordPoint
        Collider[] hits = Physics.OverlapSphere(swordPoint.position, stats.attackRange, LayerMask.GetMask("Enemy"));
        foreach (var hit in hits)
        {
            Enemy e = hit.GetComponentInParent<Enemy>();
            if (e != null) e.TakeDamage(CalculateDamage(e));
        }
    }

    int CalculateDamage(Enemy e)
    {
        // Base damage modified by element interactions
        int dmg = stats.attackPower;
        dmg += ElementalDamageBonus(currentElement, e.elementWeakness);
        return dmg;
    }

    int ElementalDamageBonus(Element my, Element enemyWeak)
    {
        if (my == Element.Fusion) return Mathf.RoundToInt(stats.attackPower * 1.5f);
        return my == enemyWeak ? Mathf.RoundToInt(stats.attackPower * 0.5f) : 0;
    }

    public void TakeDamage(int amount)
    {
        stats.hp -= amount;
        if (animator) animator.SetTrigger("Hurt");
        if (stats.hp <= 0) Die();
    }

    void Die()
    {
        if (animator) animator.SetBool("isDead", true);
        // end level / respawn logic
        LevelManager.Instance.OnPlayerDeath();
    }
}
