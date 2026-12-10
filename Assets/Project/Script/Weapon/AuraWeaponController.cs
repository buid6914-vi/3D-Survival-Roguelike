using UnityEngine;

public class AuraWeaponController : MonoBehaviour
{
    [Header("Aura Stats")]
    [SerializeField] private float damage = 5f;
    [SerializeField] private float damageTickRate = 0.5f;
    [SerializeField] private float baseRadius = 2.5f;
    [SerializeField] private LayerMask enemyMask;

    private float currentRadius;
    private float timer;
    private readonly Collider[] hitBuffer = new Collider[64];

    private void Awake()
    {
        currentRadius = baseRadius;
        UpdateVisualScale();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        timer += Time.deltaTime;
        if (timer >= damageTickRate)
        {
            AuraFire();
            timer = 0f;
        }
    }

    private void AuraFire()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, currentRadius, hitBuffer, enemyMask);

        for (int i = 0; i < hitCount; i++)
        {
            if (!hitBuffer[i].gameObject.activeInHierarchy) continue;

            if (hitBuffer[i].TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(damage, transform);
            }
        }
    }

    public void UpgradeDamage(float percentIncrease)
    {
        damage += damage * (percentIncrease / 100f);
    }

    public void UpgradeRadius(float percentIncrease)
    {
        currentRadius *= 1f + (percentIncrease / 100f);
        UpdateVisualScale();
    }

    private void UpdateVisualScale()
    {
        float diameter = currentRadius * 2f;
        transform.localScale = new Vector3(diameter, transform.localScale.y, diameter);
    }
}