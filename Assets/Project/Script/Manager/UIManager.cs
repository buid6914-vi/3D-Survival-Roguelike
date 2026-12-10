using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Top-Left: Player HUD")]
    [SerializeField] private Image healthFillImage;
    [SerializeField] private Image healthTrailImage;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image expFillImage;
    [SerializeField] private TextMeshProUGUI levelText;

    [Header("Top-Center: Timer & Wave")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Image waveProgressImage;

    [Header("Top-Right: Stats & Pause")]
    [SerializeField] private TextMeshProUGUI killCountText;
    [SerializeField] private GameObject pausePanel;

    [Header("Bottom-Right: Mobile Dash Button")]
    [SerializeField] private Image dashCooldownOverlay;
    [SerializeField] private PlayerMovement playerMovement;

    private float targetHealthFill = 1f;
    private int lastDisplayedSecond = -1;
    private int lastKillCount = -1;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (playerMovement == null && GameManager.Instance != null && GameManager.Instance.PlayerTransform != null)
        {
            playerMovement = GameManager.Instance.PlayerTransform.GetComponent<PlayerMovement>();
        }
    }

    private void Update()
    {
        UpdateDamageTrail();
        UpdateTimerAndWaveUI();
        UpdateKillCounterUI();
        UpdateDashCooldownUI();
    }

    public void UpdateHealthBar(float current, float max)
    {
        targetHealthFill = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        if (healthFillImage != null) healthFillImage.fillAmount = targetHealthFill;
        if (healthText != null) healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    public void UpdateEXPBar(float current, float max)
    {
        if (expFillImage != null)
        {
            expFillImage.fillAmount = max > 0f ? Mathf.Clamp01(current / max) : 0f;
        }
    }

    public void UpdateLevelText(int level)
    {
        if (levelText != null) levelText.text = $"LV. {level:00}";
    }

    private void UpdateDamageTrail()
    {
        if (healthTrailImage == null) return;
        if (healthTrailImage.fillAmount > targetHealthFill)
        {
            healthTrailImage.fillAmount = Mathf.MoveTowards(
                healthTrailImage.fillAmount, targetHealthFill, 0.6f * Time.deltaTime);
        }
        else
        {
            healthTrailImage.fillAmount = targetHealthFill;
        }
    }

    private void UpdateTimerAndWaveUI()
    {
        if (GameManager.Instance != null && timerText != null)
        {
            int totalSeconds = Mathf.FloorToInt(GameManager.Instance.GameTime);
            if (totalSeconds != lastDisplayedSecond)
            {
                lastDisplayedSecond = totalSeconds;
                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;
                timerText.text = $"{minutes:00}:{seconds:00}";
            }
        }

        if (WaveManager.Instance != null && waveProgressImage != null)
        {
            waveProgressImage.fillAmount = WaveManager.Instance.CurrentWaveProgress;
        }
    }

    private void UpdateKillCounterUI()
    {
        if (GameManager.Instance == null || killCountText == null) return;
        int kills = GameManager.Instance.KillCount;
        if (kills != lastKillCount)
        {
            lastKillCount = kills;
            killCountText.text = kills.ToString();
        }
    }

    private void UpdateDashCooldownUI()
    {
        if (playerMovement != null && dashCooldownOverlay != null)
        {
            dashCooldownOverlay.fillAmount = playerMovement.CooldownNormalized;
        }
    }

    public void TogglePause(bool isPaused)
    {
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
    }
}