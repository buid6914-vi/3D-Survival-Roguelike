// --- EnemyAttack.cs ---
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public CharacterStatsData characterStatsData;

    private float damage;
    private float attackCooldown;
    private float attackTimer;
    private PlayerStatsManager targetPlayer;

    private void OnEnable()
    {
        targetPlayer = null;
        attackTimer = 0f;
        if (characterStatsData != null)
        {
            damage = characterStatsData.BaseDamage;
            attackCooldown = characterStatsData.AttackCooldown;
        }
    }

    private void Update()
    {
        if (targetPlayer == null) return;

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            targetPlayer.TakeDamage(damage);
            attackTimer = attackCooldown;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            targetPlayer = collision.gameObject.GetComponent<PlayerStatsManager>();
            attackTimer = 0f; // Gây sát thương ngay lập tức khi chạm
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            targetPlayer = null;
        }
    }
}