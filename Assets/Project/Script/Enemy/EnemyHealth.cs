using UnityEngine;

public class EnemyHealth : MonoBehaviour,IDamageable
{
    public CharacterStatsData characterStatsData;
    private float currentHealth;
    private float maxHealth;
    private float MaxHealth => characterStatsData.MaxHealth;
    [SerializeField] private GameObject expGemPrefab;
    private EnemyFeedback feedback;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        feedback = GetComponent<EnemyFeedback>();
        InitStats();
    }
    void OnEnable()
    {
        InitStats();
    }
    void InitStats()
    {
        float baseHealth = characterStatsData.MaxHealth;
        int minutesPassed = Mathf.FloorToInt(GameManager.Instance.gameTime / 60f);
        maxHealth = baseHealth + (baseHealth * 0.2f * minutesPassed);
        currentHealth = maxHealth;
        
    }
    public void TakeDamage(float amount, Transform damageSource = null)
    {
        currentHealth-=amount;
        if (GameManager.Instance != null && GameManager.Instance.damageTextPool != null)
        {
            GameObject textObj = GameManager.Instance.damageTextPool.Get();
            
            if (textObj != null)
            {
                Vector3 randomOffset = new Vector3(Random.Range(-0.5f, 0.5f), 1f, Random.Range(-0.5f, 0.5f));
                textObj.transform.position = transform.position + randomOffset;

                
                DamageTextController textController = textObj.GetComponent<DamageTextController>();
                if (textController != null)
                {
                    textController.Setup(amount);
                }
            }
        }
        if (feedback != null && damageSource != null)
        {
            feedback.PlayHitFeedback(damageSource);
        }
        if (currentHealth <= 0)
        {
            Debug.Log("Enemy Died!");
            Instantiate(expGemPrefab, transform.position, Quaternion.identity);
            if (gameObject.name == "EnemyBoss1"||gameObject.name == "EnemyBoss2")
            {
                for(int i = 0; i < 4; i++)
                {
                    Instantiate(expGemPrefab, transform.position, Quaternion.identity);
                }
            }
            Destroy(gameObject);
        }
        
    }
}
