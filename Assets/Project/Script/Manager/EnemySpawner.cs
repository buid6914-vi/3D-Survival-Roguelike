using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    float minRadius = 10f;
    float maxRadius = 15f;
    float timespawn;
    private Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        PlayerMain player = FindFirstObjectByType<PlayerMain>();

        if (player != null)
        {
            playerTransform = player.transform;
        }
    }
    void Start()
    {
        timespawn=0;
    }

    // Update is called once per frame
    void Update()
    {
        WaveConfig currentWave = WaveManager.Instance.GetCurrentWave();
        if (currentWave == null || currentWave.allowedEnemies.Length == 0) return;
        timespawn+=Time.deltaTime;
        if (timespawn > currentWave.spawnRate)
        {
            Spawn(currentWave.allowedEnemies);
            timespawn = 0;
        }
        
    }
    void Spawn(GameObject[] allowedEnemies)
    {
        if (playerTransform == null) return;
        Vector2 dir = Random.insideUnitCircle.normalized;
        float distance = Random.Range(minRadius, maxRadius);

        Vector3 spawnPos = playerTransform.position + new Vector3(dir.x, 0, dir.y) * distance;
        int randomenemy=Random.Range(0, allowedEnemies.Length);
        Instantiate(allowedEnemies[randomenemy],spawnPos,Quaternion.identity);
    }
}
