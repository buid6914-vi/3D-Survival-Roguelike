// --- EnemySpawner.cs (Hỗ trợ Pool theo từng Prefab & Giới hạn quái tối đa) ---
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private float minRadius = 11f;
    [SerializeField] private float maxRadius = 16f;
    [SerializeField] private int maxActiveEnemies = 120;

    private float spawnTimer;
    private Transform playerTransform;
    private readonly Dictionary<GameObject, ObjectPool> enemyPools = new Dictionary<GameObject, ObjectPool>();

    private void Start()
    {
        if (GameManager.Instance != null)
            playerTransform = GameManager.Instance.PlayerTransform;
    }

    private void Update()
    {
        if (playerTransform == null || WaveManager.Instance == null) return;

        WaveConfig currentWave = WaveManager.Instance.GetCurrentWave();
        if (currentWave == null || currentWave.allowedEnemies == null || currentWave.allowedEnemies.Length == 0)
            return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentWave.spawnRate)
        {
            Spawn(currentWave.allowedEnemies);
            spawnTimer = 0f;
        }
    }

    private void Spawn(GameObject[] allowedEnemies)
    {
        // Đếm số quái đang active trong các pool để tránh quá tải CPU/GPU
        int activeCount = 0;
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeInHierarchy) activeCount++;
        }
        if (activeCount >= maxActiveEnemies) return;

        GameObject prefab = allowedEnemies[Random.Range(0, allowedEnemies.Length)];
        ObjectPool pool = GetOrCreatePoolForPrefab(prefab);

        GameObject enemy = pool.Get();
        if (enemy == null) return;

        Vector2 dir = Random.insideUnitCircle.normalized;
        float distance = Random.Range(minRadius, maxRadius);
        Vector3 spawnPos = playerTransform.position + new Vector3(dir.x, 0f, dir.y) * distance;

        enemy.transform.position = spawnPos;
        enemy.transform.rotation = Quaternion.identity;
    }

    private ObjectPool GetOrCreatePoolForPrefab(GameObject prefab)
    {
        if (!enemyPools.TryGetValue(prefab, out ObjectPool pool))
        {
            GameObject poolContainer = new GameObject($"Pool_{prefab.name}");
            poolContainer.transform.SetParent(transform);
            pool = poolContainer.AddComponent<ObjectPool>();
            pool.InitPool(prefab);
            enemyPools[prefab] = pool;
        }
        return pool;
    }
}