using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public ObjectPool damageTextPool;
    public GameObject damageTextPrefab;
    [SerializeField] private GameObject gameOverPanel;
    
    public float gameTime { get; private set; }
    
    private bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        if (damageTextPool != null && damageTextPrefab != null)
        {
            damageTextPool.InitPool(damageTextPrefab);
        }
    }

    private void Start()
    {
        
        Time.timeScale = 1f;

        gameOverPanel.SetActive(false);
    }
    void Update()
    {
        gameTime += Time.deltaTime;
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        
        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
    }
}