// --- WaveConfig.cs ---
using UnityEngine;

[System.Serializable]
public class WaveConfig
{
    public string waveName;
    public float waveDuration = 60f;
    public float spawnRate = 1.5f;
    public int maxEnemiesAlive = 50;
    public float enemyHealthMultiplier = 1f;
    public float enemySpeedMultiplier = 1f;
    public bool isBossWave;
    public GameObject bossPrefab;
    public GameObject[] allowedEnemies;
}