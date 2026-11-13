using UnityEngine;


public class PlayerStatsManager : MonoBehaviour, IDamageable
{
    public static PlayerStatsManager Instance;
    public CharacterStatsData characterStatsData;

    [SerializeField] private float currentHealth;
    public float currentdamage;
    [SerializeField] private float currentspeed;

    int currentLevel = 1;
    float currentEXP = 0;
    float maxEXP = 100;

    

    private float maxHealth => characterStatsData.MaxHealth;
    public float MoveSpeed => characterStatsData.BaseMoveSpeed;
    private float damage => characterStatsData.BaseDamage;

    void Awake()
    {
        Instance = this;
        InitStats();
        UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
    }

    void InitStats()
    {
        currentHealth = maxHealth;
        currentdamage = damage;
        currentspeed = MoveSpeed;
    }

    public void TakeDamage(float amount, Transform damageSource = null)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Player Died!");
            GameManager.Instance.GameOver();
        }
    }

    public void AddEXP(float amount)
    {
        currentEXP += amount;
        UIManager.Instance.UpdateEXPBar(currentEXP, maxEXP);

        if (currentEXP >= maxEXP)
        {
            
            LevelUp();
            
            
        }
    }

    public void LevelUp()
    {
        currentLevel++;
        maxEXP=maxEXP+maxEXP*20/100;
        UpgradeManager.Instance.ShowLevelUpChoices(); 
        currentEXP=0;
    }

    public void UpgradeDamage(float amount)
    {
        currentdamage += amount;
    }

    public void UpgradeSpeed(float amount)
    {
        currentspeed += amount;
    }

    public void RestoreHealth(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
    }
}