using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    public List<WaveConfig> waves = new List<WaveConfig>();
    public int CurrentWaveIndex { get; private set; }
    public float WaveTimer { get; private set; }

    private bool bossSpawnedForCurrentWave;

    public float CurrentWaveProgress
    {
        get
        {
            WaveConfig wave = GetCurrentWave();
            if (wave == null || wave.waveDuration <= 0f) return 1f;
            return Mathf.Clamp01(WaveTimer / wave.waveDuration);
        }
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (waves == null || waves.Count == 0) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        WaveConfig activeWave = waves[CurrentWaveIndex];

        // Sinh Boss 1 lần duy nhất khi bước vào Wave Boss
        if (activeWave.isBossWave && !bossSpawnedForCurrentWave && activeWave.bossPrefab != null)
        {
            SpawnBoss(activeWave.bossPrefab);
            bossSpawnedForCurrentWave = true;
        }

        WaveTimer += Time.deltaTime;
        if (WaveTimer >= activeWave.waveDuration)
        {
            AdvanceToNextWave();
        }
    }

    private void AdvanceToNextWave()
    {
        WaveTimer = 0f;
        bossSpawnedForCurrentWave = false;

        // Giữ nguyên ở Wave cuối cùng thay vì vượt quá giới hạn mảng
        if (CurrentWaveIndex < waves.Count - 1)
        {
            CurrentWaveIndex++;
        }
    }

    private void SpawnBoss(GameObject bossPrefab)
    {
        Transform player = GameManager.Instance != null ? GameManager.Instance.PlayerTransform : null;
        if (player == null) return;

        Vector2 dir = Random.insideUnitCircle.normalized;
        Vector3 spawnPos = player.position + new Vector3(dir.x, 0f, dir.y) * 14f;
        Instantiate(bossPrefab, spawnPos, Quaternion.identity);
    }

    public WaveConfig GetCurrentWave()
    {
        if (waves == null || waves.Count == 0) return null;
        return waves[Mathf.Clamp(CurrentWaveIndex, 0, waves.Count - 1)];
    }
}