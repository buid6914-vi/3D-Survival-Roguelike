// --- GameManager.cs ---
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Global Pools")]
    public ObjectPool damageTextPool;
    public GameObject damageTextPrefab;
    public ObjectPool expGemPool;
    public GameObject expGemPrefab;
    public ObjectPool enemyBulletPool;
    public GameObject enemyBulletPrefab;

    [Header("UI & References")]
    [SerializeField] private GameObject gameOverPanel;
    public Transform PlayerTransform { get; private set; }

    public float GameTime { get; private set; }
    public int KillCount { get; private set; }
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        PlayerMain player = FindFirstObjectByType<PlayerMain>();
        if (player != null) PlayerTransform = player.transform;

        if (damageTextPool != null) damageTextPool.InitPool(damageTextPrefab);
        if (expGemPool != null) expGemPool.InitPool(expGemPrefab);
        if (enemyBulletPool != null) enemyBulletPool.InitPool(enemyBulletPrefab);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (IsGameOver) return;
        GameTime += Time.deltaTime;
    }

    public void RegisterEnemyKill()
    {
        KillCount++;
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}