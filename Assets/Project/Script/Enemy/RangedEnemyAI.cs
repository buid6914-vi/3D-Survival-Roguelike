// --- RangedEnemyAI.cs ---
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RangedEnemyAI : MonoBehaviour
{
    public CharacterStatsData characterStatsData;
    public float MoveSpeed => characterStatsData.BaseMoveSpeed;

    [SerializeField] private Transform firePoint;
    [SerializeField] private float stopDistance = 6f;
    [SerializeField] private float fireRate = 2f;

    private Rigidbody rb;
    private EnemyFeedback feedback;
    private Transform playerTransform;
    private float damage;
    private float fireTimer;
    private float stopDistanceSqr;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        feedback = GetComponent<EnemyFeedback>();
        stopDistanceSqr = stopDistance * stopDistance;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            playerTransform = GameManager.Instance.PlayerTransform;
    }

    private void OnEnable()
    {
        fireTimer = 0f;
        if (characterStatsData != null)
            damage = characterStatsData.BaseDamage;
    }

    private void FixedUpdate()
    {
        if (playerTransform == null) return;
        if (feedback != null && feedback.IsKnockedBack) return;

        Vector3 toPlayer = playerTransform.position - rb.position;
        toPlayer.y = 0f;
        float distSqr = toPlayer.sqrMagnitude;
        Vector3 dir = toPlayer.normalized;

        if (distSqr <= stopDistanceSqr)
        {
            fireTimer += Time.fixedDeltaTime;
            if (fireTimer >= fireRate)
            {
                Fire();
                fireTimer = 0f;
            }
        }
        else
        {
            fireTimer = 0f;
            rb.MovePosition(rb.position + dir * (MoveSpeed * Time.fixedDeltaTime));
        }

        if (dir.sqrMagnitude > 0.001f)
        {
            rb.MoveRotation(Quaternion.LookRotation(dir));
        }
    }

    private void Fire()
    {
        if (GameManager.Instance == null || GameManager.Instance.enemyBulletPool == null) return;

        GameObject bulletObj = GameManager.Instance.enemyBulletPool.Get();
        if (bulletObj == null) return;

        bulletObj.transform.position = firePoint.position;
        Vector3 shootDir = (playerTransform.position - firePoint.position);
        shootDir.y = 0f;
        shootDir.Normalize();

        bulletObj.transform.forward = shootDir;
        if (bulletObj.TryGetComponent(out EnemyBullet bullet))
        {
            bullet.SetDamage(damage);
            bullet.Launch(shootDir);
        }
    }
}