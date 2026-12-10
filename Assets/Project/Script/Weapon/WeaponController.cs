// --- WeaponController.cs ---
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private ObjectPool bulletPool;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float baseFireRate = 0.25f;

    private float currentFireRate;
    private float fireTimer;

    private void Awake()
    {
        currentFireRate = baseFireRate;
    }

    private void Start()
    {
        if (bulletPool != null && bulletPrefab != null)
        {
            bulletPool.InitPool(bulletPrefab);
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        fireTimer += Time.deltaTime;
        if (fireTimer >= currentFireRate)
        {
            Fire();
            fireTimer = 0f;
        }
    }

    public void Fire()
    {
        if (bulletPool == null || firePoint == null) return;

        GameObject bullet = bulletPool.Get();
        if (bullet == null) return;

        bullet.transform.position = firePoint.position;
        Vector3 shootDir = firePoint.forward;
        shootDir.y = 0f;
        if (shootDir.sqrMagnitude < 0.001f) shootDir = transform.forward;
        shootDir.Normalize();

        bullet.transform.rotation = Quaternion.LookRotation(shootDir);

        if (bullet.TryGetComponent(out Bullet bulletScript))
        {
            float damage = PlayerStatsManager.Instance != null
                ? PlayerStatsManager.Instance.currentdamage
                : 10f;
            bulletScript.SetDamage(damage);
            bulletScript.Launch(shootDir);
        }
    }

    public void UpgradeFireRate(float percentIncrease)
    {
        // Giảm thời gian giãn cách bắn (tối thiểu 0.05s)
        currentFireRate = Mathf.Max(0.05f, currentFireRate / (1f + percentIncrease / 100f));
    }
}