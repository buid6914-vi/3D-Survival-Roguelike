using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public CharacterStatsData characterStatsData;

    private float currentHealth;
    private float maxHealth;
    private bool isDead;

    private EnemyFeedback feedback;
    private PooledObject pooledObject;

    private void Awake()
    {
        feedback = GetComponent<EnemyFeedback>();
        pooledObject = GetComponent<PooledObject>();
    }

    private void OnEnable()
    {
        isDead = false;
        InitStats();
    }

    private void InitStats()
    {
        float baseHealth = characterStatsData.MaxHealth;
        float time = GameManager.Instance != null ? GameManager.Instance.GameTime : 0f;
        int minutesPassed = Mathf.FloorToInt(time / 60f);

        maxHealth = baseHealth * (1f + 0.2f * minutesPassed);
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount, Transform damageSource = null)
    {
        if (isDead) return;

        currentHealth -= amount;
        SpawnDamageText(amount);

        if (feedback != null && damageSource != null)
        {
            feedback.PlayHitFeedback(damageSource);
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void SpawnDamageText(float amount)
    {
        if (GameManager.Instance == null || GameManager.Instance.damageTextPool == null) return;

        GameObject textObj = GameManager.Instance.damageTextPool.Get();
        if (textObj == null) return;

        Vector3 randomOffset = new Vector3(Random.Range(-0.4f, 0.4f), 1.1f, Random.Range(-0.4f, 0.4f));
        textObj.transform.position = transform.position + randomOffset;

        if (textObj.TryGetComponent(out DamageTextController textController))
        {
            textController.Setup(amount);
        }
    }

    private void Die()
    {
        isDead = true;
        GameManager.Instance?.RegisterEnemyKill();

        int dropCount = characterStatsData != null ? characterStatsData.ExpDropCount : 1;
        for (int i = 0; i < dropCount; i++)
        {
            SpawnExpGem(dropCount > 1);
        }

        if (pooledObject != null) pooledObject.ReturnToPool();
        else Destroy(gameObject);
    }

    private void SpawnExpGem(bool spread)
    {
        if (GameManager.Instance == null || GameManager.Instance.expGemPool == null) return;

        GameObject gem = GameManager.Instance.expGemPool.Get();
        if (gem == null) return;

        Vector3 offset = spread
            ? new Vector3(Random.Range(-1.2f, 1.2f), 0f, Random.Range(-1.2f, 1.2f))
            : Vector3.zero;
        gem.transform.position = transform.position + offset;
    }
}