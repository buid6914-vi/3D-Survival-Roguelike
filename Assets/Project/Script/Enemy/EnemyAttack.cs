using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public CharacterStatsData characterStatsData;

    private float attackCooldown = 1f;
    private float damage;

    private bool isAttacking;
    private PlayerStatsManager player;

    void Start()
    {
        damage = characterStatsData.BaseDamage;
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.gameObject.GetComponent<PlayerStatsManager>();

            if (!isAttacking)
            {
                isAttacking = true;
                StartCoroutine(Attack());
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isAttacking = false;
            player = null;
        }
    }

    IEnumerator Attack()
    {
        while (isAttacking)
        {
            if (player != null)
            {
                player.TakeDamage(damage);
            }

            yield return new WaitForSeconds(attackCooldown);
        }
    }
}