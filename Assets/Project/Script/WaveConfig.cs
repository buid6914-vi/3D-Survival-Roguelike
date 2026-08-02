using UnityEngine;
[System.Serializable]
public class WaveConfig
{
    public string waveName; // Ví dụ: "Wave 1 - Dễ", "Wave 2 - Trung bình"
    public float waveDuration; // Thời gian wave này kéo dài (VD: 60 giây)
    public float spawnRate; // Tốc độ đẻ quái (VD: 1.5 giây / con)
    public GameObject[] allowedEnemies; // Danh sách Prefab quái ĐƯỢC PHÉP xuất hiện trong Wave này
    
    // (Tùy chọn nâng cao): public int difficultyMultiplier; 
}
