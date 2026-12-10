using UnityEngine;

public class PlayerStatsManager : MonoBehaviour, IDamageable
{
    public static PlayerStatsManager Instance { get; private set; }
    public CharacterStatsData characterStatsData;

    [Header("Runtime Stats")]
    [SerializeField] private float currentHealth;
    [SerializeField] private float maxHealth;
    public float currentdamage;
    [SerializeField] private float currentSpeed;

    [Header("Level & EXP")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private float currentEXP = 0f;
    [SerializeField] private float maxEXP = 100f;

    [Header("Survival Settings")]
    [SerializeField] private float hitInvulnerabilityDuration = 0.25f;
    private float invulnerabilityTimer;
    private PlayerMovement playerMovement;

    public float MoveSpeed => currentSpeed;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public int CurrentLevel => currentLevel;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        playerMovement = GetComponent<PlayerMovement>();
        InitStats();
    }

    private void Start()
    {
        // Cập nhật UI ở Start() để đảm bảo UIManager.Awake() đã khởi tạo xong
        RefreshAllUI();
    }

    private void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    private void InitStats()
    {
        maxHealth = characterStatsData.MaxHealth;
        currentHealth = maxHealth;
        currentdamage = characterStatsData.BaseDamage;
        currentSpeed = characterStatsData.BaseMoveSpeed;
    }

    public void TakeDamage(float amount, Transform damageSource = null)
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        // Miễn nhiễm sát thương khi đang lướt (Dash) hoặc trong thời gian i-Frame ngắn
        if (invulnerabilityTimer > 0f) return;
        if (playerMovement != null && playerMovement.IsDashing) return;

        invulnerabilityTimer = hitInvulnerabilityDuration;
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
        }

        if (currentHealth <= 0f)
        {
            GameManager.Instance?.GameOver();
        }
    }

    public void AddEXP(float amount)
    {
        currentEXP += amount;

        // Hỗ trợ lên nhiều cấp cùng lúc nếu nhặt được lượng EXP lớn từ Boss
        while (currentEXP >= maxEXP)
        {
            currentEXP -= maxEXP;
            LevelUp();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateEXPBar(currentEXP, maxEXP);
            UIManager.Instance.UpdateLevelText(currentLevel);
        }
    }

    private void LevelUp()
    {
        currentLevel++;
        maxEXP = Mathf.Round(maxEXP * 1.2f);
        UpgradeManager.Instance?.ShowLevelUpChoices();
    }

    public void UpgradeDamage(float percentOrFlatAmount)
    {
        // Cộng theo % sát thương hiện tại (ví dụ truyền 20 = tăng 20%)
        currentdamage += currentdamage * (percentOrFlatAmount / 100f);
    }

    public void UpgradeSpeed(float percentIncrease)
    {
        currentSpeed += currentSpeed * (percentIncrease / 100f);
    }

    public void RestoreHealth(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
        }
    }

    private void RefreshAllUI()
    {
        if (UIManager.Instance == null) return;
        UIManager.Instance.UpdateHealthBar(currentHealth, maxHealth);
        UIManager.Instance.UpdateEXPBar(currentEXP, maxEXP);
        UIManager.Instance.UpdateLevelText(currentLevel);
    }
}